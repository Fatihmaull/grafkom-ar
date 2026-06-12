using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace EcoWaste.Editor
{
  public static class CommandLineBuild
  {
    [MenuItem("EcoWaste/Build/Android APK")]
    public static void BuildAndroidMenu()
    {
      BuildAndroid();
    }

    public static void BuildAndroid()
    {
      BuildMainARScene.BuildScene();
      var scenes = EditorBuildSettings.scenes;
      var scenePaths = new string[scenes.Length];
      for (var i = 0; i < scenes.Length; i++)
        scenePaths[i] = scenes[i].path;

      var output = "Builds/Android/EcoWasteAR.apk";
      Directory.CreateDirectory(Path.GetDirectoryName(output)!);

      var options = new BuildPlayerOptions
      {
        scenes = scenePaths,
        locationPathName = output,
        target = BuildTarget.Android,
        options = BuildOptions.None
      };

      var report = BuildPipeline.BuildPlayer(options);
      if (report.summary.result != BuildResult.Succeeded)
        throw new System.Exception($"Android build failed: {report.summary.result}");
    }
  }
}
