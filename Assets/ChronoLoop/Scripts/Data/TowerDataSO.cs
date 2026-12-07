using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Tower Data", fileName = "TowerData")]
    public sealed class TowerDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public AttackType attackType;
        public int buildCost;
        public int upgradeCost = 50;
        public float damage = 10f;
        public float attacksPerSecond = 1f;
        public float range = 3f;
        public GameObject prefab;
        public GameObject projectilePrefab;
        public TowerDataSO nextTier;
    }
}
