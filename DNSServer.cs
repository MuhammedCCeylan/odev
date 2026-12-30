// DNSServer - Kerem Kucuk (127.0.0.3:53 UDP)
// Derleme: csc /langversion:5 /out:DNSServer.exe DNSServer.cs
// Calistirma: DNSServer [ip]
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;


// Host sinifi: ortak konsol ve loopback IP islemleri

class Host
{
    public string Ip = "127.0.0.1";
    protected readonly object ConsoleLock = new object();

    public void Prompt()
    {
        lock (ConsoleLock) { Console.Write(">"); }
    }

    // Olay satiri yazar, ardindan prompt'u tekrar gosterir
    public void Event(string line)
    {
        lock (ConsoleLock)
        {
            Console.WriteLine();
            Console.WriteLine(line);
            Console.Write(">");
        }
    }

    public static bool IsLoopback(string s)
    {
        IPAddress a;
        if (!IPAddress.TryParse(s, out a)) return false;
        byte[] b = a.GetAddressBytes();
        return b.Length == 4 && b[0] == 127;
    }

    // Komut dongusu. Host komutlari; turetilmis siniflar HandleExtra ile genisletir.
    public void RunConsole()
    {
        Prompt();
        string line;
        while ((line = Console.ReadLine()) != null)
        {
            line = line.Trim();
            if (line == "exit" || line == "quit") break;
            else if (line == "show ip") Console.WriteLine(Ip);
            else if (line.StartsWith("echo ")) Console.WriteLine(line.Substring(5));
            else if (line == "echo") Console.WriteLine();
            else if (line.Length > 0 && !HandleExtra(line)) Console.WriteLine("Unknown command: " + line);
            Prompt();
        }
        OnExit();
    }

    protected virtual bool HandleExtra(string cmd) { return false; }
    protected virtual void OnExit() { }
}


// StaticHost sinifi: .conf okuma ve sabit IP

class StaticHost : Host
{
    protected Dictionary<string, string> Conf = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    protected string ConfDir;

    protected void LoadConf(string fileName, string[] args)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), fileName);
        if (!File.Exists(path)) path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        ConfDir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (File.Exists(path))
        {
            foreach (string raw in File.ReadAllLines(path))
            {
                string l = raw.Trim();
                if (l.Length == 0 || l.StartsWith("#")) continue;
                int i = l.IndexOf('=');
                if (i < 0) continue;
                Conf[l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim();
            }
        }
        if (Conf.ContainsKey("ip")) Ip = Conf["ip"];          // conf'tan IP
        if (args != null && args.Length > 0) Ip = args[0];     // arguman conf'u ezer
    }

    protected string Get(string key, string def)
    {
        string v;
        return Conf.TryGetValue(key, out v) && v.Length > 0 ? v : def;
    }
}


// DNSServer: A, NS ve istege bagli PTR kayitlarini conf'tan sunar

class DNSServer : StaticHost
{
    // Kayit turleri (QTYPE / TYPE), sinif ve cevap kodlari (RFC 1035)
    const int TYPE_A = 1, TYPE_NS = 2, TYPE_PTR = 12;
    const int CLASS_IN = 1;
    const int NOERROR = 0, FORMERR = 1, NXDOMAIN = 3, NOTIMP = 4, REFUSED = 5;

    class Record
    {
        public string Name;   // kaydin adi, orn. www.ex
        public int Type;      // TYPE_A / TYPE_NS / TYPE_PTR
        public string Value;  // A: IP adresi, NS ve PTR: alan adi
    }

    // Conf dosyasi yoksa kullanilan varsayilan kayitlar
    static readonly string[] DefaultRecords =
    {
        "ns=ex ns1.ex", "a=ns1.ex 127.0.0.3", "a=www.ex 127.0.0.4", "a=host1.ex 127.0.0.1"
    };

    int port = 53;
    int ttl = 3600;
    readonly List<Record> records = new List<Record>();
    UdpClient udp;

