#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoLoop.Editor
{
    /// <summary>
    /// Repairs missing and non-URP materials on renderers in the active scene.
    /// Imported model assets are never modified; replacement materials are stored as project assets.
    /// </summary>
    public static class URPMaterialRepair
    {
        private const string OutputFolder = "Assets/ChronoLoop/Art/Materials/URP";
        private static readonly Dictionary<string, Material> FallbackCache = new Dictionary<string, Material>();

        [MenuItem("Chrono-Loop/Repair Magenta Materials (URP)")]
        public static void RepairOpenScene()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                EditorUtility.DisplayDialog(
                    "URP/Lit shader not found",
                    "Universal Render Pipeline/Lit is unavailable. Install Universal RP and assign a URP Render Pipeline Asset in Project Settings > Graphics and Quality, then retry.",
                    "OK");
                return;
            }

            EnsureFolder(OutputFolder);
            FallbackCache.Clear();

            Renderer[] renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            int converted = 0;
            int assignedMissing = 0;
            int unchanged = 0;

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null)
                    continue;

                Material[] materials = renderer.sharedMaterials;
                if (materials == null || materials.Length == 0)
                {
                    unchanged++;
                    continue;
                }

                bool rendererChanged = false;
                for (int i = 0; i < materials.Length; i++)
                {
                    Material source = materials[i];
                    if (source == null)
                    {
                        materials[i] = GetFallbackMaterial(renderer.name, urpLit);
                        assignedMissing++;
                        rendererChanged = true;
                    }
                    else if (source.shader != urpLit)
                    {
                        materials[i] = CreateURPMaterial(source, urpLit, renderer.name, i);
                        converted++;
                        rendererChanged = true;
                    }
                    else
                    {
                        unchanged++;
                    }
                }

                if (rendererChanged)
                {
                    Undo.RecordObject(renderer, "Repair URP materials");
                    renderer.sharedMaterials = materials;
                    EditorUtility.SetDirty(renderer);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid() && activeScene.isLoaded)
                EditorSceneManager.MarkSceneDirty(activeScene);

            EditorUtility.DisplayDialog(
                "URP material repair complete",
                $"Converted incompatible materials: {converted}\nAssigned missing materials: {assignedMissing}\nAlready compatible/empty renderers: {unchanged}\n\nFallback materials are in {OutputFolder}. Review the scene and save it with Ctrl+S.",
                "OK");
        }

        private static Material GetFallbackMaterial(string rendererName, Shader shader)
        {
            string key = GetMaterialCategory(rendererName);
            if (FallbackCache.TryGetValue(key, out Material cached) && cached != null)
                return cached;

            string assetPath = OutputFolder + "/Fallback_" + key + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (material == null)
            {
                material = new Material(shader) { name = "Fallback_" + key };
                material.color = GetCategoryColor(key);
                AssetDatabase.CreateAsset(material, assetPath);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
            }

            FallbackCache[key] = material;
            return material;
        }

        private static string GetMaterialCategory(string objectName)
        {
            string n = objectName.ToLowerInvariant();
            if (n.Contains("grass") || n.Contains("tuft") || n.Contains("forest") || n.Contains("pine") || n.Contains("tree")) return "Vegetation";
            if (n.Contains("dirt") || n.Contains("soil") || n.Contains("ground")) return "Dirt";
            if (n.Contains("road") || n.Contains("cobble") || n.Contains("stone_tile")) return "Road";
            if (n.Contains("rock") || n.Contains("stone") || n.Contains("mountain")) return "Rock";
            if (n.Contains("citadel") || n.Contains("castle")) return "Citadel";
            if (n.Contains("tower") || n.Contains("archer")) return "Tower";
            if (n.Contains("goblin") || n.Contains("enemy")) return "Enemy";
            if (n.Contains("knight") || n.Contains("hero")) return "Hero";
            return "Default";
        }

        private static Color GetCategoryColor(string category)
        {
            switch (category)
            {
                case "Vegetation": return new Color(0.24f, 0.43f, 0.20f);
                case "Dirt": return new Color(0.38f, 0.25f, 0.15f);
                case "Road": return new Color(0.36f, 0.36f, 0.34f);
                case "Rock": return new Color(0.42f, 0.43f, 0.45f);
                case "Citadel": return new Color(0.48f, 0.43f, 0.36f);
                case "Tower": return new Color(0.46f, 0.34f, 0.22f);
                case "Enemy": return new Color(0.42f, 0.18f, 0.16f);
                case "Hero": return new Color(0.62f, 0.62f, 0.56f);
                default: return new Color(0.65f, 0.65f, 0.65f);
            }
        }

        private static Material CreateURPMaterial(Material source, Shader shader, string rendererName, int slot)
        {
            Material result = new Material(shader)
            {
                name = MakeSafeName(rendererName + "_" + source.name + "_URP")
            };

            CopyTexture(source, result, "_BaseMap", "_BaseMap", "_MainTex", "_BaseColorTexture", "_BaseColorMap");
            CopyColor(source, result, "_BaseColor", "_BaseColor", "_Color", "_BaseColorFactor");
            CopyFloat(source, result, "_Metallic", "_Metallic");
            CopyFloat(source, result, "_Smoothness", "_Smoothness", "_Glossiness");
            CopyTexture(source, result, "_BumpMap", "_BumpMap", "_NormalTexture");
            CopyTexture(source, result, "_EmissionMap", "_EmissionMap", "_EmissiveTexture");

            string path = AssetDatabase.GenerateUniqueAssetPath(
                OutputFolder + "/" + MakeSafeName(rendererName + "_" + source.name + "_slot" + slot + ".mat"));
            AssetDatabase.CreateAsset(result, path);
            return result;
        }

        private static void CopyTexture(Material source, Material target, string targetProperty, params string[] candidates)
        {
            if (!target.HasProperty(targetProperty))
                return;
            foreach (string candidate in candidates)
            {
                if (!source.HasProperty(candidate))
                    continue;
                Texture texture = source.GetTexture(candidate);
                if (texture == null)
                    continue;
                target.SetTexture(targetProperty, texture);
                target.SetTextureScale(targetProperty, source.GetTextureScale(candidate));
                target.SetTextureOffset(targetProperty, source.GetTextureOffset(candidate));
                return;
            }
        }

        private static void CopyColor(Material source, Material target, string targetProperty, params string[] candidates)
        {
            if (!target.HasProperty(targetProperty))
                return;
            foreach (string candidate in candidates)
                if (source.HasProperty(candidate))
                {
                    target.SetColor(targetProperty, source.GetColor(candidate));
                    return;
                }
        }

        private static void CopyFloat(Material source, Material target, string targetProperty, params string[] candidates)
        {
            if (!target.HasProperty(targetProperty))
                return;
            foreach (string candidate in candidates)
                if (source.HasProperty(candidate))
                {
                    target.SetFloat(targetProperty, source.GetFloat(candidate));
                    return;
                }
        }

        private static void EnsureFolder(string folder)
        {
            string current = "Assets";
            foreach (string part in folder.Substring("Assets/".Length).Split('/'))
            {
                string next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }

        private static string MakeSafeName(string value)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
                value = value.Replace(invalid, '_');
            return value.Replace('/', '_').Replace('\\\\', '_');
        }
    }
}
#endif
