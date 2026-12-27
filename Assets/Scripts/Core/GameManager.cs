using System;
using UnityEngine;

namespace StrictTraining
{
    public enum Phase { Recruit, Training }

    /// <summary>Round state machine: recruit likes -> strict training -> reset.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Round rules")]
        public int likeTarget = 3000;
        public float trainSeconds = 120f;

        public Phase Phase { get; private set; } = Phase.Recruit;
        public int Likes { get; private set; }
        public float TrainLeft { get; private set; }
        public int Round { get; private set; } = 1;
        public float SpeedMultiplier { get; private set; } = 1f;

        float boostUntil;
        public event Action OnPhaseChanged;
        public event Action<string> OnLog;

        void Awake() => Instance = this;

        void Update()
        {
            float target = Phase == Phase.Training ? 1.45f
                : (Time.time < boostUntil ? 1.9f : 1f);
            SpeedMultiplier = Mathf.Lerp(SpeedMultiplier, target, Time.deltaTime * 2.5f);

            if (Phase == Phase.Training)
            {
                TrainLeft -= Time.deltaTime;
                if (TrainLeft <= 0f) EndTraining();
            }
        }

        public void AddLikes(int count)
        {
            if (Phase == Phase.Training) return;
            Likes += count;
            Log($"点赞 +{count}，进度 {Mathf.Min(Likes, likeTarget)}/{likeTarget}");
            if (Likes >= likeTarget) StartTraining("点赞攒满");
        }

        public void StartTraining(string reason)
        {
            if (Phase == Phase.Training) return;
            Phase = Phase.Training;
            TrainLeft = trainSeconds;
            Log($"严苛训练开启（{reason}），雪天模式 {trainSeconds:0} 秒");
            if (SeasonController.Instance != null) SeasonController.Instance.SetSnow(true);
            OnPhaseChanged?.Invoke();
        }

        void EndTraining()
        {
            Phase = Phase.Recruit;
            Likes = 0;
            Round++;
            Log($"第 {Round - 1} 轮训练结束，点赞清零，进入下一轮");
            if (SeasonController.Instance != null) SeasonController.Instance.SetSnow(false);
            OnPhaseChanged?.Invoke();
        }

        public void BoostSpeed(float seconds)
        {
            boostUntil = Time.time + seconds;
            Log($"全队加速跑 {seconds:0} 秒");
        }

        public void Log(string msg)
        {
            Debug.Log("[StrictTraining] " + msg);
            OnLog?.Invoke(msg);
        }
    }
}
