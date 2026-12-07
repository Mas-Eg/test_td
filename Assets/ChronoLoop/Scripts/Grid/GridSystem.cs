using System;
using System.Collections.Generic;
using UnityEngine;
using ChronoLoop.Data;
using ChronoLoop.Gameplay;

namespace ChronoLoop
{
    public sealed class GridSystem : MonoBehaviour
    {
        [Header("Grid")]
        [SerializeField, Min(2)] private int width = 12;
        [SerializeField, Min(2)] private int height = 8;
        [SerializeField, Min(0.5f)] private float cellSize = 1f;
        [SerializeField] private Vector3 origin = Vector3.zero;

        [Header("Models")]
        [SerializeField] private GameObject grassModel;
        [SerializeField] private GameObject dirtModel;
        [SerializeField] private GameObject roadModel;
        [SerializeField] private GameObject treeModel;
        [SerializeField] private GameObject rockModel;
        [SerializeField] private GameObject towerModel;
        [SerializeField] private GameObject citadelModel;
        [SerializeField] private TowerDataSO towerDefinition;

        [Header("Endpoints")]
        [SerializeField] private Vector2Int spawnCell = new Vector2Int(0, 3);
        [SerializeField] private Vector2Int citadelCell = new Vector2Int(10, 4);

        private GridCell[,] cells;

        public int Width => width;
        public int Height => height;
        public float CellSize => cellSize;
        public Vector2Int SpawnCell => spawnCell;
        public Vector2Int CitadelCell => citadelCell;
        public TowerDataSO TowerDefinition => towerDefinition;
        public int TowerBuildCost => towerDefinition != null ? Mathf.Max(0, towerDefinition.buildCost) : 0;
        public event Action<GridCell> CellChanged;
        public event Action<GridCell> CellClicked;

        public IEnumerable<GridCell> AllCells
        {
            get
            {
                if (cells == null)
                    yield break;

                for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    yield return cells[x, y];
            }
        }

        private void Awake()
        {
            if (cells == null) BuildGrid();
        }

        public void Configure(int w, int h, float size, GameObject grass, GameObject dirt,
            GameObject road, GameObject tree, GameObject rock, GameObject tower, GameObject citadel)
        {
            width = Mathf.Max(2, w);
            height = Mathf.Max(2, h);
            cellSize = Mathf.Max(0.5f, size);

            grassModel = grass;
            dirtModel = dirt;
            roadModel = road;
            treeModel = tree;
            rockModel = rock;
            towerModel = tower;
            citadelModel = citadel;

            spawnCell = new Vector2Int(0, height / 2);
            // Keep one full cell of visual margin beyond the Citadel footprint.
            citadelCell = new Vector2Int(Mathf.Max(1, width - 2), height / 2);
        }

        public void ConfigureTowerDefinition(TowerDataSO definition) => towerDefinition = definition;

        public void ResetBoard() => BuildGrid();

        public void BuildGrid()
        {
            if (width < 2 || height < 2 || cellSize <= 0f)
            {
                Debug.LogError("GridSystem: width/height must be >= 2 and cellSize must be positive.", this);
                return;
            }

            if (!InBounds(spawnCell) || !InBounds(citadelCell) || spawnCell == citadelCell)
            {
                Debug.LogError("GridSystem: Spawn and Citadel cells must be distinct coordinates inside the grid.", this);
                return;
            }

            ClearChildren();
            cells = new GridCell[width, height];

            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);
                var cellObject = new GameObject($"Cell_{x}_{y}");
                cellObject.transform.SetParent(transform, false);
                cellObject.transform.localPosition = origin + new Vector3(x * cellSize, 0f, y * cellSize);

                GridCell cell = cellObject.AddComponent<GridCell>();
                cell.Initialize(this, coordinates, grassModel, TileKind.Grass);
                cells[x, y] = cell;
            }

            GridCell spawn = GetCell(spawnCell);
            spawn.SetGroundVisual(dirtModel);
            spawn.SetKind(TileKind.Spawn);

            GridCell citadel = GetCell(citadelCell);
            citadel.SetGroundVisual(dirtModel);
            citadel.SetKind(TileKind.Citadel);

