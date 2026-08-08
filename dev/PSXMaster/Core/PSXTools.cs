using System.Net;
using System.Net.Sockets;

namespace PSXMaster.Core;

public delegate void DestroyDelegate(Client client);
public delegate void UpdataUrlLog(UrlInfo urlinfo);

public partial class PSXTools
{
    public static List<IPAddress> GetHostIp()
    {
        IPHostEntry ipHost = Dns.GetHostEntry(Dns.GetHostName());

        return ipHost.AddressList
                .Where(p => p.AddressFamily == AddressFamily.InterNetwork)
                .ToList();
    }

    public static bool RegexUrl(string? urls)
    {
        return RegexUrl(urls, Settings.Rule);
    }
}
