using UnityEngine;
using ChronoLoop.Gameplay;

namespace ChronoLoop
{
    public sealed class RunSessionController : MonoBehaviour
    {
        [SerializeField] private TimeLoopManager timeLoop;
        [SerializeField] private WaveDirector waveDirector;
        [SerializeField] private CitadelHealth citadelHealth;
        [SerializeField] private RoadBuilder roads;
        private int lastRoadPathCount;
        [SerializeField, Min(0)] private int completionFragmentReward = 1;
        private bool finished;

        private void Awake()
        {
            if (timeLoop == null) timeLoop = FindFirstObjectByType<TimeLoopManager>();
            if (waveDirector == null) waveDirector = FindFirstObjectByType<WaveDirector>();
            if (citadelHealth == null) citadelHealth = FindFirstObjectByType<CitadelHealth>();
            if (roads == null) roads = FindFirstObjectByType<RoadBuilder>();
            lastRoadPathCount = roads != null ? roads.Path.Count : 0;
        }

        private void OnEnable()
        {
            if (waveDirector != null) waveDirector.RunCompleted += OnRunCompleted;
            if (citadelHealth != null) citadelHealth.Fallen += OnCitadelFallen;
            if (roads != null) roads.PathChanged += OnRoadPathChanged;
        }

        private void Start()
        {
            if (timeLoop == null)
            {
                Debug.LogError("RunSessionController requires TimeLoopManager.", this);
                enabled = false;
                return;
            }
            lastRoadPathCount = roads != null ? roads.Path.Count : 0;
            timeLoop.BeginLoop();
        }

        private void OnDisable()
        {
            if (waveDirector != null) waveDirector.RunCompleted -= OnRunCompleted;
            if (citadelHealth != null) citadelHealth.Fallen -= OnCitadelFallen;
            if (roads != null) roads.PathChanged -= OnRoadPathChanged;
        }

        private void OnRoadPathChanged(System.Collections.Generic.IReadOnlyList<Vector2Int> path)
        {
            if (timeLoop == null || timeLoop.Phase != LoopPhase.Active || path == null) return;
            int added = Mathf.Max(0, path.Count - lastRoadPathCount);
            lastRoadPathCount = path.Count;
            if (roads != null && roads.IsComplete && added > 0) added--;
            if (added > 0) timeLoop.AddEntropy(added * 2);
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
