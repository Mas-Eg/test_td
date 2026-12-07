using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChronoLoop;
using ChronoLoop.Data;

namespace ChronoLoop.Gameplay
{
    public sealed class WaveDirector : MonoBehaviour
    {
        [SerializeField] private List<WaveConfigSO> waves = new List<WaveConfigSO>();
        [SerializeField] private GridSystem grid;
        [SerializeField] private RoadBuilder roadBuilder;
        [SerializeField] private Transform legacySpawn;
        [SerializeField] private Transform legacyRouteEnd;
        [SerializeField] private CitadelHealth citadel;
        [SerializeField] private ResourceManager resources;
        [SerializeField, Min(0f)] private float intermission = 8f;

        public int CurrentWave { get; private set; }
        public bool BossDefeated { get; private set; }
        public event System.Action<int> WaveStarted;
        public event System.Action<int> WaveCleared;
        public event System.Action RunCompleted;
        private Coroutine run;

        private void Awake()
        {
            if (grid == null) grid = FindFirstObjectByType<GridSystem>();
            if (roadBuilder == null) roadBuilder = FindFirstObjectByType<RoadBuilder>();
            if (citadel == null) citadel = FindFirstObjectByType<CitadelHealth>();
            if (resources == null) resources = FindFirstObjectByType<ResourceManager>();
        }

        private void Start() => StartRun();

        public void StartRun()
        {
            CancelRun();
            CurrentWave = 0;
            BossDefeated = false;
            if (waves.Count > 0) run = StartCoroutine(RunWaves());
        }

        public void CancelRun()
        {
            if (run != null) StopCoroutine(run);
            run = null;
        }

        private IEnumerator RunWaves()
        {
            // The route is player-authored; do not spawn enemies until it reaches the Citadel.
            while (!HasValidRoute()) yield return null;

            foreach (WaveConfigSO wave in waves)
            {
                if (wave == null) continue;
                yield return new WaitForSeconds(intermission);
                if (citadel != null && citadel.HP <= 0) yield break;

                CurrentWave = wave.wave;
                WaveStarted?.Invoke(CurrentWave);
                List<Vector3> route = ResolveRoute();
                if (route == null || route.Count < 2)
                {
                    Debug.LogError("WaveDirector: route became invalid before wave " + wave.wave, this);
                    yield break;
                }

                if (wave.spawns == null)
                {
                    Debug.LogError("Wave " + wave.wave + " has no spawn list.", this);
                    continue;
                }

                foreach (WaveConfigSO.Spawn config in wave.spawns)
                {
                    if (config == null || config.enemy == null || config.enemy.prefab == null)
                    {
                        Debug.LogError("Wave " + wave.wave + " has an incomplete spawn entry.", this);
                        continue;
                    }
                    yield return new WaitForSeconds(config.delay);
                    for (int i = 0; i < config.count; i++)
                    {
                        GameObject instance = Instantiate(config.enemy.prefab, route[0], Quaternion.identity);
                        EnemyController enemy = instance.GetComponent<EnemyController>();
                        if (enemy == null)
                        {
                            Debug.LogError("Enemy prefab '" + instance.name + "' lacks EnemyController.", instance);
                            Destroy(instance);
                        }
                        else enemy.Init(config.enemy, route, config.hpMultiplier, citadel, resources);
                        yield return new WaitForSeconds(config.interval);
                    }
                }

                while (FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length > 0)
                {
                    if (citadel != null && citadel.HP <= 0) yield break;
                    yield return null;
                }

                if (wave.bossWave) BossDefeated = true;
                WaveCleared?.Invoke(CurrentWave);
            }

            RunCompleted?.Invoke();
            run = null;
        }

        private bool HasValidRoute()
        {
            if (grid != null && roadBuilder != null) return roadBuilder.IsComplete;
            return legacySpawn != null && legacyRouteEnd != null;
        }

        private List<Vector3> ResolveRoute()
        {
            if (grid != null && roadBuilder != null && roadBuilder.IsComplete)
                return roadBuilder.GetWorldPath();
            if (legacySpawn != null && legacyRouteEnd != null)
                return new List<Vector3> { legacySpawn.position, legacyRouteEnd.position };
            return null;
        }
    }
}
