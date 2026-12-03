using UnityEngine;

namespace ChronoLoop
{
    public sealed class GridCell : MonoBehaviour
    {
        public Vector2Int Coordinates { get; private set; }
        public TileKind Kind { get; private set; }
        public bool IsOccupied => Kind != TileKind.Grass;
        public GameObject Content { get; private set; }
        public GridSystem Grid { get; private set; }

        public void Initialize(GridSystem grid, Vector2Int coordinates, GameObject ground, TileKind kind)
        {
            Grid = grid;
            Coordinates = coordinates;
            Kind = kind;
            if (ground != null)
            {
                Content = Instantiate(ground, transform);
                Content.transform.localPosition = Vector3.zero;
                Content.transform.localRotation = Quaternion.identity;
            }

            BoxCollider cellCollider = GetComponent<BoxCollider>();
            if (cellCollider == null)
                cellCollider = gameObject.AddComponent<BoxCollider>();

            cellCollider.size = new Vector3(0.96f, 0.3f, 0.96f);
            cellCollider.center = new Vector3(0f, 0.05f, 0f);
        }

        public bool TrySet(TileKind kind, GameObject visual)
        {
            if (kind == TileKind.Grass || kind == TileKind.Spawn || kind == TileKind.Citadel)
                return false;
            if (Kind != TileKind.Grass && Kind != TileKind.Road)
                return false;

            DestroyContent();
            Content = visual != null ? Instantiate(visual, transform) : null;
            ResetContentTransform();
            Kind = kind;
            return true;
        }

        public void SetKind(TileKind kind) => Kind = kind;

        public void SetGroundVisual(GameObject ground)
        {
            DestroyContent();
            Content = ground != null ? Instantiate(ground, transform) : null;
            ResetContentTransform();
        }

        public void ClearToGrass(GameObject grassVisual)
        {
            if (Kind == TileKind.Citadel || Kind == TileKind.Spawn)
                return;

            DestroyContent();
            Content = grassVisual != null ? Instantiate(grassVisual, transform) : null;
            ResetContentTransform();
            Kind = TileKind.Grass;
        }

        private void DestroyContent()
        {
            if (Content == null)
                return;

            // Destroy is deferred and invalid in Edit Mode. Scene generation and tile
            // replacement also run outside Play Mode, where DestroyImmediate is required.
            if (Application.isPlaying)
                Destroy(Content);
            else
                DestroyImmediate(Content);

            Content = null;
        }

        private void ResetContentTransform()
        {
            if (Content == null)
                return;

            Content.transform.localPosition = Vector3.zero;
            Content.transform.localRotation = Quaternion.identity;
        }

        private void OnMouseDown()
        {
            if (Grid != null)
                Grid.HandleCellClicked(this);
        }
    }
}
