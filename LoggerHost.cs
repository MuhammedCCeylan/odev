// LoggerHost - Sorumlu: Will Smith - 127.0.0.9 -> LogServer
// TODO: C# 5, tek dosya; Host/StaticHost gomulu (show ip, echo, exit, quit, prompt >)

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;


class LoggerHost : StaticHost
{
    string serverIp = "127.0.0.5";
    int serverPort = 5514;

    UdpClient client;
    IPEndPoint serverEndpoint;

    static void Main(string[] args)
    {
        new LoggerHost().Start(args);
    }

    void Start(string[] args)
    {
        Ip = "127.0.0.9";

        LoadConf("LoggerHost.conf", args);

        serverIp = Get("server_ip", "127.0.0.5");

        int p;

        if (int.TryParse(Get("server_port", "5514"), out p)
            && p >= 1 && p <= 65535)
        {
            serverPort = p;
        }

        if (!IsLoopback(Ip) || !IsLoopback(serverIp))
        {
            Console.WriteLine("Invalid IP address.");
            return;
        }

        try
        {
            client = new UdpClient(
                new IPEndPoint(IPAddress.Parse(Ip), 0)
            );

            serverEndpoint = new IPEndPoint(
                IPAddress.Parse(serverIp), serverPort
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        Console.WriteLine(string.Format(
            "LoggerHost starting. IP={0}, LogServer={1}:{2}",
            Ip, serverIp, serverPort
        ));

        SendLog(string.Format(
        "LoggerHost ({0}) starting.", Ip
        ));
    RunLoggerConsole();
    }

    bool SendLog(string message)
    {
        try
        {
            // UDP datagraminin payload alani hazirlanir.
            byte[] data = Encoding.UTF8.GetBytes(message);

            // Datagram hedef IP ve porta gonderilir.
            client.Send(data, data.Length, serverEndpoint);

            return true;
        }
        catch (SocketException ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }

    protected override bool HandleExtra(string cmd)
    {
        if (cmd.StartsWith("log "))
        {
            string message = cmd.Substring(4);

            if (SendLog("source=CONSOLE event=" + message))
            {
                Console.WriteLine("Log sent.");
            }

            return true;
        }

            return false;
    }

    protected override void OnExit()
    {
       if (client != null)
    {
        SendLog(string.Format(
            "LoggerHost ({0}) exiting", Ip
        ));

        client.Close();
    }

    Console.WriteLine("exiting...");
    }


    void RunLoggerConsole()
    {
        Prompt();

        string line;

        while ((line = Console.ReadLine()) != null)
        {
            line = line.Trim();

            if (line.Length == 0)
            {
                Prompt();
                continue;
            }

            // Kullanici komutunu otomatik logla.
            // log komutu HandleExtra icinde ayri loglanir.
            if (!line.StartsWith("log "))
            {
                SendLog("source=CONSOLE cmd="
                    + line.Replace(' ', '_'));
            }

            if (line == "exit" || line == "quit")
                break;

            else if (line == "show ip")
                Console.WriteLine("IP: " + Ip);

            else if (line.StartsWith("echo "))
                Console.WriteLine(line.Substring(5));

            else if (line == "echo")
                Console.WriteLine();

            else if (!HandleExtra(line))
                Console.WriteLine("Unknown command: " + line);

            Prompt();
    }

    OnExit();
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



/*
 SUNUM OZETI
 - Start(): Kaynak IP ve hedef endpoint belirlenir.
 - SendLog(): UDP payload byte dizisine donusturulur.
 - client.Send(): UDP datagrami gonderilir.
 - RunLoggerConsole(): Komutlar otomatik loglanir.
 - HandleExtra(): Ozel log mesajlari gonderilir.
 - OnExit(): Kapanis logu gonderilir ve soket kapatilir.
*/
