using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Entry point. Put this on one empty GameObject in the scene
    /// (or use menu StrictTraining > Build Scene) and press Play.
    /// Creates environment, managers, camera, HUD and simulated panel.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.SetResolution(540, 960, false); // vertical live framing

            EnvironmentBuilder.Build();

            Ensure<GameManager>("GameManager");
            Ensure<EventRouter>("EventRouter");
            Ensure<FormationManager>("Formation");
            Ensure<EggDropper>("EggDropper");
            Ensure<SeasonController>("Season");
            Ensure<LiveOpenSdkAdapter>("LiveOpenSdkAdapter");
            Ensure<HudController>("HUD");
            Ensure<SimulatedEventPanel>("SimulatedPanel");
            Ensure<RuntimeCapture>("RuntimeCapture");
            Ensure<BarrageClient>("BarrageClient");

            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 120f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.63f, 0.76f, 0.87f);
            cam.transform.position = new Vector3(5.4f, 4.6f, 10.5f);
            if (cam.GetComponent<CameraDirector>() == null)
                cam.gameObject.AddComponent<CameraDirector>();

            SeasonController.Instance.SetSnow(false);
        }

        static T Ensure<T>(string name) where T : Component
        {
            var existing = FindObjectOfType<T>();
            if (existing != null) return existing;
            var go = new GameObject(name);
            return go.AddComponent<T>();
        }
    }
}
