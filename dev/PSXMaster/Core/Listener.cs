using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace PSXMaster.Core;

public abstract class Listener : IDisposable
{
    private readonly ArrayList _clients;
    private IPAddress? _mAddress;
    private Socket? _listenSocket;
    private int _port;

    protected Listener(int port, IPAddress address)
    {
        _clients = new ArrayList();
        IsDisposed = false;
        Port = port;
        Address = address;
    }

    public IPAddress? Address
    {
        get => _mAddress;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(Address));
            }
            _mAddress = value;
            Restart();
        }
    }

    public ArrayList Clients => _clients;

    public abstract string ConstructString { get; }

    public bool IsDisposed { get; private set; }

    public bool Listening => ListenSocket != null;

    public Socket? ListenSocket
    {
        get => _listenSocket;
        set => _listenSocket = value;
    }

    public int Port
    {
        get => _port;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException(nameof(Port));
            }
            _port = value;
            Restart();
        }
    }

    public void Dispose()
    {
        Dispose(IsDisposed);
        if (IsDisposed)
        {
            GC.SuppressFinalize(this);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            while (Clients.Count > 0)
            {
                ((Client)Clients[0]!).Dispose();
            }
            try
            {
                ListenSocket?.Shutdown(SocketShutdown.Both);
            }
            catch (Exception ex)
            {
                Logger?.Debug(ex, "Shutting down the listening socket on {Address}:{Port} failed", Address, Port);
            }
            finally
            {
                ListenSocket?.Close();
                IsDisposed = true;
            }
        }
    }

    public void AddClient(Client client)
    {
        if (Clients.IndexOf(client) == -1)
        {
            Clients.Add(client);
        }
    }

    ~Listener()
    {
        Dispose();
    }

    public Client? GetClientAt(int index)
    {
        if ((index >= 0) && (index < GetClientCount()))
        {
            return (Client)Clients[index]!;
        }
        return null;
    }

    public int GetClientCount()
    {
        return Clients.Count;
    }

    public static IPAddress GetLocalExternalIp()
    {
        try
        {
            IPHostEntry entry = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress t in entry.AddressList)
            {
                if (IsRemoteIp(t))
                {
                    return t;
                }
            }
            return entry.AddressList[0];
        }
        catch (Exception ex)
        {
            Logger?.Warning(ex, "Unable to resolve the local external IP address, falling back to {Address}", IPAddress.Any);
            return IPAddress.Any;
        }
    }

    public static IPAddress GetLocalInternalIp()
    {
        try
        {
            IPHostEntry entry = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress t in entry.AddressList)
            {
                if (IsLocalIp(t))
                {
                    return t;
                }
            }
            return entry.AddressList[0];
        }
        catch (Exception ex)
        {
            Logger?.Warning(ex, "Unable to resolve the local internal IP address, falling back to {Address}", IPAddress.Any);
            return IPAddress.Any;
        }
    }

    public static bool IsLocalIp(IPAddress ip)
    {
        byte num = (byte)Math.Floor((double)(ip.GetAddressBytes().LongLength % 256));
        byte num2 = (byte)Math.Floor((double)(ip.GetAddressBytes().LongLength % 65536 / 256));
        return (num == 10) || ((num == 0xac) && (num2 >= 0x10) && (num2 <= 0x1f)) ||
                ((num == 0xc0) && (num2 == 0xa8));
    }

    public static bool IsRemoteIp(IPAddress ip)
    {
        byte num = (byte)Math.Floor((double)(ip.GetAddressBytes().LongLength % 256));
        byte num2 = (byte)Math.Floor((double)(ip.GetAddressBytes().LongLength % 65536 / 256));
        return (num != 10) && ((num != 0xac) || (num2 < 0x10) || (num2 > 0x1f)) &&
                  ((num != 0xc0) || (num2 != 0xa8)) &&
                 (!ip.Equals(IPAddress.Any) && !ip.Equals(IPAddress.Loopback)) && !ip.Equals(IPAddress.Broadcast);
    }

    public abstract void OnAccept(IAsyncResult ar);

    public void RemoveClient(Client client)
    {
        try
        {
            if (client != null && Clients.Contains(client))
            {
                Clients.Remove(client);
            }
        }
        catch (Exception ex)
        {
            Logger?.Error(ex, "Removing a client from the listener on {Address}:{Port} failed", Address, Port);
        }
    }

    public void Restart()
    {
        if (ListenSocket != null)
        {
            ListenSocket.Close();
            Start();
        }
    }

    public void Start()
    {
        try
        {
            ListenSocket = new Socket(Address!.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            ListenSocket.Bind(new IPEndPoint(Address, Port));
            ListenSocket.Listen(50);
            ListenSocket.BeginAccept(OnAccept, ListenSocket);
        }
        catch (Exception ex)
        {
            Logger?.Error(ex, "Unable to start listening on {Address}:{Port}", Address, Port);
            try
            {
                ListenSocket?.Close();
            }
            catch (Exception closeEx)
            {
                Logger?.Debug(closeEx, "Closing the listening socket on {Address}:{Port} failed", Address, Port);
            }
            ListenSocket = null;
            throw new InvalidOperationException($"Unable to start listening on {Address}:{Port}. {ex.Message}", ex);
        }
    }

    public abstract override string ToString();
}
