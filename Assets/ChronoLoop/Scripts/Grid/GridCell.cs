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
                Content = InstantiateFittedVisual(ground, transform, kind);

            BoxCollider cellCollider = GetComponent<BoxCollider>();
            if (cellCollider == null)
                cellCollider = gameObject.AddComponent<BoxCollider>();

            float size = Grid != null ? Grid.CellSize : 1f;
            cellCollider.size = new Vector3(size * 0.96f, size * 0.3f, size * 0.96f);
            cellCollider.center = new Vector3(0f, size * 0.05f, 0f);
        }

        public bool TrySet(TileKind kind, GameObject visual)
        {
            if (kind == TileKind.Grass || kind == TileKind.Spawn || kind == TileKind.Citadel)
                return false;
            if (Kind != TileKind.Grass && Kind != TileKind.Road)
                return false;

            DestroyContent();
            if (visual != null)
                Content = InstantiateFittedVisual(visual, transform, kind);

            Kind = kind;
            return true;
        }

        public void SetKind(TileKind kind) => Kind = kind;

        public void SetGroundVisual(GameObject ground)
        {
            DestroyContent();
            if (ground != null)
                Content = InstantiateFittedVisual(ground, transform, TileKind.Grass);
        }

        public void ClearToGrass(GameObject grassVisual)
        {
            if (Kind == TileKind.Citadel || Kind == TileKind.Spawn)
                return;

            DestroyContent();
            if (grassVisual != null)
                Content = InstantiateFittedVisual(grassVisual, transform, TileKind.Grass);

            Kind = TileKind.Grass;
        }

        private void DestroyContent()
        {
            if (Content == null)
                return;

            if (Application.isPlaying)
                Destroy(Content);
            else
                DestroyImmediate(Content);

            Content = null;
        }

        /// <summary>
        /// Instantiates a model, normalizes its footprint to the cell and rests its
        /// lowest point on the cell plane. Ground/road models are flattened into
        /// shallow slabs so imported GLB side geometry cannot create tall fences.
        /// </summary>
        public static GameObject InstantiateFittedVisual(GameObject prefab, Transform parent, TileKind kind)
        {
            if (prefab == null || parent == null)
                return null;

            GameObject instance = Instantiate(prefab, parent, false);
            instance.name = prefab.name;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;

            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return instance;

            Bounds bounds = GetCombinedBounds(renderers);
            float cellSize = parent.GetComponent<GridCell>()?.Grid != null
                ? parent.GetComponent<GridCell>().Grid.CellSize
                : 1f;

            bool isGround = kind == TileKind.Grass || kind == TileKind.Spawn ||
                            kind == TileKind.Citadel || kind == TileKind.Road ||
                            kind == TileKind.Swamp;

            float horizontalSize = Mathf.Max(bounds.size.x, bounds.size.z, 0.001f);
            float footprint = cellSize * GetFootprintFactor(kind);
            float horizontalScale = footprint / horizontalSize;

            if (isGround)
            {
                float sourceHeight = Mathf.Max(bounds.size.y, 0.001f);
                float targetThickness = cellSize * 0.12f;
                instance.transform.localScale = new Vector3(
                    horizontalScale,
                    targetThickness / sourceHeight,
                    horizontalScale);
            }
            else
            {
                float maxHeight = cellSize * GetMaximumHeight(kind);
                float verticalScale = bounds.size.y > 0.001f
                    ? maxHeight / bounds.size.y
                    : horizontalScale;
                float uniformScale = Mathf.Min(horizontalScale, verticalScale);
                instance.transform.localScale = Vector3.one * uniformScale;
            }

            bounds = GetCombinedBounds(renderers);
            Vector3 centerLocal = parent.InverseTransformPoint(bounds.center);
            Vector3 bottomLocal = parent.InverseTransformPoint(
                new Vector3(bounds.center.x, bounds.min.y, bounds.center.z));

            instance.transform.localPosition -= new Vector3(
                centerLocal.x,
                bottomLocal.y,
                centerLocal.z);

            ModelMaterialBinder.Apply(instance, kind.ToString());
            return instance;
        }

        private static Bounds GetCombinedBounds(Renderer[] renderers)
        {
            Bounds result = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                result.Encapsulate(renderers[i].bounds);
            return result;
        }

        private static float GetFootprintFactor(TileKind kind)
        {
            switch (kind)
            {
                case TileKind.Citadel: return 1.45f;
                case TileKind.Forest: return 0.78f;
                case TileKind.Rock:
                case TileKind.Mountain:
                case TileKind.Crystal: return 0.68f;
                case TileKind.Tower: return 0.82f;
                default: return 0.94f;
            }
        }

        private static float GetMaximumHeight(TileKind kind)
        {
            switch (kind)
            {
                case TileKind.Citadel: return 3.2f;
                case TileKind.Forest: return 1.9f;
                case TileKind.Tower: return 1.8f;
                case TileKind.Rock:
                case TileKind.Mountain:
                case TileKind.Crystal: return 0.9f;
                default: return 1.0f;
            }
        }

        private void OnMouseDown()
        {
            if (Grid != null)
                Grid.HandleCellClicked(this);
        }
    }
}