using System.Collections.Generic;
using UnityEngine;

namespace StrictTraining
{
    /// <summary>Comment 666: cream eggs rain onto the track and bounce.</summary>
    public class EggDropper : MonoBehaviour
    {
        public static EggDropper Instance { get; private set; }

        class Egg { public Transform T; public Vector3 V; public int Bounces; }
        readonly List<Egg> eggs = new List<Egg>();

        void Awake() => Instance = this;

        public void Drop(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = "MilkEgg";
                Destroy(go.GetComponent<Collider>());
                float r = Random.Range(0.34f, 0.55f);
                go.transform.localScale = new Vector3(r, r * 1.2f, r);
                go.transform.position = new Vector3(
                    Random.Range(-3.4f, 3.4f), Random.Range(7f, 11f), Random.Range(-4f, 3f));
                var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                go.GetComponent<Renderer>().material = new Material(sh)
                {
                    color = new Color(0.95f, 0.89f, 0.68f)
                };
                eggs.Add(new Egg
                {
                    T = go.transform,
                    V = new Vector3(Random.Range(-0.5f, 0.5f), 0f, 0f)
                });
            }
        }

        void Update()
        {
            for (int i = eggs.Count - 1; i >= 0; i--)
            {
                var e = eggs[i];
                e.V += Vector3.down * 9.8f * Time.deltaTime;
                e.T.position += e.V * Time.deltaTime;
                e.T.Rotate(0f, 40f * Time.deltaTime, 0f);
                float floor = e.T.localScale.y * 0.5f;
                if (e.T.position.y < floor)
                {
                    var p = e.T.position; p.y = floor; e.T.position = p;
                    e.V = new Vector3(e.V.x * 0.7f, -e.V.y * 0.42f, e.V.z);
                    e.Bounces++;
                    if (e.Bounces > 6 || Mathf.Abs(e.V.y) < 0.4f)
                    {
                        Destroy(e.T.gameObject);
                        eggs.RemoveAt(i);
                    }
                }
            }
        }
    }
}
