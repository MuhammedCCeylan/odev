// TELNETServer - Sorumlu: Huzeyfe - 127.0.0.1:23 TCP
// Derleme : csc /out:TELNETServer.exe TELNETServer.cs   (C# 5)
// Calistir: TELNETServer [ip] [port]

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

// ---------------------------------------------------------------------------
// HOST: tum uygulamalarin ortak komutlari (show ip, echo, exit, quit)
// ---------------------------------------------------------------------------
class Host
{
    public IPAddress Ip = IPAddress.Any;

    // Ayni metodu hem klavye hem TELNET istemcisi kullanir.
    public string Execute(string line, out bool exit)
    {
        exit = false;
        line = line.Trim();
        string lower = line.ToLowerInvariant();

        if (lower == "") return null;
        if (lower == "show ip") return Ip.ToString();
        if (lower == "echo") return "";
        if (lower.StartsWith("echo ", StringComparison.Ordinal)) return line.Substring(5);
        if (lower == "exit" || lower == "quit") { exit = true; return null; }
        return "Unknown command: " + line;
    }
}

// ---------------------------------------------------------------------------
// STATICHOST: sabit IP/port. Oncelik: arguman > conf dosyasi > varsayilan
// ---------------------------------------------------------------------------
class StaticHost : Host
{
    public int Port;

    public StaticHost(string defaultIp, int defaultPort)
    {
        Ip = IPAddress.Parse(defaultIp);
        Port = defaultPort;
    }

    public void LoadConfig(string fileName)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        if (!File.Exists(path)) return;

        foreach (string raw in File.ReadAllLines(path))
        {
            string line = raw.Trim();
            int eq = line.IndexOf('=');
            if (line.StartsWith("#", StringComparison.Ordinal) || eq < 0) continue;

            string key = line.Substring(0, eq).Trim().ToLowerInvariant();
            string val = line.Substring(eq + 1).Trim();
            if (key == "ip") SetIp(val);
            else if (key == "port") SetPort(val);
        }
    }

    public void LoadArguments(string[] args)
    {
        if (args.Length > 0) SetIp(args[0]);
        if (args.Length > 1) SetPort(args[1]);
    }

    void SetIp(string text)
    {
        IPAddress parsed;
        if (!IPAddress.TryParse(text, out parsed) || parsed.AddressFamily != AddressFamily.InterNetwork)
            throw new FormatException("Invalid IPv4 address: " + text);
        Ip = parsed;
    }

    void SetPort(string text)
    {
        int parsed;
        if (!int.TryParse(text, out parsed) || parsed < 1 || parsed > 65535)
            throw new FormatException("Invalid port: " + text);
        Port = parsed;
    }
}

// ---------------------------------------------------------------------------
// TELNET protokol sabitleri (RFC 854, ECHO: RFC 857)
// ---------------------------------------------------------------------------
static class Telnet
{
    public const byte WILL = 251;   // "Bu secenegi ben uygulayacagim"
    public const byte WONT = 252;   // "Uygulamayacagim"
    public const byte DO   = 253;   // "Bu secenegi sen uygula"
    public const byte DONT = 254;   // "Sen uygulama"
    public const byte IAC  = 255;   // Interpret As Command: sonraki bayt komut

    public const byte OPT_ECHO = 1; // Desteklenen tek secenek: ECHO

    // TELNET kontrol paketinin hazirlandigi yer (3 bayt: IAC + komut + secenek)
    public static byte[] BuildPacket(byte command, byte option)
    {
        byte[] packet = new byte[3];
        packet[0] = IAC;
        packet[1] = command;
        packet[2] = option;
        return packet;
    }
}

// ---------------------------------------------------------------------------
// Her bagli istemci icin ayri nesne ve ayri thread (birbirini etkilemez)
// ---------------------------------------------------------------------------
class TelnetSession
{
    // TCP bayt akisidir: 3 baytlik IAC paketi iki Read cagrisina bolunebilir
    enum State { Data, Iac, Option }

    readonly TcpClient client;
    readonly NetworkStream stream;
    readonly Host host;
    readonly string remote;

    readonly StringBuilder line = new StringBuilder();
    State state = State.Data;
    byte pendingCommand;
    bool lastWasCr;
    bool echoOn;
    bool finished;

    public TelnetSession(TcpClient client, Host host)
    {
        this.client = client;
        this.host = host;
        client.NoDelay = true;
        stream = client.GetStream();
        remote = client.Client.RemoteEndPoint.ToString();
    }

    public void Run()
    {
        string reason = "closed by client";
        try
        {
            // ECHO'yu teklif et; istemci DO ECHO demeden yanki baslamaz
            SendBytes(Telnet.BuildPacket(Telnet.WILL, Telnet.OPT_ECHO));
            SendText(">");

            byte[] buffer = new byte[1024];
            while (!finished)
            {
                int count = stream.Read(buffer, 0, buffer.Length);
                if (count == 0) break; // Karsi taraf baglantiyi kapatti (FIN)
                for (int i = 0; i < count && !finished; i++)
                    HandleByte(buffer[i]);
            }

            if (finished)
            {
                reason = "exit";
                SendText("Bye\r\n");
                client.Client.Shutdown(SocketShutdown.Send);
            }
        }
        catch (IOException) { reason = "connection lost"; }
        catch (SocketException) { reason = "connection lost"; }
        finally { client.Close(); }

        TELNETServer.WriteEvent("Closed " + remote + " (" + reason + ")");
    }

