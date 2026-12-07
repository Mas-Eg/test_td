using System.Collections.Generic;
using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Wave Config", fileName = "WaveConfig")]
    public sealed class WaveConfigSO : ScriptableObject
    {
        [System.Serializable]
        public sealed class Spawn
        {
            public EnemyDataSO enemy;
            public int count = 5;
            public float delay = 1f;
            public float interval = 1f;
            public float hpMultiplier = 1f;
        }

        public int wave = 1;
        public bool bossWave;
        public List<Spawn> spawns = new List<Spawn>();
    }
}
