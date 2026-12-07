using System.Collections.Generic;
using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Citadel/Building", fileName = "CitadelBuilding")]
    public sealed class CitadelBuildingDefinition : ScriptableObject
    {
        public string buildingId;
        public string displayName;
        [Min(1)] public int maximumLevel = 3;
        [Tooltip("Index 0 is the cost to upgrade from level 1 to level 2.")]
        public List<int> upgradeCosts = new List<int>();
        public List<string> unlockCardIdsAtMaximumLevel = new List<string>();
    }
}
