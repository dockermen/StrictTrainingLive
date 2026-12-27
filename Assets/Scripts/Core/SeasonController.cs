using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Autumn (recruit) <-> snow (strict training), like the reference:
    /// sky/fog tint, tree crowns turn white, snow particles, white grass.
    /// </summary>
    public class SeasonController : MonoBehaviour
    {
        public static SeasonController Instance { get; private set; }
        ParticleSystem snow;
        bool snowing = true; // force first SetSnow(false) to apply autumn settings

        void Awake()
        {
            Instance = this;
            var go = new GameObject("Snow");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 12f, -4f);
            snow = go.AddComponent<ParticleSystem>();
            var main = snow.main;
            main.loop = true;
            main.startLifetime = 4.5f;
            main.startSpeed = 2.2f;
            main.startSize = 0.09f;
            main.maxParticles = 900;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = snow.emission;
            emission.rateOverTime = 160f;
            var shape = snow.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(16f, 0.5f, 22f);
            var vel = snow.velocityOverLifetime;
            vel.enabled = true;
            vel.y = new ParticleSystem.MinMaxCurve(-2.4f);
            vel.x = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
            var renderer = snow.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"))
            {
                color = new Color(1f, 1f, 1f, 0.9f)
            };
            snow.Stop();
        }

        public void SetSnow(bool on)
        {
            if (snowing == on) return;
            snowing = on;
            if (on) snow.Play(); else snow.Stop();

            RenderSettings.fog = true;
            RenderSettings.fogColor = on
                ? new Color(0.82f, 0.89f, 0.93f)
                : new Color(0.78f, 0.90f, 0.97f);
            RenderSettings.fogDensity = on ? 0.016f : 0.008f;
            if (Camera.main != null)
                Camera.main.backgroundColor = on
                    ? new Color(0.62f, 0.76f, 0.86f)
                    : new Color(0.63f, 0.76f, 0.87f);

            foreach (var crown in GameObject.FindGameObjectsWithTag("TreeCrown"))
            {
                var r = crown.GetComponent<Renderer>();
                if (r == null) continue;
                if (!crown.TryGetComponent<OriginalColor>(out var oc))
                {
                    oc = crown.AddComponent<OriginalColor>();
                    oc.Value = r.material.color;
                }
                r.material.color = on ? new Color(0.90f, 0.95f, 0.97f) : oc.Value;
            }
            var grass = GameObject.Find("Grass");
            if (grass != null)
                grass.GetComponent<Renderer>().material.color = on
                    ? new Color(0.93f, 0.96f, 0.97f)
                    : new Color(0.20f, 0.58f, 0.24f);
        }
    }

    public class OriginalColor : MonoBehaviour { public Color Value; }
}
