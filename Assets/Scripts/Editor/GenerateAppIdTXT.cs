using System.IO;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class SteamAppIdPostBuild : IPostprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        var dir = Path.GetDirectoryName(report.summary.outputPath);
        File.WriteAllText(Path.Combine(dir, "steam_appid.txt"), "480");
    }
}
