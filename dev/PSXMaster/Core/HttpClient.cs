using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace PSXMaster.Core;

public sealed partial class HttpClient : Client
{
    private readonly UpdataUrlLog _updataUrlLog;
    private string? _mHttpPost;
    private LocalFile? _mLocalFile;
    private readonly UrlInfo _uinfo = new();

    public HttpClient(Socket clientSocket, DestroyDelegate destroyer, UpdataUrlLog updataUrlLog) : base(clientSocket, destroyer)
    {
        _updataUrlLog = updataUrlLog;
    }

    private Dictionary<string, string>? HeaderFields { get; set; }

    private string? HttpQuery { get; set; }

    private string? HttpRequestType { get; set; }

    private string? HttpVersion { get; set; }

    public string? RequestedPath { get; set; }

    public string? RequestedUrl { get; set; }

    private void QueryHandle(string query)
    {
        HeaderFields = ParseQuery(query);
        if ((HeaderFields == null) || !HeaderFields.ContainsKey("Host"))
        {
            SendBadRequest();
        }
        else
        {
            int num;
            string requestedPath;
            int index;
            if (HttpRequestType!.ToUpper().Equals("CONNECT"))
            {
                index = RequestedPath!.IndexOf(":");
                if (index >= 0)
                {
                    requestedPath = RequestedPath[..index];
                    if (RequestedPath.Length > (index + 1))
                    {
                        if (!int.TryParse(RequestedPath[(index + 1)..], out num))
                        {
                            Logger?.Warning("Rejecting CONNECT request with an invalid port: {RequestedPath}", RequestedPath);
                            SendBadRequest();
                            return;
                        }
                    }
                    else
                    {
                        num = 443;
                    }
                }
                else
                {
                    requestedPath = RequestedPath;
                    num = 80;
                }
            }
            else
            {
                index = HeaderFields["Host"].IndexOf(":");
                if (index > 0)
                {
                    requestedPath = HeaderFields["Host"][..index];
                    if (!int.TryParse(HeaderFields["Host"][(index + 1)..], out num))
                    {
                        Logger?.Warning("Rejecting request with an invalid port in the Host header: {Host}", HeaderFields["Host"]);
                        SendBadRequest();
                        return;
                    }
                }
                else
                {
                    requestedPath = HeaderFields["Host"];
                    num = 80;
                }
                if (HttpRequestType.ToUpper().Equals("POST"))
                {
                    int tempnum = query.IndexOf("\r\n\r\n");
                    if (tempnum >= 0)
                    {
                        _mHttpPost = query[(tempnum + 4)..];
                    }
                }
            }

            string localFile = string.Empty;
            if (PSXTools.RegexUrl(RequestedUrl!))
            {
                localFile = UrlOperate.MatchFile(RequestedUrl!);
            }

            _uinfo.PsnUrl = string.IsNullOrEmpty(_uinfo.PsnUrl) ? RequestedUrl : _uinfo.PsnUrl;
            if (!HttpRequestType.ToUpper().Equals("CONNECT") && localFile != string.Empty && File.Exists(localFile))
            {
                _uinfo.ReplacePath = localFile;
                _updataUrlLog(_uinfo);
                SendLocalFile(localFile, HeaderFields.ContainsKey("Range") ? HeaderFields["Range"] : null, HeaderFields.ContainsKey("Proxy-Connection") ? HeaderFields["Proxy-Connection"] : null);
            }
            else
            {
                try
                {
                    IPAddress hostIp = Dns.GetHostEntry(requestedPath).AddressList[0];
                    IPEndPoint remoteEp = new(hostIp, num);
                    DestinationSocket = new Socket(remoteEp.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    if (HeaderFields.ContainsKey("Proxy-Connection") &&
                        HeaderFields["Proxy-Connection"].ToLower().Equals("keep-alive"))
                    {
                        DestinationSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, 1);
                    }
                    DestinationSocket.BeginConnect(remoteEp, OnConnected, DestinationSocket);

                    _uinfo.Host = hostIp.ToString();
                    _uinfo.ReplacePath = string.Empty;
                    _updataUrlLog(_uinfo);
                }
                catch (Exception ex)
                {
                    Logger?.Error(ex, "Unable to connect to {Host}:{Port} for {RequestedUrl}", requestedPath, num, RequestedUrl);
                    SendBadRequest();
                }
            }
        }
    }

