using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Enemy Data", fileName = "EnemyData")]
    public sealed class EnemyDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        [Min(1f)] public float hp = 30f;
        [Min(0f)] public float speed = 1.5f;
        [Min(0f)] public float physicalArmor;
        [Min(0f)] public float magicalArmor;
        [Min(0)] public int goldReward = 5;
        public MovementType movement;
        public GameObject prefab;
    }
}
