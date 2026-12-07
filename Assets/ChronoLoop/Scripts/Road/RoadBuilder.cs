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

        private void Start()
        {
            if (grid == null)
                grid = FindFirstObjectByType<GridSystem>();

            if (grid == null)
            {
                Debug.LogError("RoadBuilder: GridSystem was not found; default route was not generated.", this);
                return;
            }

            if (path.Count <= 1)
                BuildDefaultRoute();

            grid.PopulateEnvironment(path);
        }

        /// <summary>
        /// Creates a deterministic, winding spawn-to-Citadel route for the first playable run.
        /// Players can extend/customize the route later through the normal build controls.
        /// </summary>
        private void BuildDefaultRoute()
        {
            ResetPath();

            int middleY = Mathf.Clamp(grid.Height / 2, 1, grid.Height - 2);
            int firstTurnX = Mathf.Clamp(grid.Width / 5, 1, grid.Width - 3);
            int secondTurnX = Mathf.Clamp(grid.Width / 2, firstTurnX + 1, grid.Width - 2);
            int thirdTurnX = Mathf.Clamp((grid.Width * 2) / 3, secondTurnX + 1, grid.Width - 2);
            int upperY = Mathf.Clamp(middleY - 2, 0, grid.Height - 1);
            int lowerY = Mathf.Clamp(middleY + 1, 0, grid.Height - 1);

            var waypoints = new List<Vector2Int>
            {
                new Vector2Int(firstTurnX, middleY),
                new Vector2Int(firstTurnX, upperY),
                new Vector2Int(secondTurnX - 1, upperY),
                new Vector2Int(secondTurnX - 1, middleY),
                new Vector2Int(thirdTurnX, middleY),
                new Vector2Int(thirdTurnX, lowerY),
                new Vector2Int(grid.CitadelCell.x, lowerY),
                grid.CitadelCell
            };

            foreach (Vector2Int waypoint in waypoints)
            {
                Vector2Int current = CurrentEndpoint;
                while (current.x != waypoint.x)
                {
                    current.x += waypoint.x > current.x ? 1 : -1;
                    if (!TryExtend(current))
                    {
                        Debug.LogError("RoadBuilder: failed to generate default route at " + current + ".", this);
                        return;
                    }
                }

                while (current.y != waypoint.y)
                {
                    current.y += waypoint.y > current.y ? 1 : -1;
                    if (!TryExtend(current))
                    {
                        Debug.LogError("RoadBuilder: failed to generate default route at " + current + ".", this);
                        return;
                    }
                }
            }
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
