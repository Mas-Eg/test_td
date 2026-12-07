using UnityEngine;

namespace ChronoLoop.Data
{
    [CreateAssetMenu(menuName = "Chrono Loop/Tile Data", fileName = "TileData")]
    public sealed class TileDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public TileType type;
        [Min(0)] public int manaCost;
        public GameObject visualPrefab;
        [TextArea] public string synergyRules;
    }
}
