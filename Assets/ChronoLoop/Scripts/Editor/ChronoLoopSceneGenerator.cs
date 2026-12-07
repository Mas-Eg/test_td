#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoLoop.Editor
{
    public static class ChronoLoopSceneGenerator
    {
        private const string ModelFolder = "Assets/ChronoLoop/Art/Models";
        [MenuItem("Chrono-Loop/Generate Grid-Road-Synergy Scene")]
        public static void Generate()
        {
            GameObject FindModel(string name)
            {
                string[] ids = AssetDatabase.FindAssets(name + " t:Model", new[] { ModelFolder });
                if (ids.Length == 0) ids = AssetDatabase.FindAssets(name, new[] { ModelFolder });
                foreach (string id in ids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(id);
                    var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (model != null) return model;
                }
                return null;
            }

            var grass = FindModel("01_Grass_Tile");
            var dirt = FindModel("02_Dirt_Tile");
            var road = FindModel("03_Cobblestone_Road_Tile");
            var tree = FindModel("04_Pine_Tree");
            var rock = FindModel("05_Rock");
            var tower = FindModel("06_Archer_Tower");
            var citadel = FindModel("07_Citadel");
            var hero = FindModel("08_Knight_Hero");
            var goblin = FindModel("09_Goblin_Enemy");
            if (new[] { grass, dirt, road, tree, rock, tower, citadel }.Any(x => x == null))
            {
                EditorUtility.DisplayDialog("Models not found", "Import the GLB models into Assets/ChronoLoop/Art/Models first. Install glTFast or another GLB importer, then retry.", "OK");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var root = new GameObject("ChronoLoop_Runtime");
            var gridGo = new GameObject("GridSystem"); gridGo.transform.SetParent(root.transform);
            var grid = gridGo.AddComponent<GridSystem>();
            grid.Configure(12, 8, 1f, grass, dirt, road, tree, rock, tower, citadel);
            grid.BuildGrid();

            var roadGo = new GameObject("RoadBuilder"); roadGo.transform.SetParent(root.transform);
            var roadBuilder = roadGo.AddComponent<RoadBuilder>(); roadBuilder.Initialize(grid);
            var synergyGo = new GameObject("SynergySystem"); synergyGo.transform.SetParent(root.transform);
            var synergy = synergyGo.AddComponent<SynergySystem>(); synergy.Initialize(grid);
            var buildGo = new GameObject("BuildController"); buildGo.transform.SetParent(root.transform);
            var build = buildGo.AddComponent<BuildController>(); build.Initialize(grid, roadBuilder, synergy);

            if (hero != null) { var h = (GameObject)PrefabUtility.InstantiatePrefab(hero); h.name = "Knight_Hero_Showcase"; h.transform.position = new Vector3(2, 0, 1); }
            if (goblin != null) { var g = (GameObject)PrefabUtility.InstantiatePrefab(goblin); g.name = "Goblin_Showcase"; g.transform.position = new Vector3(3, 0, 1); }

            var camera = Camera.main;
            if (camera != null)
            {
                camera.transform.position = new Vector3(5.5f, 11f, -2.5f);
                camera.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
                camera.orthographic = true; camera.orthographicSize = 7.2f;
                camera.clearFlags = CameraClearFlags.SolidColor;
            }
            var light = Object.FindObjectOfType<Light>();
            if (light != null) { light.type = LightType.Directional; light.transform.rotation = Quaternion.Euler(50f, -30f, 0f); light.intensity = 1.25f; }

            string scenePath = "Assets/ChronoLoop/Scenes/ChronoLoop_GridRoadSynergy.unity";
            if (!AssetDatabase.IsValidFolder("Assets/ChronoLoop/Scenes")) AssetDatabase.CreateFolder("Assets/ChronoLoop", "Scenes");
            EditorSceneManager.SaveScene(scene, scenePath);
            Selection.activeGameObject = root;
            EditorUtility.DisplayDialog("Scene created", "Scene saved to " + scenePath + "\nControls: 1 Road, 2 Forest, 3 Rock, 4 Tower, 5 Erase. Click cells to build.", "OK");
        }
    }
}
#endif
