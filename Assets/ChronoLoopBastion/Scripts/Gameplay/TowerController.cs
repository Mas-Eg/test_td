using UnityEngine;
using ChronoLoop;
using ChronoLoop.Data;

namespace ChronoLoop.Gameplay
{
    public sealed class TowerController : MonoBehaviour
    {
        [SerializeField] private TowerDataSO data;
        private float cooldown;
        private int level = 1;
        public int Level => level;
        public TowerDataSO Data => data;

        private void Update()
        {
            if (data == null || data.attackType == AttackType.Barracks) return;
            cooldown -= Time.deltaTime;
            if (cooldown > 0f) return;

            TowerSynergyReceiver synergy = GetComponentInParent<TowerSynergyReceiver>();
            if (synergy == null) synergy = GetComponentInChildren<TowerSynergyReceiver>();
            float range = data.range * (synergy != null ? synergy.RangeMultiplier : 1f);
            EnemyController target = null;
            float bestDistance = float.MaxValue;

            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
            {
                if (enemy == null || !enemy.Alive || enemy.Data == null) continue;
                if (data.attackType == AttackType.Siege && enemy.Data.movement == MovementType.Air) continue;
                Vector3 delta = enemy.transform.position - transform.position;
                delta.y = 0f;
                float distance = delta.magnitude;
                if (distance <= range && distance < bestDistance)
                {
                    bestDistance = distance;
                    target = enemy;
                }
            }

            if (target == null) return;
            target.Hit(data.damage, data.attackType == AttackType.Magic);
            cooldown = 1f / Mathf.Max(0.05f, data.attacksPerSecond);
        }

        public bool Upgrade(ResourceManager resources)
        {
            if (data == null || data.nextTier == null || resources == null || resources.Wallet == null ||
                !resources.Wallet.SpendGold(data.upgradeCost)) return false;
            data = data.nextTier;
            level++;
            return true;
        }

        public void SetDefinition(TowerDataSO definition) => data = definition;
    }
}
