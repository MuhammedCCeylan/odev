// HTTPServer - BSM317 Bilgisayar Aglari (C# 5, tek dosya)
// Derleme: csc /out:HTTPServer.exe HTTPServer.cs
// Calistirma: HTTPServer [ip]   (arguman verilirse HTTPServer.conf'taki ip ezilir)
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

// ---------------------------------------------------------------
// Host: 127.0.0.0/8'den IP, ">" prompt, show ip / echo / exit / quit
// ---------------------------------------------------------------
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

// ---------------------------------------------------------------
// StaticHost: sabit IP; once .conf, arguman varsa arguman (ezer)
// ---------------------------------------------------------------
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

// ---------------------------------------------------------------
// HTTPServer
// ---------------------------------------------------------------
class HTTPServer : StaticHost
{
    int port = 80;
    string root;
    string indexDoc;
    TcpListener listener;

    static void Main(string[] args)
    {
        new HTTPServer().Start(args);
    }

    void Start(string[] args)
    {
        Ip = "127.0.0.4";                                   // varsayilan IP
        LoadConf("HTTPServer.conf", args);
        if (!IsLoopback(Ip)) { Console.WriteLine("IP 127.0.0.0/8 icinde olmali: " + Ip); return; }
        int p;
        if (int.TryParse(Get("port", "80"), out p)) port = p;  // varsayilan port 80
        indexDoc = Get("index", "index.html");
        string r = Get("root", "www");
        root = Path.GetFullPath(Path.IsPathRooted(r) ? r : Path.Combine(ConfDir, r));

        try
        {
            listener = new TcpListener(IPAddress.Parse(Ip), port);
            listener.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Baslatilamadi (port mesgul / yonetici izni?): " + ex.Message);
            return;
        }
        Console.WriteLine(string.Format("HTTP listening on {0}:{1} (Root: {2})", Ip, port, root));

        Thread t = new Thread(AcceptLoop);
        t.IsBackground = true;
        t.Start();
        RunConsole();
    }

    protected override void OnExit()
    {
        try { listener.Stop(); } catch (Exception) { }
    }

    void AcceptLoop()
    {
        while (true)
        {
            TcpClient c;
            try { c = listener.AcceptTcpClient(); }
            catch (Exception) { return; }
            ThreadPool.QueueUserWorkItem(Handle, c);
        }
    }

    // Satir okur (CRLF veya LF'e kadar). Baglanti kapanirsa null.
    static string ReadLine(Stream s)
    {
        StringBuilder sb = new StringBuilder();
        while (sb.Length < 8192)
        {
            int b = s.ReadByte();
            if (b < 0) return sb.Length == 0 ? null : sb.ToString();
            if (b == '\n') return sb.ToString().TrimEnd('\r');
            sb.Append((char)b);
        }
        return sb.ToString();
    }

    void Handle(object state)
    {
        TcpClient c = (TcpClient)state;
        string from = "?";
        try
        {
            from = c.Client.RemoteEndPoint.ToString();
            c.ReceiveTimeout = 5000;
            NetworkStream ns = c.GetStream();

            // ---- HTTP istegi burada parse edilir: istek satiri (METHOD PATH VERSION) ----
            string reqLine = ReadLine(ns);
            if (reqLine == null) return;
            string[] parts = reqLine.Split(' ');
            bool ok = parts.Length == 3
                && (parts[0] == "GET" || parts[0] == "HEAD")
                && parts[1].StartsWith("/")
                && (parts[2] == "HTTP/1.0" || parts[2] == "HTTP/1.1");
            if (!ok)
            {
                Send(ns, 400, "Bad Request", "text/html", Encoding.UTF8.GetBytes(Page("400 Bad Request")), false);
                Event(string.Format("HTTP BAD from {0} -> 400", from));
                // Okunmamis veri varken Close() RST gonderir; once gonderimi kapatip kalan veriyi bosalt
                try
                {
                    c.Client.Shutdown(SocketShutdown.Send);
                    c.ReceiveTimeout = 300;
                    while (ns.ReadByte() >= 0) { }
                }
                catch (Exception) { }
                return;
            }
            // basliklari bos satira kadar oku
            string h;
            while ((h = ReadLine(ns)) != null && h.Length > 0) { }

            bool head = parts[0] == "HEAD";
            string path = parts[1];
            int q = path.IndexOfAny(new char[] { '?', '#' });
            if (q >= 0) path = path.Substring(0, q);
            string rel = Uri.UnescapeDataString(path);
            string display = parts[1];

            string file = null;
            if (rel.IndexOf("..") < 0)
            {
                string cand = rel == "/" ? Path.Combine(root, indexDoc)
                    : Path.GetFullPath(Path.Combine(root, rel.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
                if (cand.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(cand)) file = cand;
            }

            if (file == null)
            {
                // 404 durumu ve basliklar
                Send(ns, 404, "Not Found", "text/html", Encoding.UTF8.GetBytes(Page("404 Not Found")), head);
                Event(string.Format("HTTP {0} {1} from {2} -> 404", parts[0], display, from));
            }
            else
            {
                byte[] body = File.ReadAllBytes(file);
                // 200 durumu, Content-Type ve Content-Length basliklari Send icinde olusturulur
                Send(ns, 200, "OK", MimeOf(file), body, head);
                Event(string.Format("HTTP {0} {1} from {2} -> 200 ({3} bytes)", parts[0], display, from, body.Length));
            }
        }
        catch (Exception) { }
        finally { try { c.Close(); } catch (Exception) { } }
    }

    static string Page(string title)
    {
        return "<html><head><title>" + title + "</title></head><body><h1>" + title + "</h1></body></html>";
    }

    static string MimeOf(string f)
    {
        switch (Path.GetExtension(f).ToLowerInvariant())
        {
            case ".html": case ".htm": return "text/html; charset=utf-8";
            case ".jpg": case ".jpeg": return "image/jpeg";
            case ".png": return "image/png";
            case ".css": return "text/css";
            case ".ico": return "image/x-icon";
            default: return "application/octet-stream";
        }
    }

    // Durum satiri + basliklar (Content-Type, Content-Length, Connection) + govde
    static void Send(NetworkStream ns, int code, string text, string type, byte[] body, bool headOnly)
    {
        string hdr = string.Format(
            "HTTP/1.1 {0} {1}\r\nContent-Type: {2}\r\nContent-Length: {3}\r\nConnection: close\r\n\r\n",
            code, text, type, body.Length);
        byte[] hb = Encoding.ASCII.GetBytes(hdr);
        ns.Write(hb, 0, hb.Length);
        if (!headOnly) ns.Write(body, 0, body.Length);
        ns.Flush();
    }
}

// SUNUM OZETI:
// - Istek parse: Handle() icinde "HTTP istegi burada parse edilir" yorumunun altinda (ReadLine + Split(' ')).
// - Gecersiz metot/format/versiyon -> 400; dosya yoksa -> 404; varsa -> 200.
// - Durum satiri ve basliklar: Send() icindeki string.Format (HTTP/1.1 kod, Content-Type, Content-Length).
// - HEAD: Send(headOnly=true) ayni basliklari govdesiz yollar.
// - IP/port/root/index: HTTPServer.conf; IP argumani conf'u ezer (StaticHost.LoadConf).
