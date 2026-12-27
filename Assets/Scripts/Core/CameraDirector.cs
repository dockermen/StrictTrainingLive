using UnityEngine;

namespace StrictTraining
{
    public enum CamMode { Auto, Wide, Side, Close }

    /// <summary>
    /// Automatic director matching the reference stream framing (vertical):
    /// long-queue wide shot, side tracking, featured close-up.
    /// Cuts every 5-8s in Auto; gift spotlight forces Close.
    /// </summary>
    public class CameraDirector : MonoBehaviour
    {
        public static CameraDirector Instance { get; private set; }
        public CamMode Mode = CamMode.Auto;

        CamMode current = CamMode.Wide;
        float nextCut, focusUntil;
        Vector3 pos, look;

        void Awake()
        {
            Instance = this;
            pos = transform.position;
            look = new Vector3(0f, 1.2f, -4f);
        }

        public void SetMode(CamMode mode)
        {
            Mode = mode;
            if (mode != CamMode.Auto) current = mode;
        }

        public void FocusFeatured(float seconds)
        {
            focusUntil = Time.time + seconds;
            current = CamMode.Close;
        }

        void Update()
        {
            if (Mode == CamMode.Auto && Time.time >= focusUntil && Time.time >= nextCut)
            {
                var opts = new[] { CamMode.Wide, CamMode.Wide, CamMode.Side, CamMode.Close };
                current = opts[Random.Range(0, opts.Length)];
                nextCut = Time.time + Random.Range(5f, 8f);
            }

            Vector3 targetPos, targetLook;
            float t = Time.time;
            switch (current)
            {
                case CamMode.Side:   // side tracking along the queue
                    targetPos = new Vector3(6.8f, 1.7f, -1f + Mathf.Sin(t * 0.11f) * 3f);
                    targetLook = new Vector3(0f, 1.1f, -3.5f);
                    break;
                case CamMode.Close:  // featured character fills lower frame
                    targetPos = new Vector3(0.6f, 1.55f, 6.6f);
                    targetLook = new Vector3(0f, 1.25f, 2.2f);
                    break;
                default:             // Wide: diagonal long queue receding
                    targetPos = new Vector3(2.9f, 1.75f, 7.6f);
                    targetLook = new Vector3(-0.4f, 1.15f, -6f);
                    break;
            }

            pos = Vector3.Lerp(pos, targetPos, Time.deltaTime * 1.6f);
            look = Vector3.Lerp(look, targetLook, Time.deltaTime * 1.6f);
            transform.position = pos;
            transform.LookAt(look);
        }
    }
}
