using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// CI / server capture: launch player with
    ///   StrictTrainingLive.exe -capture -capturePath screenshot.png -captureDelay 4
    /// Waits, saves a screenshot next to the exe (or given path), then quits.
    /// Also fires a demo gift so the screenshot shows the spotlight dance.
    /// </summary>
    public class RuntimeCapture : MonoBehaviour
    {
        void Start()
        {
            var args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, "-capture") < 0) return;
            string path = "screenshot.png";
            float delay = 4f;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-capturePath") path = args[i + 1];
                if (args[i] == "-captureDelay") float.TryParse(args[i + 1], out delay);
            }
            StartCoroutine(Capture(path, delay));
        }

        IEnumerator Capture(string path, float delay)
        {
            var simCanvas = GameObject.Find("SimCanvas");
            if (simCanvas != null) simCanvas.SetActive(false);
            if (CameraDirector.Instance != null)
                CameraDirector.Instance.SetMode(CamMode.Wide);
            yield return new WaitForSeconds(Mathf.Max(1f, delay - 2f));
            // Simulated danmaku sequence for the capture.
            var router = EventRouter.Instance;
            router?.Dispatch(LiveEvent.Join("小满"));
            router?.Dispatch(LiveEvent.Join("阿橘"));
            router?.Dispatch(LiveEvent.Join("北辰"));
            router?.Dispatch(LiveEvent.Like(1860));
            router?.Dispatch(LiveEvent.Comment("小满", "666"));
            yield return new WaitForSeconds(0.8f);
            router?.Dispatch(LiveEvent.GiftOf("阿橘", GiftKind.Beer));
            yield return new WaitForSeconds(1.4f);
            yield return new WaitForEndOfFrame();
            string full = Path.IsPathRooted(path)
                ? path
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            ScreenCapture.CaptureScreenshot(full);
            Debug.Log("[StrictTraining] Screenshot saved: " + full);
            yield return new WaitForSeconds(1f);
            Application.Quit();
        }
    }
}
