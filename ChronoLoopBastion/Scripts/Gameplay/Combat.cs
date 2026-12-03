using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChronoLoop.Data;

namespace ChronoLoop.Gameplay
{
    public sealed class CitadelHealth : MonoBehaviour
    {
        [SerializeField] private int maxHp = 20;

        public int HP { get; private set; }
        public event System.Action<int> Changed;
        public event System.Action Fallen;

        private void Awake() => HP = Mathf.Max(1, maxHp);

        public void Damage(int amount)
        {
            if (amount <= 0 || HP <= 0)
                return;

            HP = Mathf.Max(0, HP - amount);
            Changed?.Invoke(HP);

            if (HP == 0)
                Fallen?.Invoke();
        }
    }

    public sealed class EnemyController : MonoBehaviour
    {
        private EnemyDataSO data;
        private IReadOnlyList<Vector3> path;
        private int index;
        private float hp;
        private bool blocked;

        public bool Alive => hp > 0f;
        public EnemyDataSO Data => data;

        public void Init(EnemyDataSO enemyData, IReadOnlyList<Vector3> route, float multiplier = 1f)
        {
            if (enemyData == null || route == null || route.Count == 0)
            {
                Debug.LogError("EnemyController: enemy data and a non-empty route are required.", this);
                hp = 0f;
                return;
            }

            data = enemyData;
            path = route;
            hp = Mathf.Max(1f, data.hp * Mathf.Max(0.01f, multiplier));
            index = 0;
            transform.position = path[0];
        }

        private void Update()
        {
            if (!Alive || blocked || path == null || index >= path.Count)
                return;

            transform.position = Vector3.MoveTowards(
                transform.position,
                path[index],
                data.speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, path[index]) < 0.04f)
            {
                index++;
                if (index >= path.Count)
                {
                    FindFirstObjectByType<CitadelHealth>()?.Damage(1);
                    Destroy(gameObject);
                }
            }
        }

        public void SetBlocked(bool value) => blocked = value;

        public void Hit(float damage, bool magic)
        {
            if (!Alive || data == null || damage <= 0f)
                return;

            float armor = magic ? data.magicalArmor : data.physicalArmor;
            float appliedDamage = Mathf.Max(0f, damage - Mathf.Max(0f, armor));
            if (appliedDamage <= 0f)
                return;

            hp -= appliedDamage;
            if (hp <= 0f)
            {
                FindFirstObjectByType<ResourceManager>()?.Wallet.AddGold(data.goldReward);
                Destroy(gameObject);
            }
        }
    }

    public sealed class TowerController : MonoBehaviour
    {
        [SerializeField] private TowerDataSO data;

        private float cooldown;
        private int level = 1;

        private void Update()
        {
            if (data == null || data.attackType == AttackType.Barracks)
                return;

            cooldown -= Time.deltaTime;
            if (cooldown > 0f)
                return;

            EnemyController target = null;
            float bestDistance = float.MaxValue;
            TowerSynergyReceiver synergy = GetComponentInParent<TowerSynergyReceiver>();
            if (synergy == null)
                synergy = GetComponentInChildren<TowerSynergyReceiver>();
            float effectiveRange = data.range * (synergy != null ? synergy.RangeMultiplier : 1f);

            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
            {
                if (enemy == null || !enemy.Alive)
                    continue;

                if (data.attackType == AttackType.Siege && enemy.Data.movement == MovementType.Air)
                    continue;

                // The current board is laid out on XZ, so range must be measured in that plane.
                Vector3 delta = enemy.transform.position - transform.position;
                delta.y = 0f;
                float distance = delta.magnitude;

                if (distance <= effectiveRange && distance < bestDistance)
                {
                    bestDistance = distance;
                    target = enemy;
                }
            }

            if (target != null)
            {
                target.Hit(data.damage, data.attackType == AttackType.Magic);
                cooldown = 1f / Mathf.Max(0.05f, data.attacksPerSecond);
            }
        }

        public bool Upgrade(ResourceManager resources)
        {
            if (data == null || data.nextTier == null || resources == null ||
                !resources.Wallet.SpendGold(data.upgradeCost))
                return false;

            data = data.nextTier;
            level++;
            return true;
        }
    }

    public sealed class WaveDirector : MonoBehaviour
    {
        [SerializeField] private List<WaveConfigSO> waves = new List<WaveConfigSO>();
        [SerializeField] private Transform spawn;
        [SerializeField] private Transform routeEnd;
        [SerializeField, Min(0f)] private float intermission = 8f;

        public int CurrentWave { get; private set; }
        public event System.Action<int> WaveStarted;
        public event System.Action<int> WaveCleared;

        private IEnumerator Start()
        {
            foreach (WaveConfigSO wave in waves)
            {
                if (wave == null)
                    continue;

                yield return new WaitForSeconds(intermission);
                CurrentWave = wave.wave;
                WaveStarted?.Invoke(CurrentWave);

                foreach (WaveConfigSO.Spawn spawnConfig in wave.spawns)
                {
                    if (spawnConfig == null || spawnConfig.enemy == null ||
                        spawnConfig.enemy.prefab == null || spawn == null || routeEnd == null)
                    {
                        Debug.LogError($"Wave {wave.wave}: invalid spawn configuration.", this);
                        continue;
                    }

                    yield return new WaitForSeconds(spawnConfig.delay);

                    for (int i = 0; i < spawnConfig.count; i++)
                    {
                        GameObject instance = Instantiate(
                            spawnConfig.enemy.prefab, spawn.position, Quaternion.identity);

                        EnemyController enemy = instance.GetComponent<EnemyController>();
                        if (enemy != null)
                            enemy.Init(spawnConfig.enemy,
                                new List<Vector3> { spawn.position, routeEnd.position },
                                spawnConfig.hpMultiplier);
                        else
                            Debug.LogError($"Prefab '{instance.name}' has no EnemyController.", instance);

                        yield return new WaitForSeconds(spawnConfig.interval);
                    }
                }

                while (FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length > 0)
                    yield return null;

                WaveCleared?.Invoke(CurrentWave);
            }
        }
    }
}
