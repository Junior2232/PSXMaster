using System.Text.RegularExpressions;

namespace PSXMaster.Core;

public partial class PSXTools
{
    public static bool RegexUrl(string? urls, string? rule)
    {
        if (string.IsNullOrEmpty(urls) || string.IsNullOrEmpty(rule))
        {
            return false;
        }

        string[] rules = rule.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
        if (rules.Length <= 0)
        {
            return false;
        }

        return
            rules.Select(r => new Regex(r.ToLower().Replace(".", @"\.").Replace("*", ".*?")))
                 .Any(regex => regex.Match(urls.ToLower()).Success);
    }
}