    private Dictionary<string, string> ParseQuery(string query)
    {
        int index;
        Dictionary<string, string> dictionary = new();
        string[] strArray = query.Replace("\r\n", "\n").Split(new[] { '\n' });
        if (strArray.Length > 0)
        {
            index = strArray[0].IndexOf(' ');
            if (index > 0)
            {
                HttpRequestType = strArray[0][..index];
                strArray[0] = strArray[0][index..].Trim();
            }
            index = strArray[0].LastIndexOf(' ');
            if (index > 0)
            {
                HttpVersion = strArray[0][index..].Trim();
                RequestedUrl = strArray[0][..index];
            }
            else
            {
                RequestedUrl = strArray[0];
            }
            if (!string.IsNullOrEmpty(RequestedUrl) && RequestedUrl.ToLower().StartsWith("http"))
            {
                if (RequestedUrl.ToLower().StartsWith("http://"))
                {
                    index = RequestedUrl.IndexOf('/', 7);
                }
                else if (RequestedUrl.ToLower().StartsWith("https://"))
                {
                    index = RequestedUrl.IndexOf('/', 8);
                }

                RequestedPath = index == -1 ? "/" : RequestedUrl[index..];
            }
            else
            {
                RequestedPath = RequestedUrl;
            }
        }
        for (int i = 1; i < strArray.Length; i++)
        {
            index = strArray[i].IndexOf(":");
            if ((index <= 0) || (index >= (strArray[i].Length - 1)))
            {
                continue;
            }

            string headerName = strArray[i][..index];
            if (!dictionary.TryAdd(headerName, strArray[i][(index + 1)..].Trim()))
            {
                Logger?.Debug("Ignoring duplicate header {HeaderName} in a request for {RequestedUrl}", headerName, RequestedUrl);
            }
        }
        return dictionary;
    }

    private string RebuildQuery()
    {
        string str = $"{HttpRequestType} {RequestedPath} {HttpVersion}\r\n";
        if (HeaderFields != null)
        {
            str = HeaderFields.Keys.Aggregate(str, (current, s) => $"{current}{s.Replace("Proxy-", "")}: {HeaderFields[s]}\r\n");
            str += "\r\n";
            if (_mHttpPost != null)
            {
                str += _mHttpPost;
            }
        }
        return str;
    }

    private void SendLocalFile(string? localFile, string? requestRange, string? connection)
    {
        string responseStr;
        try
        {
            _mLocalFile = new LocalFile(localFile!);
            responseStr = BuildResponse(requestRange!, connection!, out long startRange);
            _mLocalFile.FileStream!.Seek(startRange, SeekOrigin.Begin);
        }
        catch (Exception ex)
        {
            Logger?.Error(ex, "Unable to serve local file {LocalFile} for {RequestedUrl}", localFile, RequestedUrl);
            CloseLocalFile();
            SendBadRequest();
            return;
        }

        try
        {
            ClientSocket?.BeginSend(Encoding.ASCII.GetBytes(responseStr), 0, responseStr.Length, SocketFlags.None, OnLocalFileSent, ClientSocket);
        }
        catch (Exception ex)
        {
            CloseLocalFile();
            DisposeAfterFailure(ex, nameof(SendLocalFile));
        }
    }

    private void CloseLocalFile()
    {
        try
        {
            _mLocalFile?.FileStream?.Close();
        }
        catch (Exception ex)
        {
            Logger?.Debug(ex, "Closing the local file stream of {LocalFile} failed", _mLocalFile?.Filepath);
        }
    }

