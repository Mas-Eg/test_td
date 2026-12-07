using UnityEngine;
using UnityEngine.InputSystem;
using ChronoLoop.Gameplay;

namespace ChronoLoop
{
    public sealed class BuildController : MonoBehaviour
    {
        [SerializeField] private GridSystem grid;
        [SerializeField] private RoadBuilder roadBuilder;
        [SerializeField] private SynergySystem synergy;
        [SerializeField] private DeckController deck;
        [SerializeField] private ResourceManager resources;
        [SerializeField] private BuildMode mode = BuildMode.Road;
        [SerializeField] private bool cardMode;
        [SerializeField, Range(0, 4)] private int selectedCardIndex;

        public BuildMode Mode => mode;
        public bool CardMode => cardMode;
        public int SelectedCardIndex => selectedCardIndex;

        public void Initialize(GridSystem targetGrid, RoadBuilder targetRoadBuilder, SynergySystem targetSynergy)
        {
            UnsubscribeFromGrid();
            grid = targetGrid;
            roadBuilder = targetRoadBuilder;
            synergy = targetSynergy;
            SubscribeToGrid();
        }

        public void ConfigureCards(DeckController targetDeck, ResourceManager targetResources)
        {
            deck = targetDeck;
            resources = targetResources;
        }

        private void OnEnable() => SubscribeToGrid();
        private void OnDisable() => UnsubscribeFromGrid();
        private void OnDestroy() => UnsubscribeFromGrid();

        private void SubscribeToGrid()
        {
            if (grid != null) grid.CellClicked += OnCellClicked;
        }

        private void UnsubscribeFromGrid()
        {
            if (grid != null) grid.CellClicked -= OnCellClicked;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.cKey.wasPressedThisFrame)
            {
                cardMode = !cardMode;
                return;
            }

            if (cardMode)
            {
                if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame) selectedCardIndex = 0;
                else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame) selectedCardIndex = 1;
                else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame) selectedCardIndex = 2;
                else if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame) selectedCardIndex = 3;
                else if (keyboard.digit5Key.wasPressedThisFrame || keyboard.numpad5Key.wasPressedThisFrame) selectedCardIndex = 4;
                return;
            }

            if (WasPressed(keyboard.digit1Key, keyboard.numpad1Key)) mode = BuildMode.Road;
            else if (WasPressed(keyboard.digit2Key, keyboard.numpad2Key)) mode = BuildMode.Forest;
            else if (WasPressed(keyboard.digit3Key, keyboard.numpad3Key)) mode = BuildMode.Rock;
            else if (WasPressed(keyboard.digit4Key, keyboard.numpad4Key)) mode = BuildMode.Tower;
            else if (WasPressed(keyboard.digit5Key, keyboard.numpad5Key)) mode = BuildMode.Erase;
        }

        private static bool WasPressed(UnityEngine.InputSystem.Controls.KeyControl topRow,
            UnityEngine.InputSystem.Controls.KeyControl numpad) =>
            topRow.wasPressedThisFrame || numpad.wasPressedThisFrame;

        private void OnCellClicked(GridCell cell)
        {
            if (cell == null || grid == null) return;
            Vector2Int position = cell.Coordinates;

            if (cardMode)
            {
                if (deck != null && resources != null)
                    deck.Play(selectedCardIndex, position, grid, roadBuilder, resources);
                return;
            }

            switch (mode)
            {
                case BuildMode.Road: roadBuilder?.TryExtend(position); break;
                case BuildMode.Forest: grid.TryPlace(position, TileKind.Forest); break;
                case BuildMode.Rock: grid.TryPlace(position, TileKind.Rock); break;
                case BuildMode.Tower:
                    if (resources == null || resources.Wallet == null || resources.Wallet.SpendGold(grid.TowerBuildCost))
                    {
                        if (!grid.TryPlace(position, TileKind.Tower) && resources != null && resources.Wallet != null)
                            resources.Wallet.AddGold(grid.TowerBuildCost);
                    }
                    break;
                case BuildMode.Erase: grid.Remove(position); break;
            }
        }
    }
}
