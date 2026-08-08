using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace PSXMaster.Core;

public delegate void DestroyDelegate(Client client);
public delegate void UpdataUrlLog(UrlInfo urlinfo);

public class PSXTools
{
    public static List<IPAddress> GetHostIp()
    {
        IPHostEntry ipHost = Dns.GetHostEntry(Dns.GetHostName());

        return ipHost.AddressList
                .Where(p => p.AddressFamily == AddressFamily.InterNetwork)
                .ToList();
    }


    /// <summary>
    /// Shuts a socket down, ignoring sockets that are null or already closed.
    /// </summary>
    public static void SafeShutdown(Socket? socket)
    {
        try
        {
            socket?.Shutdown(SocketShutdown.Both);
        }
        catch
        {
        }
    }

    /// <summary>
    /// Splits the configured file name rules (e.g. "*.pkg|*.pup") into single rules.
    /// </summary>
    public static string[] GetRules()
    {
        return Settings.Rule?.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
    }

    public static bool RegexUrl(string? urls)
    {
        string[] rules = GetRules();
        if (rules.Length <= 0 || string.IsNullOrEmpty(urls))
        {
            return false;
        }

        return
            rules.Select(rule => new Regex(rule.ToLower().Replace(".", @"\.").Replace("*", ".*?")))
                 .Any(regex => regex.Match(urls.ToLower()).Success);
    }
}