    static void Main(string[] args)
    {
        new DNSServer().Start(args);
    }

    void Start(string[] args)
    {
        Ip = "127.0.0.3";                                      // varsayilan IP
        LoadConf("DNSServer.conf", args);
        if (!IsLoopback(Ip)) { Console.WriteLine("IP 127.0.0.0/8 icinde olmali: " + Ip); return; }
        int n;
        if (int.TryParse(Get("port", "53"), out n) && n > 0 && n <= 65535) port = n;  // varsayilan port 53
        if (int.TryParse(Get("ttl", "3600"), out n) && n >= 0) ttl = n;               // varsayilan TTL 3600 sn
        LoadRecords();

        try
        {
            udp = new UdpClient(new IPEndPoint(IPAddress.Parse(Ip), port));
            // Windows: kapanmis bir istemciye giden cevabin ICMP hatasi Receive()'i bozmasin (SIO_UDP_CONNRESET)
            udp.Client.IOControl(unchecked((int)0x9800000C), new byte[] { 0, 0, 0, 0 }, null);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Baslatilamadi (port mesgul / yonetici izni?): " + ex.Message);
            return;
        }
        Console.WriteLine(string.Format("DNS listening on {0}:{1}", Ip, port));

        Thread t = new Thread(ReceiveLoop);
        t.IsBackground = true;
        t.Start();
        RunConsole();
    }

    protected override void OnExit()
    {
        try { udp.Close(); } catch (Exception) { }
    }

    // Kayitlarin okunmasi
    // Ayni anahtar (a=, ns=) birden cok kez gectigi icin Conf sozlugu yetmez; satirlar burada ayrica okunur.
    void LoadRecords()
    {
        string path = Path.Combine(ConfDir, "DNSServer.conf");
        string[] lines = File.Exists(path) ? File.ReadAllLines(path) : DefaultRecords;
        foreach (string raw in lines)
        {
            string l = raw.Trim();
            int i = l.IndexOf('=');
            if (l.StartsWith("#") || i < 0) continue;

            int type;
            switch (l.Substring(0, i).Trim().ToLowerInvariant())
            {
                case "a": type = TYPE_A; break;
                case "ns": type = TYPE_NS; break;
                case "ptr": type = TYPE_PTR; break;
                default: continue;                             // ip, port, ttl
            }
            string[] p = l.Substring(i + 1).Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            IPAddress a = null;
            bool ok = p.Length == 2 && ValidName(p[0]);
            if (ok && type == TYPE_A)
                ok = IPAddress.TryParse(p[1], out a) && a.AddressFamily == AddressFamily.InterNetwork;
            else if (ok)
                ok = ValidName(p[1]);
            if (!ok) { Console.WriteLine("Gecersiz kayit atlandi: " + l); continue; }

            Record r = new Record();
            r.Name = p[0].TrimEnd('.');
            r.Type = type;
            r.Value = type == TYPE_A ? a.ToString() : p[1].TrimEnd('.');
            records.Add(r);
        }
    }

    // DNS siniri: etiket 1-63 bayt, tum ad en fazla 253 karakter
    static bool ValidName(string name)
    {
        name = name.TrimEnd('.');
        if (name.Length == 0 || name.Length > 253) return false;
        foreach (string label in name.Split('.'))
            if (label.Length == 0 || label.Length > 63) return false;
        return true;
    }

