using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Builds the five character types from primitives, matching the
    /// reference stream silhouettes: fat yellow dragon, black-vest coach,
    /// small girl, yellow mouse, cream egg — all wearing Santa hats.
    /// Replace with real FBX models later; keep part names Body/ArmL/ArmR/
    /// LegL/LegR/Tail so RunnerController animation keeps working.
    /// </summary>
    public static class PlaceholderFactory
    {
        static Material Mat(Color c)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(sh);
            m.color = c;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.45f);
            return m;
        }

        static GameObject Part(Transform parent, string name, PrimitiveType type,
            Vector3 pos, Vector3 scale, Color color, Vector3 euler = default)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.GetComponent<Renderer>().material = Mat(color);
            Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        static Transform Pivot(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            return go.transform;
        }

        static readonly Color Yellow = new Color(0.96f, 0.77f, 0.33f);
        static readonly Color Cream = new Color(1f, 0.95f, 0.81f);
        static readonly Color Pink = new Color(1f, 0.62f, 0.62f);
        static readonly Color Black = new Color(0.10f, 0.10f, 0.12f);
        static readonly Color Red = new Color(0.89f, 0.24f, 0.31f);

        static void SantaHat(Transform head, float y, float s = 1f)
        {
            Part(head, "HatBrim", PrimitiveType.Cylinder,
                new Vector3(0.03f, y, 0f), new Vector3(0.62f * s, 0.07f, 0.62f * s), Color.white,
                new Vector3(0f, 0f, -10f));
            Part(head, "HatTop", PrimitiveType.Sphere,
                new Vector3(0.14f, y + 0.20f * s, 0f), new Vector3(0.52f * s, 0.55f * s, 0.52f * s), Red,
                new Vector3(0f, 0f, -28f));
            Part(head, "HatPom", PrimitiveType.Sphere,
                new Vector3(0.38f, y + 0.10f * s, 0f), Vector3.one * 0.20f * s, Color.white);
        }

        static void Face(Transform head, float y, float z, float eyeGap = 0.15f, bool lashes = false)
        {
            foreach (float sx in new[] { -1f, 1f })
            {
                Part(head, "Eye", PrimitiveType.Sphere,
                    new Vector3(sx * eyeGap, y, z), new Vector3(0.11f, 0.14f, 0.06f), Black);
                Part(head, "EyeLight", PrimitiveType.Sphere,
                    new Vector3(sx * eyeGap + 0.03f, y + 0.04f, z + 0.045f),
                    Vector3.one * 0.035f, Color.white);
                Part(head, "Cheek", PrimitiveType.Sphere,
                    new Vector3(sx * (eyeGap + 0.15f), y - 0.13f, z - 0.02f),
                    new Vector3(0.13f, 0.09f, 0.04f), Pink);
                if (lashes)
                    Part(head, "Lash", PrimitiveType.Capsule,
                        new Vector3(sx * (eyeGap + 0.07f), y + 0.08f, z),
                        new Vector3(0.03f, 0.07f, 0.03f), Black, new Vector3(0f, 0f, sx * 50f));
            }
            // small smile
            Part(head, "Mouth", PrimitiveType.Sphere,
                new Vector3(0f, y - 0.14f, z + 0.01f), new Vector3(0.13f, 0.07f, 0.04f),
                new Color(0.48f, 0.20f, 0.14f));
        }

        static void Limbs(Transform body, Color armColor, Color legColor, float armX, float legX)
        {
            foreach (var (name, sx) in new[] { ("ArmL", -1f), ("ArmR", 1f) })
            {
                var p = Pivot(body, name, new Vector3(sx * armX, 0.18f, 0f));
                Part(p, "ArmMesh", PrimitiveType.Capsule,
                    new Vector3(sx * 0.06f, -0.26f, 0f), new Vector3(0.20f, 0.30f, 0.20f), armColor,
                    new Vector3(0f, 0f, sx * 18f));
            }
            foreach (var (name, sx) in new[] { ("LegL", -1f), ("LegR", 1f) })
            {
                var p = Pivot(body, name, new Vector3(sx * legX, -0.52f, 0f));
                Part(p, "LegMesh", PrimitiveType.Capsule,
                    new Vector3(0f, -0.24f, 0f), new Vector3(0.24f, 0.28f, 0.24f), legColor);
                Part(p, "Foot", PrimitiveType.Sphere,
                    new Vector3(0f, -0.50f, 0.10f), new Vector3(0.26f, 0.13f, 0.36f), legColor);
            }
        }

        public static GameObject Build(int type)
        {
            var root = new GameObject("Visual");
            var body = Pivot(root.transform, "Body", new Vector3(0f, 0.95f, 0f));

            switch (type)
            {
                case 1: // Coach: yellow head, black vest, black pants, muscular arms
                    Part(body, "Torso", PrimitiveType.Capsule, new Vector3(0f, -0.05f, 0f),
                        new Vector3(0.78f, 0.62f, 0.58f), Black);
                    Part(body, "Chest", PrimitiveType.Sphere, new Vector3(0f, 0.22f, 0.16f),
                        new Vector3(0.55f, 0.42f, 0.40f), Yellow);
                    var head1 = Pivot(body, "Head", new Vector3(0f, 0.72f, 0f));
                    Part(head1, "HeadMesh", PrimitiveType.Sphere, Vector3.zero,
                        new Vector3(0.62f, 0.66f, 0.58f), Yellow);
                    Part(head1, "Muzzle", PrimitiveType.Sphere, new Vector3(0f, -0.14f, 0.26f),
                        new Vector3(0.34f, 0.26f, 0.26f), Cream);
                    Face(head1, 0.08f, 0.27f, 0.14f);
                    SantaHat(head1, 0.34f);
                    Limbs(body, Yellow, Black, 0.48f, 0.22f);
                    break;

                case 2: // Girl: small body, black bob hair, lashes
                    body.localScale = Vector3.one * 0.82f;
                    Part(body, "Torso", PrimitiveType.Sphere, new Vector3(0f, -0.12f, 0f),
                        new Vector3(0.72f, 0.82f, 0.60f), Yellow);
                    Part(body, "Belly", PrimitiveType.Sphere, new Vector3(0f, -0.22f, 0.22f),
                        new Vector3(0.46f, 0.56f, 0.30f), Cream);
                    var head2 = Pivot(body, "Head", new Vector3(0f, 0.66f, 0f));
                    Part(head2, "HeadMesh", PrimitiveType.Sphere, Vector3.zero,
                        new Vector3(0.70f, 0.68f, 0.62f), Yellow);
                    Part(head2, "Hair", PrimitiveType.Sphere, new Vector3(0f, 0.16f, -0.08f),
                        new Vector3(0.76f, 0.58f, 0.68f), Black);
                    Part(head2, "FacePlate", PrimitiveType.Sphere, new Vector3(0f, -0.04f, 0.14f),
                        new Vector3(0.60f, 0.56f, 0.48f), Yellow);
                    Face(head2, 0.02f, 0.36f, 0.16f, lashes: true);
                    SantaHat(head2, 0.40f, 1.05f);
                    Limbs(body, Yellow, Yellow, 0.40f, 0.18f);
                    break;

                case 3: // Mouse: bright yellow, big round ears, long tail
                    body.localScale = Vector3.one * 0.9f;
                    Part(body, "Torso", PrimitiveType.Sphere, new Vector3(0f, -0.10f, 0f),
                        new Vector3(0.74f, 0.84f, 0.62f), new Color(0.97f, 0.81f, 0.25f));
                    Part(body, "Belly", PrimitiveType.Sphere, new Vector3(0f, -0.20f, 0.23f),
                        new Vector3(0.48f, 0.58f, 0.30f), Cream);
                    var head3 = Pivot(body, "Head", new Vector3(0f, 0.64f, 0f));
                    foreach (float sx in new[] { -1f, 1f })
                    {
                        Part(head3, "Ear", PrimitiveType.Sphere, new Vector3(sx * 0.34f, 0.30f, 0f),
                            new Vector3(0.38f, 0.38f, 0.12f), new Color(0.97f, 0.81f, 0.25f));
                        Part(head3, "InnerEar", PrimitiveType.Sphere, new Vector3(sx * 0.34f, 0.30f, 0.06f),
                            new Vector3(0.24f, 0.24f, 0.06f), Pink);
                    }
                    Part(head3, "HeadMesh", PrimitiveType.Sphere, Vector3.zero,
                        new Vector3(0.68f, 0.62f, 0.58f), new Color(0.97f, 0.81f, 0.25f));
                    Face(head3, 0.04f, 0.27f, 0.15f);
                    SantaHat(head3, 0.36f);
                    var tail3 = Pivot(body, "Tail", new Vector3(0f, -0.42f, -0.30f));
                    Part(tail3, "TailMesh", PrimitiveType.Capsule, new Vector3(0.16f, -0.05f, -0.28f),
                        new Vector3(0.07f, 0.42f, 0.07f), Pink, new Vector3(72f, 0f, -24f));
                    Limbs(body, new Color(0.97f, 0.81f, 0.25f), new Color(0.97f, 0.81f, 0.25f), 0.42f, 0.20f);
                    break;

                case 4: // Egg: small cream egg
                    body.localScale = Vector3.one * 0.68f;
                    Part(body, "Torso", PrimitiveType.Sphere, new Vector3(0f, -0.02f, 0f),
                        new Vector3(0.78f, 1.02f, 0.68f), new Color(0.95f, 0.89f, 0.68f));
                    var head4 = Pivot(body, "Head", new Vector3(0f, 0.30f, 0f));
                    Face(head4, 0f, 0.31f, 0.15f);
                    SantaHat(head4, 0.52f, 0.85f);
                    Limbs(body, new Color(0.95f, 0.89f, 0.68f), new Color(0.95f, 0.89f, 0.68f), 0.42f, 0.20f);
                    break;

                default: // 0 Fat dragon (main character)
                    Part(body, "Torso", PrimitiveType.Sphere, new Vector3(0f, -0.08f, 0f),
                        new Vector3(0.92f, 1.0f, 0.78f), Yellow);
                    Part(body, "Belly", PrimitiveType.Sphere, new Vector3(0f, -0.20f, 0.26f),
                        new Vector3(0.60f, 0.72f, 0.38f), Cream);
                    foreach (float sx in new[] { -1f, 1f })
                        Part(body, "Wing", PrimitiveType.Sphere, new Vector3(sx * 0.52f, 0.22f, -0.30f),
                            new Vector3(0.52f, 0.36f, 0.08f), Cream, new Vector3(0f, sx * -32f, sx * 24f));
                    var tail0 = Pivot(body, "Tail", new Vector3(0f, -0.44f, -0.34f));
                    Part(tail0, "TailMesh", PrimitiveType.Capsule, new Vector3(0f, -0.06f, -0.30f),
                        new Vector3(0.26f, 0.40f, 0.26f), Yellow, new Vector3(76f, 0f, 0f));
                    var head0 = Pivot(body, "Head", new Vector3(0f, 0.74f, 0f));
                    Part(head0, "HeadMesh", PrimitiveType.Sphere, Vector3.zero,
                        new Vector3(0.78f, 0.72f, 0.68f), Yellow);
                    Part(head0, "Muzzle", PrimitiveType.Sphere, new Vector3(0f, -0.16f, 0.28f),
                        new Vector3(0.40f, 0.30f, 0.28f), Cream);
                    foreach (float sx in new[] { -1f, 1f })
                        Part(head0, "Horn", PrimitiveType.Capsule, new Vector3(sx * 0.26f, 0.40f, 0f),
                            new Vector3(0.15f, 0.22f, 0.15f), Cream, new Vector3(0f, 0f, sx * -16f));
                    Face(head0, 0.06f, 0.32f, 0.17f);
                    SantaHat(head0, 0.42f, 1.1f);
                    Limbs(body, Yellow, Yellow, 0.50f, 0.24f);
                    break;
            }
            return root;
        }
    }
}