    private string BuildResponse(string requestRange, string connection, out long startRange)
    {
        string status = "200 OK";
        startRange = 0;
        long endRange = _mLocalFile!.Filesize - 1;

        StringBuilder response = new("HTTP/1.1 {0}\r\n");
        response.Append("Server: Apache\r\n");
        response.Append("Accept-Ranges: bytes\r\n");
        response.Append("Cache-Control: max-age=3600\r\n");
        response.Append("Content-Type: application/octet-stream\r\n");
        if (!string.IsNullOrEmpty(requestRange))
        {
            status = "206 Partial Content";
            string[] rangeParts = requestRange.Split('=');
            if (rangeParts.Length < 2)
            {
                throw new FormatException($"Unsupported Range header '{requestRange}'");
            }

            string rangeStr = rangeParts[1].Trim();
            List<string> temp = rangeStr.Split('-').Select(r => r.Trim()).ToList();
            if (temp.Count < 2 || !long.TryParse(temp[0], out startRange))
            {
                throw new FormatException($"Unsupported Range header '{requestRange}'");
            }

            if (!string.IsNullOrEmpty(temp[1]))
            {
                if (!long.TryParse(temp[1], out endRange))
                {
                    throw new FormatException($"Unsupported Range header '{requestRange}'");
                }
            }
            else
            {
                rangeStr += (_mLocalFile.Filesize - 1);
            }

            rangeStr += $"/{_mLocalFile.Filesize}";

            response.Append(string.Format("Content-Range: bytes {0}\r\n", rangeStr));
        }
        response.Append("Date: {1}\r\n");
        response.Append("Last-Modified: {2}\r\n");
        response.Append("Content-Length: {3}\r\n");
        if (string.IsNullOrEmpty(connection))
        {
            connection = "close";
        }

        response.Append(string.Format("Connection: {0}\r\n\r\n", connection));

        string responseStr = string.Format(response.ToString(), status, DateTime.Now.ToUniversalTime().ToString("r"), _mLocalFile.LastModified.ToUniversalTime().ToString("r"), endRange + 1 - startRange);
        return responseStr;
    }

