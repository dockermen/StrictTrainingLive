using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Builds the school sports-field environment matching the reference
    /// stream: red running track with white lane lines, green grass,
    /// autumn trees, beige school building with sign, lamp posts.
    /// Called at runtime by GameBootstrap (empty scene still plays) and
    /// from the editor menu to bake it into the scene.
    /// </summary>
    public static class EnvironmentBuilder
    {
        static Material Mat(Color c, float smoothness = 0.25f)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(sh) { color = c };
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale,
            Color color, string tag = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (!string.IsNullOrEmpty(tag)) go.tag = tag;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = Mat(color);
            Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public static GameObject Build()
        {
            var existing = GameObject.Find("Environment");
            if (existing != null) return existing;

            var root = new GameObject("Environment");

            // Grass
            Box(root.transform, "Grass", new Vector3(0f, -0.06f, -14f),
                new Vector3(46f, 0.1f, 64f), new Color(0.35f, 0.66f, 0.31f));

            // Red track (characters run toward camera, queue recedes -Z)
            Box(root.transform, "Track", new Vector3(0f, 0f, -14f),
                new Vector3(9.6f, 0.08f, 64f), new Color(0.66f, 0.28f, 0.22f));
            // Lane lines
            for (int i = 0; i <= 5; i++)
            {
                float x = (i - 2.5f) * 1.55f;
                Box(root.transform, "LaneLine", new Vector3(x, 0.05f, -14f),
                    new Vector3(0.07f, 0.02f, 64f), new Color(0.96f, 0.96f, 0.94f));
            }
            // Moving cross dashes for speed sensation
            var dashes = new GameObject("TrackDashes");
            dashes.transform.SetParent(root.transform, false);
            dashes.AddComponent<TrackScroller>();
            for (int i = 0; i < 16; i++)
                Box(dashes.transform, "Dash", new Vector3(0f, 0.055f, 6f - i * 3.2f),
                    new Vector3(9.4f, 0.015f, 0.09f), new Color(1f, 1f, 1f, 0.55f));

            // School building (right background, like reference)
            var bld = new GameObject("SchoolBuilding");
            bld.transform.SetParent(root.transform, false);
            bld.transform.position = new Vector3(13f, 0f, -34f);
            bld.transform.rotation = Quaternion.Euler(0f, -14f, 0f);
            Box(bld.transform, "MainBlock", new Vector3(0f, 3.4f, 0f),
                new Vector3(17f, 6.8f, 5f), new Color(0.91f, 0.84f, 0.72f));
            Box(bld.transform, "Roof", new Vector3(0f, 7.0f, 0f),
                new Vector3(17.6f, 0.5f, 5.6f), new Color(0.72f, 0.55f, 0.40f));
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 7; c++)
                    Box(bld.transform, "Window",
                        new Vector3(-6.6f + c * 2.2f, 1.8f + r * 1.9f, 2.55f),
                        new Vector3(1.3f, 1.1f, 0.08f), new Color(0.30f, 0.42f, 0.52f));
            Box(bld.transform, "SignBoard", new Vector3(0f, 0.9f, 2.7f),
                new Vector3(5.4f, 1.0f, 0.15f), new Color(0.20f, 0.32f, 0.26f));
            var sign = new GameObject("SignText");
            sign.transform.SetParent(bld.transform, false);
            sign.transform.localPosition = new Vector3(0f, 0.9f, 2.85f);
            var stm = sign.AddComponent<TextMesh>();
            stm.text = "向阳运动场";
            stm.fontSize = 64;
            stm.characterSize = 0.11f;
            stm.anchor = TextAnchor.MiddleCenter;
            stm.color = Color.white;

            // Autumn trees both sides
            var crownColors = new[]
            {
                new Color(0.85f, 0.44f, 0.20f), new Color(0.79f, 0.31f, 0.18f),
                new Color(0.88f, 0.60f, 0.21f), new Color(0.45f, 0.62f, 0.30f)
            };
            var rng = new System.Random(42);
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 11; i++)
                {
                    float x = side * (7.2f + (float)rng.NextDouble() * 3.2f);
                    float z = 4f - i * 4.4f - (float)rng.NextDouble() * 1.6f;
                    float s = 0.85f + (float)rng.NextDouble() * 0.55f;
                    var tree = new GameObject("Tree");
                    tree.transform.SetParent(root.transform, false);
                    tree.transform.position = new Vector3(x, 0f, z);
                    var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.name = "Trunk";
                    trunk.transform.SetParent(tree.transform, false);
                    trunk.transform.localPosition = new Vector3(0f, 1.1f * s, 0f);
                    trunk.transform.localScale = new Vector3(0.28f, 1.1f * s, 0.28f);
                    trunk.GetComponent<Renderer>().material =
                        Mat(new Color(0.42f, 0.27f, 0.19f));
                    Object.Destroy(trunk.GetComponent<Collider>());
                    for (int k = 0; k < 3; k++)
                    {
                        var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        crown.name = "Crown";
                        crown.tag = "TreeCrown";
                        crown.transform.SetParent(tree.transform, false);
                        crown.transform.localPosition = new Vector3(
                            (k - 1) * 0.75f * s, (2.6f + (k == 1 ? 0.55f : 0f)) * s, 0f);
                        crown.transform.localScale = Vector3.one * (k == 1 ? 2.5f : 1.9f) * s;
                        crown.GetComponent<Renderer>().material =
                            Mat(crownColors[(i + k) % crownColors.Length], 0.1f);
                        Object.Destroy(crown.GetComponent<Collider>());
                    }
                }

            // Lamp posts
            for (int i = 0; i < 4; i++)
                foreach (float sx in new[] { -5.6f, 5.6f })
                {
                    var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    pole.name = "LampPost";
                    pole.transform.SetParent(root.transform, false);
                    pole.transform.position = new Vector3(sx, 2.1f, 2f - i * 11f);
                    pole.transform.localScale = new Vector3(0.09f, 2.1f, 0.09f);
                    pole.GetComponent<Renderer>().material = Mat(new Color(0.16f, 0.17f, 0.19f));
                    Object.Destroy(pole.GetComponent<Collider>());
                    var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bulb.name = "LampBulb";
                    bulb.transform.SetParent(root.transform, false);
                    bulb.transform.position = new Vector3(sx, 4.35f, 2f - i * 11f);
                    bulb.transform.localScale = Vector3.one * 0.34f;
                    bulb.GetComponent<Renderer>().material =
                        Mat(new Color(1f, 0.95f, 0.80f), 0.8f);
                    Object.Destroy(bulb.GetComponent<Collider>());
                }

            // Directional light with soft shadows
            if (Object.FindObjectOfType<Light>() == null)
            {
                var lightGo = new GameObject("Sun");
                lightGo.transform.SetParent(root.transform, false);
                lightGo.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.25f;
                light.color = new Color(1f, 0.96f, 0.88f);
                light.shadows = LightShadows.Soft;
            }
            RenderSettings.ambientLight = new Color(0.62f, 0.68f, 0.74f);
            return root;
        }
    }

    /// <summary>Scrolls track cross-dashes toward camera for run speed feel.</summary>
    public class TrackScroller : MonoBehaviour
    {
        void Update()
        {
            float speed = GameManager.Instance != null
                ? GameManager.Instance.SpeedMultiplier : 1f;
            foreach (Transform dash in transform)
            {
                dash.position += Vector3.forward * (3.4f * speed * Time.deltaTime);
                if (dash.position.z > 8f)
                    dash.position += Vector3.back * 51.2f;
            }
        }
    }
}
