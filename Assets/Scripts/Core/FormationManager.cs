using System.Collections.Generic;
using UnityEngine;

namespace StrictTraining
{
    /// <summary>Audience formation on the track: 5 lanes, rows receding.</summary>
    public class FormationManager : MonoBehaviour
    {
        public static FormationManager Instance { get; private set; }

        public int initialRunners = 45;
        public int maxRunners = 160;
        public float laneSpacing = 1.55f;
        public float rowSpacing = 1.75f;

        readonly List<RunnerController> runners = new List<RunnerController>();
        public int Count => runners.Count;
        public RunnerController Featured { get; private set; }
        float featuredUntil;

        void Awake() => Instance = this;

        void Start()
        {
            for (int i = 0; i < initialRunners; i++) AddRunner(null);
        }

        void Update()
        {
            if (Featured != null && Time.time >= featuredUntil)
            {
                Featured.Featured = false;
                Featured = null;
            }
        }

        public RunnerController AddRunner(string name)
        {
            if (runners.Count >= maxRunners) return null;
            int i = runners.Count;
            var go = new GameObject("Runner_" + i);
            go.transform.SetParent(transform, false);
            var r = go.AddComponent<RunnerController>();
            int lane = i % 5, row = i / 5;
            r.SlotPosition = new Vector3((lane - 2) * laneSpacing, 0f, -row * rowSpacing);
            go.transform.position = r.SlotPosition + new Vector3(0f, 0f, -6f); // run in
            r.Init(string.IsNullOrEmpty(name) ? NamePool.Random() : name,
                   WeightedType());
            runners.Add(r);
            if (name != null)
                GameManager.Instance?.Log($"{r.DisplayName} 加入跑步");
            return r;
        }

        // Fat dragon is the majority, like the reference stream
        int WeightedType()
        {
            float v = Random.value;
            if (v < 0.52f) return 0;
            if (v < 0.72f) return 1;
            if (v < 0.84f) return 2;
            if (v < 0.94f) return 3;
            return 4;
        }

        public void Feature(RunnerController r, float seconds)
        {
            if (Featured != null) Featured.Featured = false;
            Featured = r;
            featuredUntil = Time.time + seconds;
            if (r != null)
            {
                r.Featured = true;
                r.Dance(seconds);
            }
            CameraDirector.Instance?.FocusFeatured(seconds);
        }

        public void AllDance(float seconds)
        {
            foreach (var r in runners) r.Dance(seconds);
        }

        public RunnerController FindByName(string name)
            => runners.Find(r => r.DisplayName == name);

        public RunnerController RandomRunner()
            => runners.Count == 0 ? null : runners[Random.Range(0, runners.Count)];
    }
}
