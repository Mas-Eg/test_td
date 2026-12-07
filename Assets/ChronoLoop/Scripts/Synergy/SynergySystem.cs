using System.Collections.Generic;
using UnityEngine;

namespace ChronoLoop
{
    public sealed class SynergySystem : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        [SerializeField, Min(2)] private int forestClusterThreshold = 3;
        [SerializeField] private float archerRangeMultiplier = 1.25f;
        private readonly HashSet<Vector2Int> activeForestCells = new HashSet<Vector2Int>();
        public int ActiveGroveCount { get; private set; }

        private void Awake()
        {
            if (grid == null) grid = FindFirstObjectByType<GridSystem>();
            Subscribe();
        }
        private void Start() => RecalculateAll();
        public void Initialize(GridSystem targetGrid)
        {
            Unsubscribe();
            grid = targetGrid;
            Subscribe();
            RecalculateAll();
        }
        private void OnEnable() => Subscribe();
        private void OnDisable() => Unsubscribe();
        private void Subscribe()
        {
            if (grid != null) grid.CellChanged -= OnCellChanged;
            if (grid != null) grid.CellChanged += OnCellChanged;
        }
        private void Unsubscribe() { if (grid != null) grid.CellChanged -= OnCellChanged; }
        private void OnCellChanged(GridCell _) => RecalculateAll();

        public void RecalculateAll()
        {
            if (grid == null) return;
            activeForestCells.Clear(); ActiveGroveCount = 0;
            var visited = new HashSet<Vector2Int>();
            foreach (var cell in grid.AllCells)
            {
                if (cell.Kind != TileKind.Forest || visited.Contains(cell.Coordinates)) continue;
                var component = FloodForest(cell.Coordinates, visited);
                if (component.Count >= forestClusterThreshold)
                {
                    ActiveGroveCount++;
                    foreach (var p in component) activeForestCells.Add(p);
                }
            }
            ApplyTowerModifiers();
        }

        private List<Vector2Int> FloodForest(Vector2Int start, HashSet<Vector2Int> visited)
        {
            var component = new List<Vector2Int>();
            var queue = new Queue<Vector2Int>(); queue.Enqueue(start); visited.Add(start);
            while (queue.Count > 0)
            {
                var p = queue.Dequeue(); component.Add(p);
                foreach (var neighbor in grid.GetOrthogonalNeighbors(p))
                {
                    var n = neighbor.Coordinates;
                    if (neighbor.Kind == TileKind.Forest && visited.Add(n)) queue.Enqueue(n);
                }
            }
            return component;
        }

        private void ApplyTowerModifiers()
        {
            foreach (var cell in grid.AllCells)
            {
                if (cell.Kind != TileKind.Tower) continue;
                bool groveNearby = false;
                foreach (var n in grid.GetOrthogonalNeighbors(cell.Coordinates))
                    if (activeForestCells.Contains(n.Coordinates)) { groveNearby = true; break; }
                var tower = cell.GetComponentInChildren<TowerSynergyReceiver>();
                if (tower == null && cell.Content != null) tower = cell.Content.AddComponent<TowerSynergyReceiver>();
                if (tower != null) tower.SetGroveBonus(groveNearby ? archerRangeMultiplier : 1f);
            }
        }

        public bool IsAncientGroveCell(Vector2Int p) => activeForestCells.Contains(p);
    }

    public sealed class TowerSynergyReceiver : MonoBehaviour
    {
        [SerializeField] private float baseRange = 4f;
        public float RangeMultiplier { get; private set; } = 1f;
        public float EffectiveRange => baseRange * RangeMultiplier;
        public bool HasAncientGroveBonus => RangeMultiplier > 1.001f;
        public void SetGroveBonus(float multiplier) => RangeMultiplier = Mathf.Max(1f, multiplier);
    }
}
