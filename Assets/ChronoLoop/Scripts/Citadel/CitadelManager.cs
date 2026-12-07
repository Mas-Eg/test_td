using System;
using System.Collections.Generic;
using UnityEngine;
using ChronoLoop.Data;

namespace ChronoLoop
{
    public sealed class CitadelManager : MonoBehaviour
    {
        [SerializeField] private TimeLoopManager timeLoop;
        [SerializeField] private List<CitadelBuildingDefinition> buildings = new List<CitadelBuildingDefinition>();
        public event Action<CitadelBuildingDefinition, int> BuildingUpgraded;

        private void Awake() { if (timeLoop == null) timeLoop = FindFirstObjectByType<TimeLoopManager>(); }
        private void Start()
        {
            if (timeLoop == null) return;
            foreach (CitadelBuildingDefinition definition in buildings)
                if (definition != null && !string.IsNullOrWhiteSpace(definition.buildingId) &&
                    timeLoop.GetBuildingLevel(definition.buildingId) == 0)
                    timeLoop.SetBuildingLevel(definition.buildingId, 1);
        }

        public int GetLevel(string id) => timeLoop != null ? timeLoop.GetBuildingLevel(id) : 0;

        public bool TryUpgrade(string id)
        {
            if (timeLoop == null) return false;
            CitadelBuildingDefinition definition = buildings.Find(x => x != null && x.buildingId == id);
            if (definition == null || string.IsNullOrWhiteSpace(definition.buildingId)) return false;
            int currentLevel = Mathf.Max(1, timeLoop.GetBuildingLevel(id));
            if (currentLevel >= definition.maximumLevel) return false;
            int costIndex = currentLevel - 1;
            if (definition.upgradeCosts == null || costIndex >= definition.upgradeCosts.Count) return false;
            int cost = Mathf.Max(0, definition.upgradeCosts[costIndex]);
            if (!timeLoop.TrySpendChronoshards(cost)) return false;

            int nextLevel = currentLevel + 1;
            timeLoop.SetBuildingLevel(id, nextLevel);
            if (nextLevel >= definition.maximumLevel)
                foreach (string cardId in definition.unlockCardIdsAtMaximumLevel)
                    timeLoop.UnlockCard(cardId);
            BuildingUpgraded?.Invoke(definition, nextLevel);
            return true;
        }
    }
}
