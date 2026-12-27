using System.IO;
using UnityEditor;
using UnityEngine;

namespace StrictTraining.Editor
{
    /// <summary>CI entry point: game-ci unity-builder buildMethod.</summary>
    public static class CiBuild
    {
        public static void BuildWindows()
        {
            SceneBuilder.BuildScene();
            Directory.CreateDirectory("build/StandaloneWindows64");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = "build/StandaloneWindows64/StrictTrainingLive.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            Debug.Log("[StrictTraining] Build result: " + report.summary.result +
                      " errors=" + report.summary.totalErrors);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }
    }
}
