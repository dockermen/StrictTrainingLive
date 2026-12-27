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
            var sh = Shader.Find("Standard");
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
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = Mat(color);
            Object.Destroy(go.GetComponent<Collider>());
            return go;
        }


        static GameObject Cone(Transform parent, string name, Vector3 pos,
            float radius, float height, Color color, string tag = null)
        {
            var go = new GameObject(name);
            if (!string.IsNullOrEmpty(tag)) go.tag = tag;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            const int seg = 10;
            var verts = new Vector3[seg + 2];
            var tris = new int[seg * 6];
            verts[0] = new Vector3(0f, height * 0.5f, 0f);
            verts[1] = new Vector3(0f, -height * 0.5f, 0f);
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                verts[i + 2] = new Vector3(Mathf.Cos(a) * radius, -height * 0.5f, Mathf.Sin(a) * radius);
            }
            for (int i = 0; i < seg; i++)
            {
                int cur = i + 2, nxt = (i + 1) % seg + 2;
                tris[i * 6] = 0; tris[i * 6 + 1] = nxt; tris[i * 6 + 2] = cur;
                tris[i * 6 + 3] = 1; tris[i * 6 + 4] = cur; tris[i * 6 + 5] = nxt;
            }
            var mesh = new Mesh { vertices = verts, triangles = tris };
            mesh.RecalculateNormals();
            go.AddComponent<MeshFilter>().mesh = mesh;
            go.AddComponent<MeshRenderer>().material = Mat(color, 0.05f);
            return go;
        }

        public static GameObject Build()
        {
            var existing = GameObject.Find("Environment");
            if (existing != null) return existing;

            var root = new GameObject("Environment");

            // Grass
            Box(root.transform, "Grass", new Vector3(0f, -0.06f, -14f),
                new Vector3(70f, 0.1f, 80f), new Color(0.20f, 0.58f, 0.24f));

            // Red track (characters run toward camera, queue recedes -Z)
            Box(root.transform, "Track", new Vector3(0f, 0f, -14f),
                new Vector3(9.6f, 0.08f, 80f), new Color(0.23f, 0.085f, 0.075f));
            // Lane lines
            for (int i = 0; i <= 5; i++)
            {
                float x = (i - 2.5f) * 1.55f;
                Box(root.transform, "LaneLine", new Vector3(x, 0.05f, -14f),
                    new Vector3(0.05f, 0.02f, 80f), new Color(0.96f, 0.96f, 0.94f));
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
            bld.transform.position = new Vector3(15f, 0f, -42f);
            bld.transform.rotation = Quaternion.Euler(0f, -14f, 0f);
            Box(bld.transform, "MainBlock", new Vector3(0f, 3.4f, 0f),
                new Vector3(19f, 7.6f, 5f), new Color(0.93f, 0.85f, 0.71f));
            Box(bld.transform, "Roof", new Vector3(0f, 7.9f, 0f),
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
            stm.characterSize = 0.02f;
            stm.anchor = TextAnchor.MiddleCenter;
            stm.color = Color.white;

            // Red pillars on the facade, like the reference school
            for (int c = 0; c < 6; c++)
                Box(bld.transform, "Pillar", new Vector3(-7.5f + c * 3f, 3.8f, 2.56f),
                    new Vector3(0.55f, 7.6f, 0.12f), new Color(0.72f, 0.38f, 0.30f));
            // Grandstand canopy in front of the building with the sign
            var stand = new GameObject("Grandstand");
            stand.transform.SetParent(root.transform, false);
            stand.transform.position = new Vector3(-16f, 0f, -38f);
            stand.transform.rotation = Quaternion.Euler(0f, -10f, 0f);
            Box(stand.transform, "StandBase", new Vector3(0f, 1.1f, 0f),
                new Vector3(15f, 2.2f, 3.4f), new Color(0.55f, 0.60f, 0.58f));
            for (int r = 0; r < 3; r++)
                Box(stand.transform, "SeatRow", new Vector3(0f, 1.5f + r * 0.55f, 1.2f - r * 0.7f),
                    new Vector3(14.4f, 0.4f, 0.8f), new Color(0.35f, 0.48f, 0.44f));
            Box(stand.transform, "Canopy", new Vector3(0f, 3.6f, 0.4f),
                new Vector3(15.6f, 0.28f, 4.6f), new Color(0.42f, 0.46f, 0.44f));
            Box(stand.transform, "CanopySign", new Vector3(3.5f, 3.15f, 2.55f),
                new Vector3(4.6f, 0.75f, 0.14f), new Color(0.16f, 0.30f, 0.24f));
            var sign2 = new GameObject("CanopySignText");
            sign2.transform.SetParent(stand.transform, false);
            sign2.transform.localPosition = new Vector3(3.5f, 3.15f, 2.68f);
            var stm2 = sign2.AddComponent<TextMesh>();
            stm2.text = "向阳运动场";
            stm2.fontSize = 64;
            stm2.characterSize = 0.022f;
            stm2.anchor = TextAnchor.MiddleCenter;
            stm2.color = Color.white;

            // Floodlight tower behind the stand
            var tower = new GameObject("Floodlight");
            tower.transform.SetParent(root.transform, false);
            tower.transform.position = new Vector3(11f, 0f, -36f);
            Box(tower.transform, "Pole", new Vector3(0f, 5.5f, 0f),
                new Vector3(0.35f, 11f, 0.35f), new Color(0.45f, 0.47f, 0.50f));
            Box(tower.transform, "HeadFrame", new Vector3(0f, 11.4f, 0f),
                new Vector3(3.2f, 1.7f, 0.3f), new Color(0.30f, 0.32f, 0.35f));
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 4; c++)
                    Box(tower.transform, "LampCell",
                        new Vector3(-1.15f + c * 0.77f, 11.0f + r * 0.8f, 0.2f),
                        new Vector3(0.55f, 0.55f, 0.1f), new Color(0.92f, 0.94f, 0.90f));

            // Low fence along both sides of the track
            foreach (float fx in new[] { -5.4f, 5.4f })
            {
                Box(root.transform, "FenceRail", new Vector3(fx, 0.85f, -14f),
                    new Vector3(0.06f, 0.06f, 56f), new Color(0.75f, 0.78f, 0.80f));
                for (int i = 0; i < 15; i++)
                    Box(root.transform, "FencePost", new Vector3(fx, 0.45f, 6f - i * 3.8f),
                        new Vector3(0.07f, 0.9f, 0.07f), new Color(0.65f, 0.68f, 0.70f));
            }


            // Dense autumn forest backdrop + pines + mountains (reference)
            var forestRng = new System.Random(99);
            var autumn = new[]
            {
                new Color(0.72f, 0.28f, 0.12f), new Color(0.78f, 0.42f, 0.14f),
                new Color(0.66f, 0.24f, 0.18f), new Color(0.80f, 0.54f, 0.22f),
                new Color(0.70f, 0.42f, 0.30f)
            };
            for (int i = 0; i < 46; i++)
            {
                float x = -34f + i * 1.55f + (float)forestRng.NextDouble() * 1.2f;
                float z = -20f - (float)forestRng.NextDouble() * 12f;
                float h = 6f + (float)forestRng.NextDouble() * 5f;
                bool pine = forestRng.NextDouble() < 0.55;
                var trunk2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk2.name = "ForestTrunk";
                trunk2.transform.SetParent(root.transform, false);
                trunk2.transform.position = new Vector3(x, h * 0.22f, z);
                trunk2.transform.localScale = new Vector3(0.22f, h * 0.22f, 0.22f);
                trunk2.GetComponent<Renderer>().material = Mat(new Color(0.36f, 0.24f, 0.17f));
                Object.Destroy(trunk2.GetComponent<Collider>());
                if (pine)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float w = (1.5f - k * 0.38f);
                        Cone(root.transform, "Pine",
                            new Vector3(x, h * (0.45f + k * 0.22f), z),
                            w, h * 0.42f, new Color(0.13f, 0.32f, 0.20f), "TreeCrown");
                    }
                }
                else
                {
                    for (int k = 0; k < 3; k++)
                    {
                        var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        crown.name = "ForestCrown";
                        crown.tag = "TreeCrown";
                        crown.transform.SetParent(root.transform, false);
                        crown.transform.position = new Vector3(
                            x + (k - 1) * 1.1f, h * (0.72f + (k == 1 ? 0.16f : 0f)), z);
                        crown.transform.localScale = Vector3.one * (k == 1 ? 2.7f : 2.1f);
                        crown.GetComponent<Renderer>().material =
                            Mat(autumn[forestRng.Next(autumn.Length)], 0.05f);
                        Object.Destroy(crown.GetComponent<Collider>());
                    }
                }
            }
            // Bushes along the field edge
            for (int i = 0; i < 22; i++)
            {
                float x = -26f + i * 2.5f + (float)forestRng.NextDouble();
                var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bush.name = "Bush";
                bush.tag = "TreeCrown";
                bush.transform.SetParent(root.transform, false);
                bush.transform.position = new Vector3(x, 0.55f, -18.5f - (float)forestRng.NextDouble() * 2f);
                bush.transform.localScale = new Vector3(2.2f, 1.1f, 1.4f);
                bush.GetComponent<Renderer>().material =
                    Mat(autumn[forestRng.Next(autumn.Length)], 0.05f);
                Object.Destroy(bush.GetComponent<Collider>());
            }
            // Soccer goal on the field (reference right background)
            var goal = new GameObject("SoccerGoal");
            goal.transform.SetParent(root.transform, false);
            goal.transform.position = new Vector3(7.5f, 0f, -19f);
            Box(goal.transform, "PostL", new Vector3(-1.8f, 1.1f, 0f),
                new Vector3(0.09f, 2.2f, 0.09f), Color.white);
            Box(goal.transform, "PostR", new Vector3(1.8f, 1.1f, 0f),
                new Vector3(0.09f, 2.2f, 0.09f), Color.white);
            Box(goal.transform, "Crossbar", new Vector3(0f, 2.2f, 0f),
                new Vector3(3.7f, 0.09f, 0.09f), Color.white);
            // Distant hazy mountains
            foreach (float mx in new[] { -26f, -8f, 14f, 30f })
            {
                var mtn = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                mtn.name = "Mountain";
                mtn.transform.SetParent(root.transform, false);
                mtn.transform.position = new Vector3(mx, 5f, -62f);
                mtn.transform.localScale = new Vector3(26f, 5f, 10f);
                mtn.GetComponent<Renderer>().material =
                    Mat(new Color(0.55f, 0.65f, 0.72f), 0f);
                mtn.GetComponent<Renderer>().shadowCastingMode =
                    UnityEngine.Rendering.ShadowCastingMode.Off;
                Object.Destroy(mtn.GetComponent<Collider>());
            }
            // Tall dark lamp pole near track (reference center pole)
            var pole2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole2.name = "TallPole";
            pole2.transform.SetParent(root.transform, false);
            pole2.transform.position = new Vector3(-6.2f, 4.5f, -13f);
            pole2.transform.localScale = new Vector3(0.16f, 4.5f, 0.16f);
            pole2.GetComponent<Renderer>().material = Mat(new Color(0.18f, 0.19f, 0.21f));
            Object.Destroy(pole2.GetComponent<Collider>());
            Box(root.transform, "PoleBase", new Vector3(-6.2f, 0.25f, -13f),
                new Vector3(1.1f, 0.5f, 1.1f), new Color(0.62f, 0.60f, 0.55f));

            // Soft clouds
            var cloudRng = new System.Random(7);
            for (int i = 0; i < 6; i++)
            {
                var cloud = new GameObject("Cloud");
                cloud.transform.SetParent(root.transform, false);
                cloud.transform.position = new Vector3(
                    -24f + (float)cloudRng.NextDouble() * 48f,
                    21f + (float)cloudRng.NextDouble() * 7f,
                    -44f - (float)cloudRng.NextDouble() * 14f);
                for (int k = 0; k < 3; k++)
                {
                    var puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    puff.name = "Puff";
                    puff.transform.SetParent(cloud.transform, false);
                    puff.transform.localPosition = new Vector3((k - 1) * 2.2f, k == 1 ? 0.5f : 0f, 0f);
                    puff.transform.localScale = new Vector3(6.5f, 0.8f, 2.2f);
                    var cloudMat = Mat(Color.white, 0f);
                    cloudMat.EnableKeyword("_EMISSION");
                    cloudMat.SetColor("_EmissionColor", new Color(0.85f, 0.88f, 0.92f));
                    puff.GetComponent<Renderer>().material = cloudMat;
                    puff.GetComponent<Renderer>().receiveShadows = false;
                    Object.Destroy(puff.GetComponent<Collider>());
                    puff.GetComponent<Renderer>().shadowCastingMode =
                        UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }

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
                light.intensity = 1.02f;
                light.color = new Color(1f, 0.96f, 0.88f);
                light.shadows = LightShadows.Soft;
            }
            RenderSettings.ambientLight = new Color(0.52f, 0.58f, 0.64f);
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
