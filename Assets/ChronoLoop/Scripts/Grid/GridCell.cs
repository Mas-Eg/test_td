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
                ModelMaterialBinder.Apply(Content, kind.ToString());
            }
            var collider = GetComponent<BoxCollider>();
            if (collider == null) collider = gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(0.96f, 0.3f, 0.96f);
            collider.center = new Vector3(0f, 0.05f, 0f);
        }

        public bool TrySet(TileKind kind, GameObject visual)
        {
            if (kind == TileKind.Grass || kind == TileKind.Spawn || kind == TileKind.Citadel) return false;
            if (Kind != TileKind.Grass && Kind != TileKind.Road) return false;
            if (Content != null) Destroy(Content);
            Content = visual != null ? Instantiate(visual, transform) : null;
            if (Content != null)
            {
                Content.transform.localPosition = Vector3.zero;
                Content.transform.localRotation = Quaternion.identity;
                ModelMaterialBinder.Apply(Content, kind.ToString());
            }
            Kind = kind;
            return true;
        }

        public void SetKind(TileKind kind) => Kind = kind;

        public void SetGroundVisual(GameObject ground)
        {
            if (Content != null) Destroy(Content);
            Content = ground != null ? Instantiate(ground, transform) : null;
            if (Content != null)
            {
                Content.transform.localPosition = Vector3.zero;
                Content.transform.localRotation = Quaternion.identity;
                ModelMaterialBinder.Apply(Content, ground.name);
            }
        }

        public void ClearToGrass(GameObject grassVisual)
        {
            if (Kind == TileKind.Citadel || Kind == TileKind.Spawn) return;
            if (Content != null) Destroy(Content);
            Content = grassVisual != null ? Instantiate(grassVisual, transform) : null;
            if (Content != null)
            {
                Content.transform.localPosition = Vector3.zero;
                ModelMaterialBinder.Apply(Content, "Grass");
            }
            Kind = TileKind.Grass;
        }

        private void OnMouseDown()
        {
            if (Grid != null) Grid.HandleCellClicked(this);
        }
    }
}
