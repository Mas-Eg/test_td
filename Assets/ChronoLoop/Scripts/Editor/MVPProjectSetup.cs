using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ChronoLoop;
using ChronoLoop.Campaign;
using ChronoLoop.Data;
using ChronoLoop.Gameplay;
using ChronoLoop.Narrative;

namespace ChronoLoop.Editor
{
    /// <summary>Creates a deterministic, wired MVP test scene and its small set of data assets.</summary>
    public static class MVPProjectSetup
    {
        private const string Root = "Assets/ChronoLoop";
        private const string Models = Root + "/Art/Models";
        private const string Data = Root + "/Data";
        private const string ScenePath = Root + "/Scenes/ChronoLoop_MVP.unity";

        [MenuItem("Chrono-Loop/Build MVP Test Scene")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("Chrono-Loop MVP", "Stop Play Mode before rebuilding the scene.", "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (!URPMaterialRepair.EnsureMaterialAssets())
                return;

            GameObject grass = FindModel("01_Grass_Tile");
            GameObject dirt = FindModel("02_Dirt_Tile");
            GameObject road = FindModel("03_Cobblestone_Road_Tile");
            GameObject tree = FindModel("04_Pine_Tree");
            GameObject rock = FindModel("05_Rock");
            GameObject towerVisual = FindModel("06_Archer_Tower");
            GameObject citadelVisual = FindModel("07_Citadel");
            GameObject goblinVisual = FindModel("09_Goblin_Enemy");

            if (grass == null || dirt == null || road == null || tree == null ||
                rock == null || towerVisual == null || citadelVisual == null || goblinVisual == null)
            {
                EditorUtility.DisplayDialog("Chrono-Loop MVP",
                    "Import the nine GLB models into Assets/ChronoLoop/Art/Models using glTFast or another compatible importer, then run this command again.",
                    "OK");
                return;
            }

            EnsureFolder(Root + "/Data");
            EnsureFolder(Data + "/Cards");
            EnsureFolder(Data + "/Towers");
            EnsureFolder(Data + "/Enemies");
            EnsureFolder(Data + "/Waves");
            EnsureFolder(Data + "/Narrative");
            EnsureFolder(Data + "/Campaign");
            EnsureFolder(Data + "/Citadel");
            EnsureFolder(Data + "/_LegacyBackups");
            EnsureFolder(Root + "/Prefabs");
            EnsureFolder(Root + "/Scenes");

            TileDataSO roadCard = CreateTile("Card_Road", "Road Fragment", TileType.Road, 1, road);
            TileDataSO forestCard = CreateTile("Card_Forest", "Age of Bloom", TileType.Forest, 2, tree);
            TileDataSO mountainCard = CreateTile("Card_Mountain", "Ancient Ridge", TileType.Mountain, 2, rock);
            TileDataSO swampCard = CreateTile("Card_Swamp", "Rotfen", TileType.Swamp, 2, dirt);
            TileDataSO crystalCard = CreateTile("Card_Crystal", "Time Crystal", TileType.Crystal, 3, rock);

            TowerDataSO towerData = CreateTowerData();
            towerData.prefab = towerVisual;
            EditorUtility.SetDirty(towerData);

            EnemyDataSO enemyData = CreateEnemyData(goblinVisual);
            WaveConfigSO wave = CreateWave(enemyData);
            List<TileDataSO> deckCards = new List<TileDataSO>();
            for (int i = 0; i < 11; i++) deckCards.Add(roadCard);
            deckCards.Add(forestCard);
            deckCards.Add(mountainCard);
            deckCards.Add(swampCard);
            deckCards.Add(crystalCard);

            GameObject scenePrefab = CreateEnemyPrefab(goblinVisual);
            enemyData.prefab = scenePrefab;
            EditorUtility.SetDirty(enemyData);
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject root = new GameObject("ChronoLoop_MVP_Runtime");

            GameObject gridObject = Child(root, "GridSystem");
            GridSystem grid = gridObject.AddComponent<GridSystem>();
            grid.Configure(12, 8, 1f, grass, dirt, road, tree, rock, towerVisual, citadelVisual);
            grid.ConfigureTowerDefinition(towerData);

            GameObject roadObject = Child(root, "RoadBuilder");
            RoadBuilder roads = roadObject.AddComponent<RoadBuilder>();
            roads.Initialize(grid);

            GameObject synergyObject = Child(root, "SynergySystem");
            SynergySystem synergy = synergyObject.AddComponent<SynergySystem>();
            synergy.Initialize(grid);

            GameObject resourceObject = Child(root, "ResourceManager");
            ResourceManager resources = resourceObject.AddComponent<ResourceManager>();

            GameObject deckObject = Child(root, "DeckController");
            DeckController deck = deckObject.AddComponent<DeckController>();
            SetObject(deck, "startingDeck", deckCards);

            GameObject buildObject = Child(root, "BuildController");
            BuildController build = buildObject.AddComponent<BuildController>();
            build.Initialize(grid, roads, synergy);
            build.ConfigureCards(deck, resources);

            GameObject citadelObject = Child(root, "Citadel_Runtime");
            citadelObject.transform.position = grid.CellToWorld(grid.CitadelCell);
            CitadelHealth citadel = citadelObject.AddComponent<CitadelHealth>();

            GameObject timeObject = Child(root, "TimeLoopManager");
            TimeLoopManager timeLoop = timeObject.AddComponent<TimeLoopManager>();

            GameObject waveObject = Child(root, "WaveDirector");
            WaveDirector waves = waveObject.AddComponent<WaveDirector>();
            SetObject(waves, "waves", new List<WaveConfigSO> { wave });
            SetObject(waves, "grid", grid);
            SetObject(waves, "roadBuilder", roads);
            SetObject(waves, "citadel", citadel);
            SetObject(waves, "resources", resources);

            GameObject sessionObject = Child(root, "RunSessionController");
            RunSessionController session = sessionObject.AddComponent<RunSessionController>();
            SetObject(session, "timeLoop", timeLoop);
            SetObject(session, "waveDirector", waves);
            SetObject(session, "citadelHealth", citadel);
            SetObject(session, "roads", roads);
            SetObject(session, "grid", grid);
            SetObject(session, "synergy", synergy);
            SetObject(session, "resources", resources);
            SetObject(session, "deck", deck);

            GameObject narrativeObject = Child(root, "NarrativeManager");
            NarrativeManager narrative = narrativeObject.AddComponent<NarrativeManager>();
            NarrativeEventDefinition elianaEvent = CreateElianaEvent();
            SetObject(narrative, "events", new List<NarrativeEventDefinition> { elianaEvent });

            GameObject campaignObject = Child(root, "CampaignManager");
            CampaignManager campaign = campaignObject.AddComponent<CampaignManager>();
            ChapterDefinition[] chapters = CreateChapters();
            EndingDefinition[] endings = CreateEndings();
            SetObject(campaign, "chapters", new List<ChapterDefinition>(chapters));
            SetObject(campaign, "endings", new List<EndingDefinition>(endings));

            GameObject citadelManagerObject = Child(root, "CitadelManager");
            CitadelManager citadelManager = citadelManagerObject.AddComponent<CitadelManager>();
            SetObject(citadelManager, "buildings", new List<CitadelBuildingDefinition>(CreateCitadelBuildings()));

            GameObject hudObject = Child(root, "MVPDebugHUD");
            hudObject.AddComponent<MVPDebugHUD>();

            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            ConfigureIsometricCamera(camera, grid);

            if (camera.GetComponent<AudioListener>() == null)
                camera.gameObject.AddComponent<AudioListener>();

            Light light = Object.FindFirstObjectByType<Light>();
            if (light != null)
            {
                light.type = LightType.Directional;
                light.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
                light.intensity = 1.2f;
                DayNightCycle dayNight = light.gameObject.AddComponent<DayNightCycle>();
                SetObject(dayNight, "directionalLight", light);
            }
            Child(root, "GameSpeed").AddComponent<GameSpeed>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new System.InvalidOperationException("Could not save generated scene to " + ScenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = root;

            EditorUtility.DisplayDialog("Chrono-Loop MVP ready",
                "Created " + ScenePath + "\n\nControls:\n1-5: select build mode\nC: toggle card mode\n1-5 in card mode: select hand card\nClick cells to place/build.\n\nBuild a continuous road from the left spawn to the Citadel before the first wave starts. Press R after a run ends to begin the next time loop.",
                "OK");
        }

        /// <summary>
        /// Fits the orthographic camera to the projected board bounds, including
        /// the full cell footprint. This avoids clipping at wide and tall Game views.
        /// </summary>
        private static void ConfigureIsometricCamera(Camera camera, GridSystem grid)
        {
            if (camera == null || grid == null)
                return;

            camera.transform.rotation = Quaternion.Euler(35.264f, 45f, 0f);
            camera.orthographic = true;

            Vector3 boardCenter = (
                grid.CellToWorld(new Vector2Int(0, 0)) +
                grid.CellToWorld(new Vector2Int(grid.Width - 1, 0)) +
                grid.CellToWorld(new Vector2Int(0, grid.Height - 1)) +
                grid.CellToWorld(new Vector2Int(grid.Width - 1, grid.Height - 1))) * 0.25f;

            float halfWidth = grid.Width * grid.CellSize * 0.5f;
            float halfDepth = grid.Height * grid.CellSize * 0.5f;
            Vector3 axisX = grid.transform.TransformVector(Vector3.right * halfWidth);
            Vector3 axisZ = grid.transform.TransformVector(Vector3.forward * halfDepth);

            float projectedHalfWidth = 0f;
            float projectedHalfHeight = 0f;
            Vector3[] corners =
            {
                boardCenter + axisX + axisZ,
                boardCenter + axisX - axisZ,
                boardCenter - axisX + axisZ,
                boardCenter - axisX - axisZ
            };

            Quaternion inverseRotation = Quaternion.Inverse(camera.transform.rotation);
            foreach (Vector3 corner in corners)
            {
                Vector3 local = inverseRotation * (corner - boardCenter);
                projectedHalfWidth = Mathf.Max(projectedHalfWidth, Mathf.Abs(local.x));
                projectedHalfHeight = Mathf.Max(projectedHalfHeight, Mathf.Abs(local.y));
            }

            camera.transform.position = boardCenter - camera.transform.forward * 30f;
            float aspect = camera.aspect > 0.1f ? camera.aspect : 16f / 9f;
            camera.orthographicSize = Mathf.Max(
                projectedHalfHeight,
                projectedHalfWidth / aspect) + grid.CellSize * 0.8f;

            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.065f, 0.09f);
        }

        private static GameObject FindModel(string name)
        {
            string[] ids = AssetDatabase.FindAssets(name + " t:Model", new[] { Models });
            if (ids.Length == 0) ids = AssetDatabase.FindAssets(name, new[] { Models });
            foreach (string id in ids)
            {
                string path = AssetDatabase.GUIDToAssetPath(id);
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset != null) return asset;
            }
            return null;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string name = System.IO.Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static GameObject Child(GameObject parent, string name)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(parent.transform, false);
            return child;
        }

