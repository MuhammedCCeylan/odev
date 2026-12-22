// LogServer - Sorumlu: Will Smith - 127.0.0.5:5514 UDP
// TODO: C# 5, tek dosya; Host/StaticHost gomulu (show ip, echo, exit, quit, prompt >)
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
class LogServer : StaticHost
{
    int port = 5514;
    int maxLogs = 100;
    UdpClient listener;
    Thread receiveThread;
    volatile bool running;
    Queue<string> logs = new Queue<string>();
    readonly object logLock = new object();
    static void Main(string[] args)
    {
        new LogServer().Start(args);
    }

    void Start(string[] args)
    {
        Ip = "127.0.0.5";

        LoadConf("LogServer.conf", args);

        if (!IsLoopback(Ip))
        {
            Console.WriteLine("Invalid IP address.");
            return;
        }

        int p;

        if (int.TryParse(Get("port", "5514"), out p)
            && p >= 1 && p <= 65535)
        {
            port = p;
        }

        int m;

        if (int.TryParse(Get("max_logs", "100"), out m)
            && m > 0)
        {
            maxLogs = m;
        }

        Console.WriteLine(
            string.Format(
                "Configuration: IP={0}, UDP={1}, MaxLogs={2}",
                Ip, port, maxLogs
            )
        );
 
        try
            {
                listener = new UdpClient(
                    new IPEndPoint(IPAddress.Parse(Ip), port)
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }

            Console.WriteLine(string.Format(
                "LogServer baslatildi. IP={0}, UDP={1}",
                Ip, port
            ));

            running = true;

            receiveThread = new Thread(ReceiveLoop);
            receiveThread.IsBackground = true;
            receiveThread.Start();


        RunConsole();
    }


    void ReceiveLoop()
        {
            while (running)
            {
                try
                {
                    IPEndPoint sender = new IPEndPoint(
                        IPAddress.Any, 0
                    );

                    // UDP datagraminin verisi alinir.
                    byte[] data = listener.Receive(ref sender);

                    // Datagram icerigi metne donusturulur.
                    string message = Encoding.UTF8.GetString(data);

                    string log = string.Format(
                        "[{0}] host={1} msg={2}",
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        sender.Address,
                        message
                    );

                    SaveLog(log);
                    Event(log);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    break;
                }
            }
        }


        protected override void OnExit()
        {
                running = false;

                if (listener != null)
                {
                    listener.Close();
                }

                if (receiveThread != null)
                {
                    receiveThread.Join(1000);
                }
        }
        void SaveLog(string log)
            {
                lock (logLock)
                {
                    logs.Enqueue(log);

                    while (logs.Count > maxLogs)
                    {
                        logs.Dequeue();
                    }
                }
            }



    protected override bool HandleExtra(string cmd)
   {
        if (cmd == "show logs")
        {
            string[] snapshot;

            lock (logLock)
            {
                snapshot = logs.ToArray();
            }

            lock (ConsoleLock)
            {
                foreach (string log in snapshot)
                {
                    Console.WriteLine(log);
                }
            }

            return true;
        }

        return false;
    }
}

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


/*
 SUNUM OZETI
 - Start(): UDP soketi IP ve porta bind edilir.
 - ReceiveLoop(): UDP datagrami alinir.
 - Receive(ref sender): Kaynak adres elde edilir.
 - GetString(): Gelen payload metne donusturulur.
 - SaveLog(): FIFO kuyrugu yonetilir.
 - HandleExtra(): show logs komutu islenir.
 - OnExit(): Soket ve dinleme thread'i kapatilir.
*/