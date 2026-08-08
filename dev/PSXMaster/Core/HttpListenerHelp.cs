using System.Net;
using System.Net.Sockets;

namespace PSXMaster.Core;

public sealed partial class HttpListenerHelp : Listener
{
    public UpdataUrlLog? UpdataUrlLog;

    public HttpListenerHelp(int port)
        : this(IPAddress.Any, port)
    {
    }

    public HttpListenerHelp(IPAddress address, int port)
        : base(port, address)
    {
    }

    public HttpListenerHelp(IPAddress address, int port, UpdataUrlLog updataurlLog)
        : base(port, address)
    {
        UpdataUrlLog = updataurlLog;
    }

    public override string ConstructString => $"Host:{Address};Port:{Port}";

    public override void OnAccept(IAsyncResult ar)
    {
        try
        {
            Socket? clientSocket = ListenSocket?.EndAccept(ar);
            if (clientSocket != null)
            {
                HttpClient client = new(clientSocket, RemoveClient, UpdataUrlLog!);
                AddClient(client);
                client.StartHandshake();
            }
        }
        catch (ObjectDisposedException)
        {
            return;
        }
        catch (Exception ex)
        {
            Logger?.Error(ex, "Accepting an incoming connection on {Address}:{Port} failed", Address, Port);
        }
        try
        {
            ListenSocket?.BeginAccept(OnAccept, ListenSocket);
        }
        catch (Exception ex)
        {
            Logger?.Error(ex, "Listener on {Address}:{Port} stopped accepting connections", Address, Port);
            Dispose();
        }
    }

    public override string ToString()
    {
        return ($"HTTP service on {Address}:{Port}");
    }
}
