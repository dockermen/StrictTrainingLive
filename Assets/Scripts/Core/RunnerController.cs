using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// One audience member in the formation. Visual is a placeholder built
    /// from primitives (see PlaceholderFactory); swap BuildVisual() for a
    /// real FBX prefab later without touching game logic.
    /// Types: 0 fat dragon, 1 coach, 2 girl, 3 mouse, 4 egg.
    /// </summary>
    public class RunnerController : MonoBehaviour
    {
        public string DisplayName { get; private set; }
        public int TypeIndex { get; private set; }
        public Vector3 SlotPosition;
        public bool Featured;

        Transform visual, body, armL, armR, legL, legR, tail, namePlate;
        float baseBodyY = 0.95f;
        Vector3 baseBodyScale = Vector3.one;
        float phase, danceUntil;
        Vector3 baseScale = Vector3.one;

        public bool Dancing => Time.time < danceUntil;

        public void Init(string displayName, int typeIndex)
        {
            DisplayName = displayName;
            TypeIndex = typeIndex;
            phase = Random.Range(0f, Mathf.PI * 2f);
            BuildVisual();
            BuildNamePlate();
        }

        void BuildVisual()
        {
            if (visual != null) Destroy(visual.gameObject);
            visual = PlaceholderFactory.Build(TypeIndex).transform;
            visual.SetParent(transform, false);
            body = visual.Find("Body");
            if (body != null) { baseBodyY = body.localPosition.y; baseBodyScale = body.localScale; }
            armL = visual.Find("Body/ArmL"); armR = visual.Find("Body/ArmR");
            legL = visual.Find("Body/LegL"); legR = visual.Find("Body/LegR");
            tail = visual.Find("Body/Tail");
        }

        void BuildNamePlate()
        {
            var go = new GameObject("NamePlate");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 2.18f, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.text = DisplayName;
            tm.fontSize = 48;
            tm.characterSize = 0.034f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
            namePlate = go.transform;
        }

        public void ChangeType()
        {
            TypeIndex = (TypeIndex + 1 + Random.Range(0, 4)) % 5;
            BuildVisual();
        }

        public void Dance(float seconds) => danceUntil = Time.time + seconds;

        void Update()
        {
            float speed = GameManager.Instance != null ? GameManager.Instance.SpeedMultiplier : 1f;
            bool dancing = Dancing;
            float t = Time.time * (dancing ? 9f : 7.5f * speed) + phase;
            float swing = Mathf.Sin(t);

            // Move toward slot (or spotlight when featured)
            Vector3 target = Featured ? new Vector3(0f, 0f, 2.4f) : SlotPosition;
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * 3.5f);
            float targetScale = Featured ? 1.3f : 1f;
            transform.localScale = Vector3.Lerp(transform.localScale,
                baseScale * targetScale, Time.deltaTime * 3.5f);
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.Euler(0f, Featured ? 0f : 8f, 0f), Time.deltaTime * 3f);

            if (body != null)
            {
                float bob = dancing ? Mathf.Abs(Mathf.Sin(t)) * 0.16f
                                    : Mathf.Abs(swing) * 0.07f;
                body.localPosition = new Vector3(0f, baseBodyY + bob, 0f);
                // squash & stretch for fleshy feel
                float sq = dancing ? Mathf.Sin(t * 2f) * 0.06f : swing * 0.03f;
                body.localScale = new Vector3(baseBodyScale.x * (1f + sq), baseBodyScale.y * (1f - sq), baseBodyScale.z * (1f + sq));
                body.localRotation = Quaternion.Euler(0f, 0f,
                    dancing ? Mathf.Sin(t) * 10f : swing * 3f);
            }
            if (armL != null) armL.localRotation = Quaternion.Euler(
                dancing ? -150f + swing * 35f : swing * 42f, 0f, 14f);
            if (armR != null) armR.localRotation = Quaternion.Euler(
                dancing ? -150f - swing * 35f : -swing * 42f, 0f, -14f);
            if (legL != null) legL.localRotation = Quaternion.Euler(
                dancing ? swing * 18f : swing * 48f, 0f, 0f);
            if (legR != null) legR.localRotation = Quaternion.Euler(
                dancing ? -swing * 18f : -swing * 48f, 0f, 0f);
            if (tail != null) tail.localRotation = Quaternion.Euler(0f, swing * 22f, 0f);

            if (namePlate != null && Camera.main != null)
            {
                namePlate.rotation = Camera.main.transform.rotation;
                // Only near rows show names, like the reference stream
                namePlate.gameObject.SetActive(Featured || SlotPosition.z > -4.5f);
            }
        }
    }
}