    // IAC kontrol baytlarini normal metinden ayirir
    void HandleByte(byte b)
    {
        if (state == State.Data)
        {
            if (b == Telnet.IAC) state = State.Iac;
            else HandleChar(b);
        }
        else if (state == State.Iac)
        {
            if (b >= Telnet.WILL && b <= Telnet.DONT)
            {
                pendingCommand = b;
                state = State.Option;
            }
            else state = State.Data;
        }
        else // State.Option
        {
            state = State.Data;
            HandleOption(pendingCommand, b);
        }
    }

    void HandleOption(byte command, byte option)
    {
        if (option != Telnet.OPT_ECHO) return; // Diger secenekler desteklenmiyor

        if (command == Telnet.DO)
        {
            echoOn = true;
            TELNETServer.WriteEvent("[" + host.Ip + "] TELNET (" + remote + "): ECHO on");
        }
        else if (command == Telnet.DONT)
        {
            echoOn = false;
            SendBytes(Telnet.BuildPacket(Telnet.WONT, Telnet.OPT_ECHO));
            TELNETServer.WriteEvent("[" + host.Ip + "] TELNET (" + remote + "): ECHO off");
        }
    }

    void HandleChar(byte b)
    {
        bool afterCr = lastWasCr;
        lastWasCr = (b == '\r');
        if (afterCr && (b == '\n' || b == 0)) return; // CR LF veya CR NUL'un ikinci bayti

        if (b == '\r' || b == '\n')
        {
            if (echoOn) SendText("\r\n");
            string text = line.ToString();
            line.Length = 0;
            HandleLine(text);
        }
        else if (b == 8 || b == 127) // Silme tusu (Backspace / Delete)
        {
            if (line.Length > 0)
            {
                line.Length--;
                if (echoOn) SendText("\b \b");
            }
        }
        else if (b >= 32) // Yazdirilabilir karakter
        {
            char c = Console.OutputEncoding.GetString(new byte[] { b })[0]; // Turkce harf (Windows: 857)
            line.Append(c);
            if (echoOn) SendText(c.ToString());
        }
    }

    void HandleLine(string text)
    {
        if (text.Trim() != "")
            TELNETServer.WriteEvent("[" + host.Ip + "] TELNET (" + remote + "): " + text);

        bool exit;
        string output = host.Execute(text, out exit);
        if (exit) { finished = true; return; }
        if (output != null) SendText(output + "\r\n");
        SendText(">");
    }

    void SendText(string text) { SendBytes(Console.OutputEncoding.GetBytes(text)); }
    void SendBytes(byte[] data) { stream.Write(data, 0, data.Length); }
}

// ---------------------------------------------------------------------------
// ANA PROGRAM: soketi acar, baglantilari ve klavyeyi ayni anda dinler
// ---------------------------------------------------------------------------
class TELNETServer
{
    static readonly object consoleLock = new object();
    static volatile bool stopping;

    static int Main(string[] args)
    {
        StaticHost host = new StaticHost("127.0.0.1", 23);
        TcpListener listener;
        try
        {
            host.LoadConfig("TELNETServer.conf");
            host.LoadArguments(args);
            listener = new TcpListener(host.Ip, host.Port); // TCP soketi olusur
            listener.Start();                               // bind + listen
        }
        catch (FormatException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("Usage: TELNETServer [ip] [port]");
            return 1;
        }
        catch (SocketException e)
        {
            Console.WriteLine("Cannot listen on " + host.Ip + ":" + host.Port + " - " + e.Message);
            return 1;
        }

        Console.WriteLine("TELNET listening on " + host.Ip + ":" + host.Port);

        Thread acceptThread = new Thread(delegate() { AcceptLoop(listener, host); });
        acceptThread.IsBackground = true;
        acceptThread.Start();

        ConsoleLoop(host);

        stopping = true;
        listener.Stop();
        return 0;
    }

    static void AcceptLoop(TcpListener listener, Host host)
    {
        while (!stopping)
        {
            try
            {
                TcpClient client = listener.AcceptTcpClient(); // 3'lu el sikisma bitince doner
                WriteEvent("Accepted " + client.Client.RemoteEndPoint +
                           " on " + client.Client.LocalEndPoint);

                TelnetSession session = new TelnetSession(client, host);
                Thread t = new Thread(delegate() { session.Run(); });
                t.IsBackground = true;
                t.Start();
            }
            catch (SocketException) { }
            catch (InvalidOperationException) { }
        }
    }

    static void ConsoleLoop(Host host)
    {
        while (true)
        {
            lock (consoleLock) Console.Write(">");
            string line = Console.ReadLine();
            if (line == null) return;

            bool exit;
            string output = host.Execute(line, out exit);
            if (exit) return;
            if (output != null) lock (consoleLock) Console.WriteLine(output);
        }
    }

    public static void WriteEvent(string text)
    {
        lock (consoleLock)
        {
            Console.WriteLine();
            Console.WriteLine(text);
            Console.Write(">");
        }
    }
}