    List<Record> Find(string name, int type)
    {
        return records.FindAll(delegate(Record r)
        {
            return r.Type == type && string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase);
        });
    }

    bool NameExists(string name)
    {
        return records.Exists(delegate(Record r)
        {
            return string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase);
        });
    }

    // UDP sorgu alma ve cevap gonderme
    void ReceiveLoop()
    {
        while (true)
        {
            IPEndPoint from = new IPEndPoint(IPAddress.Any, 0);
            byte[] query;
            try { query = udp.Receive(ref from); }
            catch (ObjectDisposedException) { return; }        // OnExit soketi kapatti
            catch (SocketException)
            {
                if (udp.Client == null) return;
                continue;
            }
            try
            {
                string log;
                byte[] reply = BuildReply(query, out log);
                if (reply == null) continue;
                udp.Send(reply, reply.Length, from);           // cevap, sorgunun geldigi adres:porta
                Event(string.Format("DNS query from {0}: {1}", from, log));
            }
            catch (ObjectDisposedException) { return; }
            catch (Exception ex) { Event("DNS error: " + ex.Message); }
        }
    }

    // Sorguyu cozer, cevap paketini dondurur. DNS sorgusu olmayan paket icin null.
    byte[] BuildReply(byte[] q, out string log)
    {
        log = null;
        // Sorgu basligi (12 bayt)
        if (q.Length < 12) return null;
        int id = ReadU16(q, 0);
        int qflags = ReadU16(q, 2);
        int qdcount = ReadU16(q, 4);
        if ((qflags & 0x8000) != 0) return null;               // QR=1: bu bir cevap, sorgu degil

        if (((qflags >> 11) & 0xF) != 0)                       // Opcode 0 (standart sorgu) disi
        {
            log = "unsupported opcode -> NOTIMP (0 ans)";
            return ErrorReply(id, qflags, NOTIMP);
        }

        // Question bolumu (QNAME, QTYPE, QCLASS)
        int pos = 12;
        string name = qdcount == 1 ? ReadName(q, ref pos) : null;
        if (name == null || pos + 4 > q.Length)
        {
            log = "malformed -> FORMERR (0 ans)";
            return ErrorReply(id, qflags, FORMERR);
        }
        int qtype = ReadU16(q, pos);
        int qclass = ReadU16(q, pos + 2);
        int questionEnd = pos + 4;

        // Kayit arama
        List<Record> answers = new List<Record>();
        List<Record> additional = new List<Record>();
        int rcode;
        if (qclass != CLASS_IN) rcode = REFUSED;
        else
        {
            answers = Find(name, qtype);
            // Ad hic yoksa NXDOMAIN. Ad var ama istenen tur yoksa (orn. www.ex AAAA) NOERROR + 0 cevap:
            // burada NXDOMAIN donulseydi Windows www.ex'i tamamen yok sayar, tarayici siteyi acamazdi.
            rcode = NameExists(name) ? NOERROR : NXDOMAIN;
            if (qtype == TYPE_NS)
                foreach (Record ns in answers) additional.AddRange(Find(ns.Value, TYPE_A));
        }

        // Cevap paketi olusturma
        MemoryStream m = new MemoryStream();
        WriteHeader(m, id, qflags, rcode, 1, answers.Count, additional.Count);
        m.Write(q, 12, questionEnd - 12);                      // Question: sorgudan aynen kopyalanir
        foreach (Record r in answers) WriteRecord(m, r, true);      // Answer bolumu
        foreach (Record r in additional) WriteRecord(m, r, false);  // Additional bolumu (NS'in A kaydi)

        log = Describe(name, qtype, rcode, answers);
        return m.ToArray();
    }

    // Question'i cozulemeyen sorgular icin yalnizca header'dan olusan hata cevabi
    static byte[] ErrorReply(int id, int qflags, int rcode)
    {
        MemoryStream m = new MemoryStream();
        WriteHeader(m, id, qflags, rcode, 0, 0, 0);
        return m.ToArray();
    }

    // 12 baytlik DNS basligi
    static void WriteHeader(Stream m, int id, int qflags, int rcode, int qd, int an, int ar)
    {
        int flags = 0x8000                                     // QR=1 (cevap)
            | (qflags & 0x7800)                                // Opcode: sorgudan kopya
            | 0x0400                                           // AA=1 (yetkili sunucu)
            | (qflags & 0x0100)                                // RD: sorgudan kopya
            | rcode;                                           // TC=0, RA=0, Z=0, RCODE
        WriteU16(m, id);                                       // ID: sorgudan kopya
        WriteU16(m, flags);                                    // Flags
        WriteU16(m, qd);                                       // QDCOUNT
        WriteU16(m, an);                                       // ANCOUNT
        WriteU16(m, 0);                                        // NSCOUNT (Authority bolumu yok)
        WriteU16(m, ar);                                       // ARCOUNT
    }

    // Resource record yazimi
    void WriteRecord(Stream m, Record r, bool pointToQuestion)
    {
        if (pointToQuestion) WriteU16(m, 0xC00C);              // NAME: 12. bayttaki QNAME'e pointer
        else WriteName(m, r.Name);                             // NAME: tam ad
        WriteU16(m, r.Type);                                   // TYPE
        WriteU16(m, CLASS_IN);                                 // CLASS
        WriteU16(m, ttl >> 16);                                // TTL (32 bit): ust 16 bit
        WriteU16(m, ttl);                                      //               alt 16 bit

        byte[] rdata;
        if (r.Type == TYPE_A) rdata = IPAddress.Parse(r.Value).GetAddressBytes();  // A: 4 bayt IP
        else
        {
            MemoryStream d = new MemoryStream();
            WriteName(d, r.Value);                             // NS / PTR: etiketli alan adi
            rdata = d.ToArray();
        }
        WriteU16(m, rdata.Length);                             // RDLENGTH
        m.Write(rdata, 0, rdata.Length);                       // RDATA
    }

    // Alan adi ve 16-bit sayi kodlama
    // DNS adi: her etiketin onunde uzunluk bayti, sonda 0. www.ex -> 3 w w w 2 e x 0
    static void WriteName(Stream m, string name)
    {
        foreach (string label in name.Split('.'))
        {
            byte[] b = Encoding.ASCII.GetBytes(label);
            m.WriteByte((byte)b.Length);
            m.Write(b, 0, b.Length);
        }
        m.WriteByte(0);
    }

    // QNAME okur, pos'u adin sonrasina tasir. Bozuk adda null.
    static string ReadName(byte[] p, ref int pos)
    {
        int start = pos;
        StringBuilder sb = new StringBuilder();
        while (pos < p.Length)
        {
            int len = p[pos++];
            if (len == 0) return sb.Length == 0 ? "." : sb.ToString();
            // 63'ten buyuk: pointer (0xC0) ya da gecersiz; ilk addaki pointer'in gosterecegi yer yok
            if (len > 63 || pos + len > p.Length || pos + len - start > 254) return null;
            if (sb.Length > 0) sb.Append('.');
            for (int i = 0; i < len; i++)
            {
                char ch = (char)p[pos + i];
                sb.Append(ch > 32 && ch < 127 ? ch : '?');     // kontrol karakteri konsola basilmasin
            }
            pos += len;
        }
        return null;
    }

    // DNS alanlari big-endian'dir (network byte order): once yuksek bayt
    static int ReadU16(byte[] p, int i) { return (p[i] << 8) | p[i + 1]; }

    static void WriteU16(Stream m, int v)
    {
        m.WriteByte((byte)((v >> 8) & 0xFF));
        m.WriteByte((byte)(v & 0xFF));
    }

    // Konsol olay satirinin sorguya ait kismi
    static string Describe(string name, int qtype, int rcode, List<Record> answers)
    {
        string type = qtype == TYPE_A ? "A" : qtype == TYPE_NS ? "NS" : "QTYPE" + qtype;
        string result;
        if (answers.Count > 0)
        {
            List<string> values = new List<string>();
            foreach (Record r in answers) values.Add(r.Value);
            result = string.Join(", ", values.ToArray());
        }
        else if (rcode == NXDOMAIN) result = "NXDOMAIN";
        else if (rcode == REFUSED) result = "REFUSED";
        else result = "NODATA";
        return string.Format("{0} {1} -> {2} ({3} ans)", type, name, result, answers.Count);
    }
}
