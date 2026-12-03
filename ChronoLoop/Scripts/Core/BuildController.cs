using UnityEngine;
using UnityEngine.InputSystem;

namespace ChronoLoop
{
    /// <summary>
    /// Routes keyboard build-mode shortcuts and grid clicks to the active build tool.
    /// Uses the Input System package; does not depend on the legacy UnityEngine.Input API.
    /// </summary>
    public sealed class BuildController : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        [SerializeField] private RoadBuilder roadBuilder;
        [SerializeField] private SynergySystem synergy;
        [SerializeField] private BuildMode mode = BuildMode.Road;

        public BuildMode Mode => mode;

        public void Initialize(GridSystem targetGrid, RoadBuilder targetRoadBuilder, SynergySystem targetSynergy)
        {
            UnsubscribeFromGrid();

            grid = targetGrid;
            roadBuilder = targetRoadBuilder;
            synergy = targetSynergy;

            if (grid != null)
                grid.CellClicked += OnCellClicked;
        }

        private void OnEnable()
        {
            if (grid != null)
                grid.CellClicked += OnCellClicked;
        }

        private void OnDisable() => UnsubscribeFromGrid();

        private void OnDestroy() => UnsubscribeFromGrid();

        private void UnsubscribeFromGrid()
        {
            if (grid != null)
                grid.CellClicked -= OnCellClicked;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (WasPressed(keyboard.digit1Key, keyboard.numpad1Key))
                mode = BuildMode.Road;
            else if (WasPressed(keyboard.digit2Key, keyboard.numpad2Key))
                mode = BuildMode.Forest;
            else if (WasPressed(keyboard.digit3Key, keyboard.numpad3Key))
                mode = BuildMode.Rock;
            else if (WasPressed(keyboard.digit4Key, keyboard.numpad4Key))
                mode = BuildMode.Tower;
            else if (WasPressed(keyboard.digit5Key, keyboard.numpad5Key))
                mode = BuildMode.Erase;
        }

        private static bool WasPressed(UnityEngine.InputSystem.Controls.KeyControl topRow,
            UnityEngine.InputSystem.Controls.KeyControl numpad)
        {
            return topRow.wasPressedThisFrame || numpad.wasPressedThisFrame;
        }

        private void OnCellClicked(GridCell cell)
        {
            if (cell == null || grid == null)
                return;

            Vector2Int position = cell.Coordinates;

            switch (mode)
            {
                case BuildMode.Road:
                    if (roadBuilder != null)
                        roadBuilder.TryExtend(position);
                    break;

                case BuildMode.Forest:
                    grid.TryPlace(position, TileKind.Forest);
                    break;

                case BuildMode.Rock:
                    grid.TryPlace(position, TileKind.Rock);
                    break;

                case BuildMode.Tower:
                    grid.TryPlace(position, TileKind.Tower);
                    break;

                case BuildMode.Erase:
                    grid.Remove(position);
                    break;
            }

            // SynergySystem listens to GridSystem.CellChanged and recalculates only
            // when a placement/removal actually changes a cell.
        }
    }
}
