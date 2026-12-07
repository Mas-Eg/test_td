using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Enemy Data", fileName = "EnemyData")]
    public sealed class EnemyDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public float hp = 30f;
        public float speed = 1.5f;
        public float physicalArmor;
        public float magicalArmor;
        public int goldReward = 5;
        public MovementType movement;
        public GameObject prefab;
    }
}
