using System;
using System.Collections.Generic;
using UnityEngine;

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
        [Header("Endpoints")]
        [SerializeField] private Vector2Int spawnCell = new Vector2Int(0, 3);
        [SerializeField] private Vector2Int citadelCell = new Vector2Int(11, 3);

        private GridCell[,] cells;
        private GameObject citadelInstance;
        public int Width => width;
        public int Height => height;
        public float CellSize => cellSize;
        public Vector2Int SpawnCell => spawnCell;
        public Vector2Int CitadelCell => citadelCell;
        public event Action<GridCell> CellChanged;
        public event Action<GridCell> CellClicked;
        public IEnumerable<GridCell> AllCells
        {
            get { if (cells == null) yield break; for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) yield return cells[x, y]; }
        }

        public void Configure(int w, int h, float size, GameObject grass, GameObject dirt, GameObject road, GameObject tree, GameObject rock, GameObject tower, GameObject citadel)
        {
            width = w; height = h; cellSize = size;
            grassModel = grass; dirtModel = dirt; roadModel = road; treeModel = tree; rockModel = rock; towerModel = tower; citadelModel = citadel;
            spawnCell = new Vector2Int(0, h / 2);
            citadelCell = new Vector2Int(w - 1, h / 2);
        }

        public void BuildGrid()
        {
            ClearChildren();
            cells = new GridCell[width, height];
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                var go = new GameObject($"Cell_{x}_{y}");
                go.transform.SetParent(transform, false);
                go.transform.position = CellToWorld(new Vector2Int(x, y));
                var cell = go.AddComponent<GridCell>();
                cell.Initialize(this, new Vector2Int(x, y), grassModel, TileKind.Grass);
                cells[x, y] = cell;
            }
            cells[spawnCell.x, spawnCell.y].SetGroundVisual(dirtModel);
            cells[spawnCell.x, spawnCell.y].SetKind(TileKind.Spawn);
            if (citadelModel != null)
            {
                citadelInstance = Instantiate(citadelModel, CellToWorld(citadelCell), Quaternion.identity, transform);
                citadelInstance.name = "Citadel";
            }
            cells[citadelCell.x, citadelCell.y].SetGroundVisual(dirtModel);
            cells[citadelCell.x, citadelCell.y].SetKind(TileKind.Citadel);
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
            }
        }

        public bool InBounds(Vector2Int p) => p.x >= 0 && p.y >= 0 && p.x < width && p.y < height;
        public GridCell GetCell(Vector2Int p) => InBounds(p) && cells != null ? cells[p.x, p.y] : null;
        public Vector3 CellToWorld(Vector2Int p) => origin + new Vector3(p.x * cellSize, 0f, p.y * cellSize);
        public Vector2Int WorldToCell(Vector3 world)
        {
            Vector3 local = world - origin;
            return new Vector2Int(Mathf.RoundToInt(local.x / cellSize), Mathf.RoundToInt(local.z / cellSize));
        }
        public List<GridCell> GetOrthogonalNeighbors(Vector2Int p)
        {
            var result = new List<GridCell>(4);
            Vector2Int[] offsets = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            foreach (var offset in offsets) { var c = GetCell(p + offset); if (c != null) result.Add(c); }
            return result;
        }
        public GameObject GetVisual(TileKind kind)
        {
            switch (kind)
            {
                case TileKind.Road: return roadModel;
                case TileKind.Forest: return treeModel;
                case TileKind.Rock: return rockModel;
                case TileKind.Tower: return towerModel;
                default: return grassModel;
            }
        }
        public bool TryPlace(Vector2Int p, TileKind kind)
        {
            var cell = GetCell(p);
            if (cell == null || p == spawnCell || p == citadelCell) return false;
            if (kind == TileKind.Road && cell.Kind != TileKind.Grass) return false;
            if (kind != TileKind.Road && kind != TileKind.Tower && cell.Kind != TileKind.Grass) return false;
            bool success = cell.TrySet(kind, GetVisual(kind));
            if (success) CellChanged?.Invoke(cell);
            return success;
        }
        public bool Remove(Vector2Int p)
        {
            var cell = GetCell(p);
            if (cell == null || p == spawnCell || p == citadelCell || cell.Kind == TileKind.Road) return false;
            cell.ClearToGrass(grassModel); CellChanged?.Invoke(cell); return true;
        }
        public void HandleCellClicked(GridCell cell) => CellClicked?.Invoke(cell);
        public bool IsModelConfigured => grassModel != null && roadModel != null && treeModel != null && rockModel != null && towerModel != null && citadelModel != null;
    }
}
