using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChronoLoop
{
    public sealed class RoadBuilder : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        private readonly List<Vector2Int> path = new List<Vector2Int>();
        public IReadOnlyList<Vector2Int> Path => path;
        public Vector2Int CurrentEndpoint => path.Count == 0 ? grid.SpawnCell : path[path.Count - 1];
        public bool IsComplete { get; private set; }
        public event Action<IReadOnlyList<Vector2Int>> PathChanged;
        public event Action PathCompleted;

        public void Initialize(GridSystem targetGrid)
        {
            grid = targetGrid;
            path.Clear(); path.Add(grid.SpawnCell); IsComplete = false;
        }

        public bool TryExtend(Vector2Int next)
        {
            if (grid == null || IsComplete || !grid.InBounds(next)) return false;
            Vector2Int end = CurrentEndpoint;
            if (Manhattan(end, next) != 1) return false;
            if (path.Contains(next)) return false;
            if (next == grid.CitadelCell)
            {
                path.Add(next); IsComplete = true;
                PathChanged?.Invoke(path.AsReadOnly()); PathCompleted?.Invoke(); return true;
            }
            var cell = grid.GetCell(next);
            if (cell == null || cell.Kind != TileKind.Grass) return false;
            if (!grid.TryPlace(next, TileKind.Road)) return false;
            path.Add(next);
            PathChanged?.Invoke(path.AsReadOnly());
            return true;
        }

        public bool IsRoadCell(Vector2Int p) => path.Contains(p);
        public static int Manhattan(Vector2Int a, Vector2Int b) => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

        public bool CanBuildRoadAt(Vector2Int p) => !IsComplete && Manhattan(CurrentEndpoint, p) == 1 && !path.Contains(p) && (p == grid.CitadelCell || (grid.GetCell(p) != null && grid.GetCell(p).Kind == TileKind.Grass));
    }
}
