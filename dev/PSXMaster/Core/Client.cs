using System.Net;
using System.Net.Sockets;

namespace PSXMaster.Core;

public abstract class Client : IDisposable
{
    private readonly DestroyDelegate? _destroyer;
    private readonly byte[] _buffer;
    private readonly byte[] _remoteBuffer;
    private Socket? _clientSocket;
    private Socket? _destinationSocket;

    protected Client()
    {
        _buffer = new byte[Settings.TransferBuffer.Size];
        _remoteBuffer = new byte[Settings.TransferBuffer.Size / 2];
        ClientSocket = null;
        _destroyer = null;
    }

    protected Client(Socket clientSocket, DestroyDelegate destroyer)
    {
        _buffer = new byte[Settings.TransferBuffer.Size];
        _remoteBuffer = new byte[Settings.TransferBuffer.Size / 2];
        ClientSocket = clientSocket;
        _destroyer = destroyer;
    }

    public byte[] Buffer => _buffer;

    public Socket? ClientSocket
    {
        get => _clientSocket;
        set
        {
            _clientSocket?.Close();
            _clientSocket = value;
        }
    }

    public Socket? DestinationSocket
    {
        get => _destinationSocket;
        set
        {
            _destinationSocket?.Close();
            _destinationSocket = value;
        }
    }

    public byte[] RemoteBuffer => _remoteBuffer;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                ClientSocket?.Shutdown(SocketShutdown.Both);
            }
            catch (Exception ex)
            {
                Logger?.Debug(ex, "Shutting down the client socket failed");
            }
            try
            {
                DestinationSocket?.Shutdown(SocketShutdown.Both);
            }
            catch (Exception ex)
            {
                Logger?.Debug(ex, "Shutting down the destination socket failed");
            }
            ClientSocket?.Close();
            DestinationSocket?.Close();
            ClientSocket = null;
            DestinationSocket = null;
            _destroyer?.Invoke(this);
        }
    }

    public void OnClientReceive(IAsyncResult ar)
    {
        try
        {
            if (ClientSocket == null)
            {
                return;
            }

            int size = ClientSocket.EndReceive(ar);
            if (size > 0 && DestinationSocket != null)
            {
                DestinationSocket.BeginSend(Buffer, 0, size, SocketFlags.None, OnRemoteSent, DestinationSocket);
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnClientReceive));
        }
    }

    public void OnClientSent(IAsyncResult ar)
    {
        try
        {
            if (ClientSocket != null && ClientSocket.EndSend(ar) > 0)
            {
                DestinationSocket?.BeginReceive(RemoteBuffer, 0, RemoteBuffer.Length, SocketFlags.None,
                                               OnRemoteReceive, DestinationSocket);
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnClientSent));
        }
    }

    public void OnRemoteReceive(IAsyncResult ar)
    {
        try
        {
            if (DestinationSocket != null)
            {
                int size = DestinationSocket.EndReceive(ar);
                if (size > 0 && ClientSocket != null)
                {
                    ClientSocket.BeginSend(RemoteBuffer, 0, size, SocketFlags.None, OnClientSent, ClientSocket);
                }
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnRemoteReceive));
        }
    }

    public void OnRemoteSent(IAsyncResult ar)
    {
        try
        {
            if (DestinationSocket?.EndSend(ar) > 0 && ClientSocket != null)
            {
                ClientSocket.BeginReceive(Buffer, 0, Buffer.Length, SocketFlags.None, OnClientReceive, ClientSocket);
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnRemoteSent));
        }
    }

    /// <summary>
    /// Logs a failure that happened while relaying data and tears down the connection. Socket
    /// failures are expected when a peer goes away and are logged at a lower level.
    /// </summary>
    protected void DisposeAfterFailure(Exception ex, string operation)
    {
        if (ex is SocketException or ObjectDisposedException)
        {
            Logger?.Debug(ex, "Connection closed during {Operation}", operation);
        }
        else
        {
            Logger?.Error(ex, "Unexpected failure during {Operation}", operation);
        }

        Dispose();
    }

    public abstract void StartHandshake();

    public void StartRelay()
    {
        try
        {
            if (ClientSocket != null)
            {
                ClientSocket.BeginReceive(Buffer, 0, Buffer.Length, SocketFlags.None, OnClientReceive, ClientSocket);
                DestinationSocket?.BeginReceive(RemoteBuffer, 0, RemoteBuffer.Length, SocketFlags.None, OnRemoteReceive,
                                               DestinationSocket);
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(StartRelay));
        }
    }

    public override string ToString()
    {
        try
        {
            return ($"connecting： {((IPEndPoint)DestinationSocket!.RemoteEndPoint!).Address}");
        }
        catch (Exception ex)
        {
            Logger?.Debug(ex, "Unable to describe the destination endpoint of the connection");
            return "Connection established successfully";
        }
    }
}
