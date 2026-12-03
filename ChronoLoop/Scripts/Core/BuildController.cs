using UnityEngine;
using UnityEngine.InputSystem;
namespace ChronoLoop
{
    public sealed class BuildController : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        [SerializeField] private RoadBuilder roadBuilder;
        [SerializeField] private SynergySystem synergy;
        [SerializeField] private BuildMode mode = BuildMode.Road;
        public BuildMode Mode => mode;
        public void Initialize(GridSystem g, RoadBuilder r, SynergySystem s)
        {
            grid = g; roadBuilder = r; synergy = s;
            grid.CellClicked += OnCellClicked;
        }
        private void OnDestroy() { if (grid != null) grid.CellClicked -= OnCellClicked; }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) mode = BuildMode.Road;
            if (Input.GetKeyDown(KeyCode.Alpha2)) mode = BuildMode.Forest;
            if (Input.GetKeyDown(KeyCode.Alpha3)) mode = BuildMode.Rock;
            if (Input.GetKeyDown(KeyCode.Alpha4)) mode = BuildMode.Tower;
            if (Input.GetKeyDown(KeyCode.Alpha5)) mode = BuildMode.Erase;
        }
        private void OnCellClicked(GridCell cell)
        {
            Vector2Int p = cell.Coordinates;
            switch (mode)
            {
                case BuildMode.Road: roadBuilder.TryExtend(p); break;
                case BuildMode.Forest: grid.TryPlace(p, TileKind.Forest); break;
                case BuildMode.Rock: grid.TryPlace(p, TileKind.Rock); break;
                case BuildMode.Tower: grid.TryPlace(p, TileKind.Tower); break;
                case BuildMode.Erase: grid.Remove(p); break;
            }
            synergy.RecalculateAll();
        }
    }
}
