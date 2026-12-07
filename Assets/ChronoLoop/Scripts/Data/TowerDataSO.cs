using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Tower Data", fileName = "TowerData")]
    public sealed class TowerDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public AttackType attackType;
        [Min(0)] public int buildCost;
        [Min(0)] public int upgradeCost = 50;
        [Min(0f)] public float damage = 10f;
        [Min(0.05f)] public float attacksPerSecond = 1f;
        [Min(0f)] public float range = 3f;
        public GameObject prefab;
        public GameObject projectilePrefab;
        public TowerDataSO nextTier;
    }
}
