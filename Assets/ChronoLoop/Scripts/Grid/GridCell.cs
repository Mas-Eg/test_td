using UnityEngine;

namespace ChronoLoop
{
    /// <summary>
    /// Runtime cell with a guaranteed full-size ground slab and an independent
    /// gameplay/decorative overlay. Ground geometry is procedural so imported GLB
    /// bounds can never collapse a tile into a thin strip.
    /// </summary>
    public sealed class GridCell : MonoBehaviour
    {
        private const string GroundObjectName = "GroundSurface";
        private const string ContentObjectName = "CellContent";
        private const float TileTop = 0.025f;
        private const float TileBottom = -0.075f;

        private GameObject groundSurface;
        private static Mesh sharedTileMesh;
        private GameObject roadSurface;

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
            CreateGroundSurface(ground, kind.ToString(), 0f);

            BoxCollider cellCollider = GetComponent<BoxCollider>();
            if (cellCollider == null)
                cellCollider = gameObject.AddComponent<BoxCollider>();

            float size = Grid != null ? Grid.CellSize : 1f;
            cellCollider.size = new Vector3(size, size * 0.2f, size);
            cellCollider.center = new Vector3(0f, 0f, 0f);
        }

        public bool TrySet(TileKind kind, GameObject visual)
        {
            if (kind == TileKind.Grass || kind == TileKind.Spawn || kind == TileKind.Citadel)
                return false;
            if (Kind != TileKind.Grass && Kind != TileKind.Road)
                return false;

            DestroyContent();

            if (kind == TileKind.Road || kind == TileKind.Swamp)
            {
                string role = kind == TileKind.Road ? "Road" : "Dirt";
                roadSurface = CreateGroundSurface(visual, role, 0.035f, ContentObjectName);
                Content = roadSurface;
            }
            else if (visual != null)
            {
                GameObject instance = InstantiateFittedVisual(visual, transform, kind);
                if (instance != null)
                {
                    instance.name = ContentObjectName + "_" + kind;
                    Content = instance;
                }
            }

            Kind = kind;
            return true;
        }

        public void SetKind(TileKind kind) => Kind = kind;

        public void SetGroundVisual(GameObject ground)
        {
            DestroyGroundSurface();
            CreateGroundSurface(ground, ground != null ? ground.name : "Grass", 0f);
        }

        public void ClearToGrass(GameObject grassVisual)
        {
            if (Kind == TileKind.Citadel || Kind == TileKind.Spawn)
                return;

            DestroyContent();
            // The grass base surface remains underneath all overlays.
            // Removing the overlay restores it without rebuilding geometry.
            Kind = TileKind.Grass;
        }

        private GameObject CreateGroundSurface(GameObject source, string materialRole, float yOffset,
            string objectName = GroundObjectName)
        {
            GameObject surface = new GameObject(objectName);
            surface.transform.SetParent(transform, false);
            surface.transform.localPosition = new Vector3(0f, yOffset, 0f);
            float size = Grid != null ? Grid.CellSize : 1f;
            surface.transform.localScale = new Vector3(size, 1f, size);

            MeshFilter filter = surface.AddComponent<MeshFilter>();
            filter.sharedMesh = CreateTileMesh();
            if (objectName == GroundObjectName)
                groundSurface = surface;
            MeshRenderer renderer = surface.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = ModelMaterialBinder.GetMaterialForRole(materialRole);

            if (renderer.sharedMaterial == null && source != null)
            {
                Renderer sourceRenderer = source.GetComponentInChildren<Renderer>(true);
                if (sourceRenderer != null)
                    renderer.sharedMaterial = sourceRenderer.sharedMaterial;
            }

            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            return surface;
        }

        private static Mesh CreateTileMesh()
        {
            if (sharedTileMesh != null)
                return sharedTileMesh;

            Mesh mesh = new Mesh { name = "ChronoLoop_FullCellTile" };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, TileTop, -0.5f),
                new Vector3( 0.5f, TileTop, -0.5f),
                new Vector3( 0.5f, TileTop,  0.5f),
                new Vector3(-0.5f, TileTop,  0.5f),
                new Vector3(-0.5f, TileBottom, -0.5f),
                new Vector3( 0.5f, TileBottom, -0.5f),
                new Vector3( 0.5f, TileBottom,  0.5f),
                new Vector3(-0.5f, TileBottom,  0.5f)
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(1f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(1f, 1f), new Vector2(0f, 1f)
            };
            mesh.triangles = new[]
            {
                // Top face
                0, 2, 1, 0, 3, 2,
                // Bottom face
                4, 5, 6, 4, 6, 7,
                // Four sides
                0, 1, 5, 0, 5, 4,
                1, 2, 6, 1, 6, 5,
                2, 3, 7, 2, 7, 6,
                3, 0, 4, 3, 4, 7
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            sharedTileMesh = mesh;
            return sharedTileMesh;
        }

        private void DestroyGroundSurface()
        {
            if (groundSurface == null)
            {
                Transform existing = transform.Find(GroundObjectName);
                if (existing != null)
                    groundSurface = existing.gameObject;
            }

            if (groundSurface != null)
            {
                if (Application.isPlaying) Destroy(groundSurface);
                else DestroyImmediate(groundSurface);
            }

            groundSurface = null;
        }

        private void DestroyContent()
        {
            if (Content == null)
                return;

            if (Application.isPlaying) Destroy(Content);
            else DestroyImmediate(Content);

            Content = null;
            roadSurface = null;
        }

        /// <summary>
        /// Fits scenery to a predictable cell footprint and grounds its lowest
        /// renderer bound. The Citadel is deliberately treated as a 3D structure,
        /// never flattened like a ground tile.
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
            {
                ModelMaterialBinder.Apply(instance, kind.ToString());
                return instance;
            }

            Bounds initialBounds = GetCombinedBounds(renderers);
            float cellSize = parent.GetComponent<GridCell>()?.Grid != null
                ? parent.GetComponent<GridCell>().Grid.CellSize
                : 1f;

            bool isGroundOverlay = kind == TileKind.Road || kind == TileKind.Swamp;
            float horizontalSize = Mathf.Max(initialBounds.size.x, initialBounds.size.z, 0.001f);
            float targetFootprint = cellSize * GetFootprintFactor(kind);
            float horizontalScale = targetFootprint / horizontalSize;

            if (isGroundOverlay)
            {
                float sourceHeight = Mathf.Max(initialBounds.size.y, 0.001f);
                float targetThickness = cellSize * 0.08f;
                instance.transform.localScale = new Vector3(
                    horizontalScale, targetThickness / sourceHeight, horizontalScale);
            }
            else
            {
                float maxHeight = cellSize * GetMaximumHeight(kind);
                float verticalScale = initialBounds.size.y > 0.001f
                    ? maxHeight / initialBounds.size.y
                    : horizontalScale;
                instance.transform.localScale = Vector3.one * Mathf.Min(horizontalScale, verticalScale);
            }

            Bounds fittedBounds = GetCombinedBounds(renderers);
            Vector3 centerLocal = parent.InverseTransformPoint(fittedBounds.center);
            Vector3 bottomLocal = parent.InverseTransformPoint(
                new Vector3(fittedBounds.center.x, fittedBounds.min.y, fittedBounds.center.z));

            instance.transform.localPosition -= new Vector3(
                centerLocal.x, bottomLocal.y, centerLocal.z);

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