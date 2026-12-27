using System.IO;
using System.Text.RegularExpressions;

namespace Snap.Hutao.Extended.Test.IncomingFeature;

[TestClass]
public partial class UnUsedResourceStringTest
{
    [TestMethod]
    public void GetAllUnUsedResourceStrings()
    {
        string path = AppContext.BaseDirectory;
        for(int i = 0; i < 5; i++)
        {
            path = Path.GetDirectoryName(path)!;
        }

        string resxPath = Path.Combine(path, @"Snap.Hutao.Extended\Resource\Localization\SH.resx");
        MatchCollection matches = DataRegex.Matches(File.ReadAllText(resxPath));
        HashSet<string> strings = matches.Select(m => m.Groups[1].Value).ToHashSet();


        foreach (ref string file in Directory.GetFiles(path,"*", SearchOption.AllDirectories).AsSpan())
        {
            if (Path.GetExtension(file) is not (".cs" or ".xaml"))
            {
                continue;
            }

            if (file.Contains("Snap.Hutao.Extended.Test", StringComparison.OrdinalIgnoreCase) ||
                file.Contains("Snap.Hutao.Extended\\obj", StringComparison.OrdinalIgnoreCase) ||
                file.Contains("Snap.Hutao.Extended\\bin", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string content = File.ReadAllText(file);
            foreach (string str in strings)
            {
                if (content.Contains(str, StringComparison.Ordinal))
                {
                    strings.Remove(str);
                }
            }
        }

        foreach (string str in strings)
        {
            if (str.StartsWith("Server", StringComparison.Ordinal))
            {
                continue;
            }

            Console.WriteLine(str);
        }
    }

    [GeneratedRegex("""
        data name="(.*?)" xml:space="preserve"
        """)]
    private partial Regex DataRegex { get; }
}