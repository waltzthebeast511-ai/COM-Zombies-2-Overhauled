using UnityEditor;
using System.Linq;
public static class BuildScript {
  public static void BuildAndroid() {
    var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
    var opts = new BuildPlayerOptions { scenes = scenes, locationPathName = "build.apk", target = BuildTarget.Android, options = BuildOptions.None };
    var report = BuildPipeline.BuildPlayer(opts);
    if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Build failed: " + report.summary.result);
  }
}
