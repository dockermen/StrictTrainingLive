using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace StrictTraining.Editor
{
    /// <summary>
    /// Menu: StrictTraining > Build Scene
    /// Creates Assets/Scenes/Main.unity with environment + bootstrap,
    /// matching the reference live-stream layout, and registers it
    /// in Build Settings.
    /// </summary>
    public static class SceneBuilder
    {
        [MenuItem("StrictTraining/Build Scene")]
        public static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            EnvironmentBuilder.Build();

            var bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.backgroundColor = new Color(0.45f, 0.74f, 0.92f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(5.4f, 4.6f, 10.5f);
            camGo.transform.LookAt(new Vector3(-0.4f, 0.9f, -7f));

            Directory.CreateDirectory("Assets/Scenes");
            const string path = "Assets/Scenes/Main.unity";
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(path, true)
            };
            Debug.Log("[StrictTraining] Scene built: " + path + " — press Play.");
        }
    }
}
