using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace StrictTraining.Editor
{
    /// <summary>CI entry point: game-ci unity-builder buildMethod.</summary>
    public static class CiBuild
    {
        public static void BuildWindows()
        {
            EnsureGltfShaders();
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

        // glTFast creates materials at runtime; its shaders must not be
        // stripped from the player build.
        static void EnsureGltfShaders()
        {
            string[] names =
            {
                "glTFast/PbrMetallicRoughness",
                "glTFast/PbrSpecularGlossiness",
                "glTFast/Unlit",
            };
            var settings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>(
                "ProjectSettings/GraphicsSettings.asset");
            if (settings == null)
            {
                Debug.LogWarning("[StrictTraining] GraphicsSettings not found");
                return;
            }
            var so = new SerializedObject(settings);
            var list = so.FindProperty("m_AlwaysIncludedShaders");
            foreach (string name in names)
            {
                var shader = Shader.Find(name);
                if (shader == null)
                {
                    Debug.LogWarning("[StrictTraining] shader not found: " + name);
                    continue;
                }
                bool exists = false;
                for (int i = 0; i < list.arraySize; i++)
                    if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                        exists = true;
                if (exists) continue;
                list.InsertArrayElementAtIndex(list.arraySize);
                list.GetArrayElementAtIndex(list.arraySize - 1)
                    .objectReferenceValue = shader;
                Debug.Log("[StrictTraining] always-include shader: " + name);
            }
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }
    }
}