        private static void SetObject(Object target, string property, Object value)
        {
            if (target == null)
                throw new System.ArgumentNullException(nameof(target));

            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty field = serialized.FindProperty(property);
            if (field == null || field.propertyType != SerializedPropertyType.ObjectReference)
                throw new System.InvalidOperationException(
                    "Serialized object reference field '" + property + "' was not found on " + target.GetType().Name);

            field.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void SetObject<T>(Object target, string property, List<T> values) where T : Object
        {
            if (target == null)
                throw new System.ArgumentNullException(nameof(target));
            if (values == null)
                throw new System.ArgumentNullException(nameof(values));

            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(property);
            if (array == null || !array.isArray)
                throw new System.InvalidOperationException(
                    "Serialized list field '" + property + "' was not found on " + target.GetType().Name);

            array.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            if (System.IO.File.Exists(path))
            {
                string backupFolder = Data + "/_LegacyBackups";
                EnsureFolder(backupFolder);
                // Keep the backup outside Unity's native .asset importer so obsolete
                // MonoScript GUIDs inside the backup cannot produce new missing-script warnings.
                string backupPath = AssetDatabase.GenerateUniqueAssetPath(
                    backupFolder + "/" + System.IO.Path.GetFileNameWithoutExtension(path) + "_legacy.asset.disabled");
                string error = AssetDatabase.MoveAsset(path, backupPath);
                if (!string.IsNullOrEmpty(error))
                    throw new System.InvalidOperationException(
                        "Could not preserve legacy generated asset '" + path + "': " + error);
                Debug.LogWarning("Moved incompatible generated asset to " + backupPath);
            }

            string folder = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            EnsureFolder(folder);
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static TileDataSO CreateTile(string file, string title, TileType type, int cost, GameObject visual)
        {
            string path = Data + "/Cards/" + file + ".asset";
            TileDataSO asset = GetOrCreateAsset<TileDataSO>(path);
            asset.id = file;
            asset.displayName = title;
            asset.type = type;
            asset.manaCost = cost;
            asset.visualPrefab = visual;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static TowerDataSO CreateTowerData()
        {
            string path = Data + "/Towers/ArcherTower.asset";
            TowerDataSO asset = GetOrCreateAsset<TowerDataSO>(path);
            asset.id = "tower_archer";
            asset.displayName = "Archer Tower";
            asset.attackType = AttackType.Physical;
            asset.buildCost = 40;
            asset.upgradeCost = 50;
            asset.damage = 8f;
            asset.attacksPerSecond = 1.2f;
            asset.range = 3.6f;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static EnemyDataSO CreateEnemyData(GameObject visual)
        {
            string path = Data + "/Enemies/AshenRaider.asset";
            EnemyDataSO asset = GetOrCreateAsset<EnemyDataSO>(path);
            asset.id = "enemy_ashen_raider";
            asset.displayName = "Ashen Raider";
            asset.hp = 28f;
            asset.speed = 1.25f;
            asset.physicalArmor = 1f;
            asset.magicalArmor = 0f;
            asset.goldReward = 8;
            asset.movement = MovementType.Ground;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static GameObject CreateEnemyPrefab(GameObject visual)
        {
            const string path = Root + "/Prefabs/AshenRaider.prefab";

            GameObject prefabRoot = new GameObject("AshenRaider");
            prefabRoot.AddComponent<EnemyController>();

            GameObject model = PrefabUtility.InstantiatePrefab(visual) as GameObject;
            if (model == null)
                model = Object.Instantiate(visual);

            model.name = visual.name;
            model.transform.SetParent(prefabRoot.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            ModelMaterialBinder.Apply(model, "Enemy");

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
            Object.DestroyImmediate(prefabRoot);

            if (saved == null)
                throw new System.InvalidOperationException("Could not create enemy prefab at " + path);

            return saved;
        }

        private static WaveConfigSO CreateWave(EnemyDataSO enemy)
        {
            string path = Data + "/Waves/Wave_01.asset";
            WaveConfigSO asset = GetOrCreateAsset<WaveConfigSO>(path);
            asset.wave = 1;
            asset.bossWave = false;
            asset.spawns = new List<WaveConfigSO.Spawn>
            {
                new WaveConfigSO.Spawn { enemy = enemy, count = 5, delay = 0.5f, interval = 1.2f, hpMultiplier = 1f }
            };
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static NarrativeEventDefinition CreateElianaEvent()
        {
            string path = Data + "/Narrative/Eliana_Remembers.asset";
            NarrativeEventDefinition asset = GetOrCreateAsset<NarrativeEventDefinition>(path);
            asset.eventId = "eliana_remembers_loop_2";
            asset.title = "Элиана помнит";
            asset.summary = "«Ты снова вернулся. На этот раз я помню больше, чем должна. Библиотека Цитадели хранит следы предыдущих итераций».";
            asset.triggerOnce = true;
            asset.conditions = new List<NarrativeCondition>
            {
                new NarrativeCondition { type = NarrativeConditionType.MinimumLoopCount, value = 2 }
            };
            asset.unlockLoreIds = new List<string> { "lore_the_citadel_remembers" };
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static ChapterDefinition[] CreateChapters()
        {
            string[] ids = { "chapter_last_bastion", "chapter_frozen_past", "chapter_machine_remembers", "chapter_beyond_time", "chapter_last_iteration" };
            string[] names = { "Последний бастион", "Замёрзшее прошлое", "Механизм, который помнит", "За пределами времени", "Последняя итерация" };
            ChapterDefinition[] result = new ChapterDefinition[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                string path = Data + "/Campaign/" + ids[i] + ".asset";
                ChapterDefinition asset = GetOrCreateAsset<ChapterDefinition>(path);
                asset.chapterId = ids[i];
                asset.displayName = names[i];
                asset.unlockedByDefault = i == 0;
                asset.minimumLoops = i == 0 ? 0 : i + 1;
                asset.minimumBossVictories = i == 0 ? 0 : i - 1;
                asset.requiredLoreIds = i >= 2 ? new List<string> { "lore_the_citadel_remembers" } : new List<string>();
                asset.requiredChapterIds = i >= 2 ? new List<string> { ids[i - 1] } : new List<string>();
                EditorUtility.SetDirty(asset);
                result[i] = asset;
            }
            return result;
        }

        private static EndingDefinition[] CreateEndings()
        {
            string[] ids = { "ending_new_dawn", "ending_eternal_cycle", "ending_end_of_time" };
            string[] names = { "Новый рассвет", "Вечный цикл", "Конец времени" };
            EndingDefinition[] result = new EndingDefinition[3];
            for (int i = 0; i < result.Length; i++)
            {
                string path = Data + "/Campaign/" + ids[i] + ".asset";
                EndingDefinition asset = GetOrCreateAsset<EndingDefinition>(path);
                asset.endingId = ids[i];
                asset.displayName = names[i];
                asset.minimumLoops = 5;
                asset.minimumBossVictories = i;
                asset.requiredLoreIds = new List<string> { "lore_the_citadel_remembers" };
                asset.requiredCompletedChapterIds = new List<string> { "chapter_last_iteration" };
                EditorUtility.SetDirty(asset);
                result[i] = asset;
            }
            return result;
        }

        private static CitadelBuildingDefinition[] CreateCitadelBuildings()
        {
            string[] ids = { "keeper_tower", "library", "workshop" };
            string[] names = { "Башня Хранителя", "Библиотека", "Мастерская" };
            CitadelBuildingDefinition[] result = new CitadelBuildingDefinition[3];
            for (int i = 0; i < result.Length; i++)
            {
                string path = Data + "/Citadel/" + ids[i] + ".asset";
                CitadelBuildingDefinition asset = GetOrCreateAsset<CitadelBuildingDefinition>(path);
                asset.buildingId = ids[i];
                asset.displayName = names[i];
                asset.maximumLevel = 3;
                asset.upgradeCosts = new List<int> { 2, 5 };
                asset.unlockCardIdsAtMaximumLevel = new List<string>();
                EditorUtility.SetDirty(asset);
                result[i] = asset;
            }
            return result;
        }
    }
}