            if (citadelModel != null)
            {
                GameObject citadelInstance = Instantiate(citadelModel, citadel.transform);
                citadelInstance.name = "CitadelVisual";
                citadelInstance.transform.localPosition = Vector3.zero;
                citadelInstance.transform.localRotation = Quaternion.identity;
                ModelMaterialBinder.Apply(citadelInstance, "Citadel");
            }
        }

        /// <summary>
        /// Places deterministic scenery after the road has been reserved. The route and
        /// endpoint cells are never occupied by decorative objects.
        /// </summary>
        public void PopulateEnvironment(ICollection<Vector2Int> reservedCells)
        {
            var reserved = reservedCells != null
                ? new HashSet<Vector2Int>(reservedCells)
                : new HashSet<Vector2Int>();

            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);
                if (reserved.Contains(position) ||
                    RoadBuilder.Manhattan(position, spawnCell) <= 1 ||
                    RoadBuilder.Manhattan(position, citadelCell) <= 1)
                    continue;

                GridCell cell = GetCell(position);
                if (cell == null || cell.Kind != TileKind.Grass)
                    continue;

                int pattern = (x * 17 + y * 31) % 11;
                bool borderBand = x == 1 || x == width - 2 || y == 1 || y == height - 2;

                if (borderBand && pattern <= 2)
                    TryPlace(position, TileKind.Forest);
                else if (borderBand && pattern == 7)
                    TryPlace(position, TileKind.Rock);
                else if (!borderBand && pattern == 10 &&
                         x > 2 && x < width - 3 && y > 1 && y < height - 2)
                    TryPlace(position, TileKind.Rock);
            }
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;
                if (Application.isPlaying)
                    Destroy(child);
                else
                    DestroyImmediate(child);
            }

            cells = null;
        }

        public bool InBounds(Vector2Int position)
        {
            return position.x >= 0 && position.y >= 0 &&
                   position.x < width && position.y < height;
        }

        public GridCell GetCell(Vector2Int position)
        {
            return InBounds(position) && cells != null ? cells[position.x, position.y] : null;
        }

        public Vector3 CellToWorld(Vector2Int position)
        {
            Vector3 localPosition = origin + new Vector3(position.x * cellSize, 0f, position.y * cellSize);
            return transform.TransformPoint(localPosition);
        }

        public Vector2Int WorldToCell(Vector3 worldPosition)
        {
            Vector3 localPosition = transform.InverseTransformPoint(worldPosition) - origin;
            return new Vector2Int(
                Mathf.RoundToInt(localPosition.x / cellSize),
                Mathf.RoundToInt(localPosition.z / cellSize));
        }

        public List<GridCell> GetOrthogonalNeighbors(Vector2Int position)
        {
            var result = new List<GridCell>(4);
            Vector2Int[] offsets =
            {
                Vector2Int.up,
                Vector2Int.down,
                Vector2Int.left,
                Vector2Int.right
            };

            foreach (Vector2Int offset in offsets)
            {
                GridCell neighbor = GetCell(position + offset);
                if (neighbor != null)
                    result.Add(neighbor);
            }

            return result;
        }

        public GameObject GetVisual(TileKind kind)
        {
            switch (kind)
            {
                case TileKind.Road: return roadModel;
                case TileKind.Forest: return treeModel;
                case TileKind.Rock:
                case TileKind.Mountain:
                case TileKind.Crystal: return rockModel;
                case TileKind.Swamp: return dirtModel;
                case TileKind.Tower: return towerModel;
                default: return grassModel;
            }
        }

        public bool TryPlace(Vector2Int position, TileKind kind) =>
            TryPlace(position, kind, null);

        public bool TryPlace(Vector2Int position, TileKind kind, GameObject visualOverride)
        {
            GridCell cell = GetCell(position);
            if (cell == null || position == spawnCell || position == citadelCell) return false;
            if (kind == TileKind.Grass || kind == TileKind.Spawn || kind == TileKind.Citadel) return false;
            if (cell.Kind != TileKind.Grass) return false;

            GameObject visual = visualOverride != null ? visualOverride : GetVisual(kind);
            bool success = cell.TrySet(kind, visual);
            if (!success) return false;

            if (kind == TileKind.Tower && cell.Content != null && towerDefinition != null)
            {
                TowerController controller = cell.Content.GetComponent<TowerController>();
                if (controller == null) controller = cell.Content.AddComponent<TowerController>();
                controller.SetDefinition(towerDefinition);
            }

            CellChanged?.Invoke(cell);
            return true;
        }

        public bool Remove(Vector2Int position)
        {
            GridCell cell = GetCell(position);
            if (cell == null || position == spawnCell || position == citadelCell ||
                cell.Kind == TileKind.Road)
                return false;

            cell.ClearToGrass(grassModel);
            CellChanged?.Invoke(cell);
            return true;
        }

        public void HandleCellClicked(GridCell cell) => CellClicked?.Invoke(cell);

        public bool IsModelConfigured =>
            grassModel != null && dirtModel != null && roadModel != null && treeModel != null &&
            rockModel != null && towerModel != null && citadelModel != null;
    }
}
