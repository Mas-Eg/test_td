using UnityEngine;
using ChronoLoop.Gameplay;

namespace ChronoLoop
{
    public sealed class RunSessionController : MonoBehaviour
    {
        [SerializeField] private TimeLoopManager timeLoop;
        [SerializeField] private WaveDirector waveDirector;
        [SerializeField] private CitadelHealth citadelHealth;
        [SerializeField, Min(0)] private int completionFragmentReward = 1;
        private bool finished;

        private void Awake()
        {
            if (timeLoop == null) timeLoop = FindFirstObjectByType<TimeLoopManager>();
            if (waveDirector == null) waveDirector = FindFirstObjectByType<WaveDirector>();
            if (citadelHealth == null) citadelHealth = FindFirstObjectByType<CitadelHealth>();
        }

        private void OnEnable()
        {
            if (waveDirector != null) waveDirector.RunCompleted += OnRunCompleted;
            if (citadelHealth != null) citadelHealth.Fallen += OnCitadelFallen;
        }

        private void Start()
        {
            if (timeLoop == null)
            {
                Debug.LogError("RunSessionController requires TimeLoopManager.", this);
                enabled = false;
                return;
            }
            timeLoop.BeginLoop();
        }

        private void OnDisable()
        {
            if (waveDirector != null) waveDirector.RunCompleted -= OnRunCompleted;
            if (citadelHealth != null) citadelHealth.Fallen -= OnCitadelFallen;
        }

        private void OnRunCompleted()
        {
            if (finished) return;
            finished = true;
            if (timeLoop != null)
                timeLoop.CompleteLoop(true, waveDirector != null ? waveDirector.CurrentWave : 0,
                    waveDirector != null && waveDirector.BossDefeated, completionFragmentReward);
        }

        private void OnCitadelFallen()
        {
            if (finished) return;
            finished = true;
            waveDirector?.CancelRun();
            if (timeLoop != null)
                timeLoop.CompleteLoop(false, waveDirector != null ? waveDirector.CurrentWave : 0,
                    waveDirector != null && waveDirector.BossDefeated, 0);
        }
    }
}
