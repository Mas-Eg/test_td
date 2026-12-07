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
        public Vector2Int CurrentEndpoint =>
            path.Count > 0 ? path[path.Count - 1] : (grid != null ? grid.SpawnCell : default);
        public bool IsComplete { get; private set; }

        public event Action<IReadOnlyList<Vector2Int>> PathChanged;
        public event Action PathCompleted;

        private void Awake()
        {
            if (grid == null) grid = FindFirstObjectByType<GridSystem>();
            path.Clear();
            if (grid != null) path.Add(grid.SpawnCell);
        }

        public void Initialize(GridSystem targetGrid)
        {
            grid = targetGrid;
            path.Clear();
            IsComplete = false;

            if (grid == null)
            {
                Debug.LogError("RoadBuilder: cannot initialize without a GridSystem.", this);
                return;
            }

            path.Add(grid.SpawnCell);
        }

        public void ResetPath()
        {
            path.Clear();
            IsComplete = false;
            if (grid != null) path.Add(grid.SpawnCell);
            PathChanged?.Invoke(path.AsReadOnly());
        }

        // Optional visual keeps compatibility with callers that only provide a cell.
        public bool TryExtend(Vector2Int next, GameObject visualOverride = null)
        {
            if (grid == null || path.Count == 0 || IsComplete || !grid.InBounds(next))
                return false;

            Vector2Int endpoint = CurrentEndpoint;
            if (Manhattan(endpoint, next) != 1 || path.Contains(next))
                return false;

            if (next == grid.CitadelCell)
            {
                path.Add(next);
                IsComplete = true;
                PathChanged?.Invoke(path.AsReadOnly());
                PathCompleted?.Invoke();
                return true;
            }

            GridCell cell = grid.GetCell(next);
            if (cell == null || cell.Kind != TileKind.Grass ||
                !grid.TryPlace(next, TileKind.Road, visualOverride))
                return false;

            path.Add(next);
            PathChanged?.Invoke(path.AsReadOnly());
            return true;
        }

        public List<Vector3> GetWorldPath()
        {
            var worldPath = new List<Vector3>(path.Count);
            if (grid == null)
                return worldPath;

            foreach (Vector2Int cell in path)
                worldPath.Add(grid.CellToWorld(cell));

            return worldPath;
        }

        public bool IsRoadCell(Vector2Int position) => path.Contains(position);

        public static int Manhattan(Vector2Int a, Vector2Int b)
        {
            return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
        }

        public bool CanBuildRoadAt(Vector2Int position)
        {
            if (grid == null || path.Count == 0 || IsComplete || !grid.InBounds(position))
                return false;

            if (Manhattan(CurrentEndpoint, position) != 1 || path.Contains(position))
                return false;

            if (position == grid.CitadelCell)
                return true;

            GridCell cell = grid.GetCell(position);
            return cell != null && cell.Kind == TileKind.Grass;
        }
    }
}