    private void SendBadRequest()
    {
        const string s =
            "HTTP/1.1 400 Bad Request\r\nConnection: close\r\nContent-Type: text/html\r\n\r\nBad Request";
        try
        {
            ClientSocket?.BeginSend(Encoding.ASCII.GetBytes(s), 0, s.Length, SocketFlags.None, OnErrorSent, ClientSocket);
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(SendBadRequest));
        }
    }

    private bool IsValidQuery(string query)
    {
        if (string.IsNullOrEmpty(query))
        {
            return false;
        }

        HeaderFields = ParseQuery(query);
        return !HttpRequestType!.ToUpper().Equals("POST") || !HeaderFields.ContainsKey("Content-Length");
    }

    private void OnQuerySent(IAsyncResult ar)
    {
        try
        {
            if (DestinationSocket != null && DestinationSocket.EndSend(ar) == -1)
            {
                Dispose();
            }
            else
            {
                StartRelay();
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnQuerySent));
        }
    }

    private void OnReceiveQuery(IAsyncResult ar)
    {
        int num = -1;
        try
        {
            if (ClientSocket != null)
            {
                num = ClientSocket.EndReceive(ar);
            }
        }
        catch (Exception ex)
        {
            Logger?.Debug(ex, "Receiving the request from the client failed");
            num = -1;
        }
        if (num <= 0)
        {
            Dispose();
        }
        else
        {
            HttpQuery += Encoding.ASCII.GetString(Buffer, 0, num);
            if (IsValidQuery(HttpQuery))
            {
                QueryHandle(HttpQuery);
            }
            else
            {
                try
                {
                    ClientSocket?.BeginReceive(Buffer, 0, Buffer.Length, SocketFlags.None, OnReceiveQuery, ClientSocket);
                }
                catch (Exception ex)
                {
                    DisposeAfterFailure(ex, nameof(OnReceiveQuery));
                }
            }
        }
    }

    private void OnConnected(IAsyncResult ar)
    {
        try
        {
            if (DestinationSocket == null)
            {
                return;
            }

            string str;
            DestinationSocket.EndConnect(ar);
            if (HttpRequestType!.ToUpper().Equals("CONNECT"))
            {
                if (ClientSocket != null)
                {
                    str = $"{HttpVersion} 200 Connection established\r\n\r\n";
                    ClientSocket.BeginSend(Encoding.ASCII.GetBytes(str), 0, str.Length, SocketFlags.None, OnOkSent, ClientSocket);
                }
            }
            else
            {
                str = RebuildQuery();
                DestinationSocket.BeginSend(Encoding.ASCII.GetBytes(str), 0, str.Length, SocketFlags.None, OnQuerySent, DestinationSocket);
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnConnected));
        }
    }

    private void OnOkSent(IAsyncResult ar)
    {
        try
        {
            if (ClientSocket != null && ClientSocket.EndSend(ar) == -1)
            {
                Dispose();
            }
            else
            {
                StartRelay();
            }
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnOkSent));
        }
    }

    private void OnErrorSent(IAsyncResult ar)
    {
        try
        {
            ClientSocket?.EndSend(ar);
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(OnErrorSent));
        }
    }

    private void OnLocalFileSent(IAsyncResult ar)
    {
        try
        {
            Socket socket = (Socket)ar.AsyncState!;
            socket.EndSend(ar);
            SendLocalFile(socket);
        }
        catch (Exception ex)
        {
            CloseLocalFile();
            DisposeAfterFailure(ex, nameof(OnLocalFileSent));
        }
    }
    private async void SendLocalFile(Socket socket)
    {
        try
        {
            byte[] buffer = new byte[Settings.TransferBuffer.Size];
            int bytesRead = await Task.Run(() => _mLocalFile!.FileStream!.Read(buffer, 0, Settings.TransferBuffer.Size));
            if (bytesRead > 0)
            {
                await Task.Run(() => socket.BeginSend(buffer, 0, bytesRead, SocketFlags.None, OnLocalFileSent, socket));
            }
            else
            {
                CloseLocalFile();
                Dispose();
            }
        }
        catch (Exception ex)
        {
            CloseLocalFile();
            DisposeAfterFailure(ex, nameof(SendLocalFile));
        }
    }

    public override void StartHandshake()
    {
        try
        {
            ClientSocket?.BeginReceive(Buffer, 0, Buffer.Length, SocketFlags.None, OnReceiveQuery, ClientSocket);
        }
        catch (Exception ex)
        {
            DisposeAfterFailure(ex, nameof(StartHandshake));
        }
    }

    public override string ToString()
    {
        return ToString(false);
    }

    public string ToString(bool withUrl)
    {
        string str;
        try
        {
            if (withUrl)
            {
                return string.Empty;
            }
            if ((DestinationSocket == null) || (DestinationSocket.RemoteEndPoint == null))
            {
                if (ClientSocket != null)
                    str = $"Incoming HTTP connection from {((IPEndPoint)ClientSocket?.RemoteEndPoint!).Address}";
                else
                    str = $"Incoming HTTP connection from {ClientSocket?.RemoteEndPoint}";
            }
            else
            {
                str = $"HTTP connection from {((IPEndPoint)ClientSocket?.RemoteEndPoint!).Address} to {((IPEndPoint)DestinationSocket.RemoteEndPoint).Address} on port {((IPEndPoint)DestinationSocket.RemoteEndPoint).Port.ToString(CultureInfo.InvariantCulture)}";
            }
            if ((HeaderFields != null) && HeaderFields.ContainsKey("Host") && (RequestedPath != null))
            {
                str += $"\r\n requested URL: http://{HeaderFields["Host"]}{RequestedPath}";
            }
        }
        catch (Exception ex)
        {
            Logger?.Debug(ex, "Unable to describe the HTTP connection");
            str = "HTTP Connection";
        }
        return str;
    }
}
