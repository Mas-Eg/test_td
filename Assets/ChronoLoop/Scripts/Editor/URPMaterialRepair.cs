#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoLoop.Editor
{
    /// <summary>
    /// Converts materials on renderers in the currently open scene to URP/Lit.
    /// This is a non-destructive scene repair: source/imported materials are not modified.
    /// </summary>
    public static class URPMaterialRepair
    {
        private const string OutputFolder = "Assets/ChronoLoop/Art/Materials/URP";

        [MenuItem("Chrono-Loop/Repair Magenta Materials (URP)")]
        public static void RepairOpenScene()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                EditorUtility.DisplayDialog(
                    "URP/Lit shader not found",
                    "The Universal Render Pipeline/Lit shader is unavailable. Install/enable the Universal RP package and assign a URP Render Pipeline Asset in Project Settings > Graphics (and Quality), then retry.",
                    "OK");
                return;
            }

            EnsureFolder(OutputFolder);

            Renderer[] renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            int converted = 0;
            int skipped = 0;

            try
            {
                AssetDatabase.StartAssetEditing();
                foreach (Renderer renderer in renderers)
                {
                    if (renderer == null)
                        continue;

                    Material[] materials = renderer.sharedMaterials;
                    bool rendererChanged = false;

                    for (int i = 0; i < materials.Length; i++)
                    {
                        Material source = materials[i];
                        if (source == null)
                        {
                            skipped++;
                            continue;
                        }

                        if (source.shader == urpLit)
                        {
                            skipped++;
                            continue;
                        }

                        Material replacement = CreateURPMaterial(source, urpLit, renderer.name, i);
                        materials[i] = replacement;
                        converted++;
                        rendererChanged = true;
                    }

                    if (rendererChanged)
                    {
                        Undo.RecordObject(renderer, "Repair URP materials");
                        renderer.sharedMaterials = materials;
                        EditorUtility.SetDirty(renderer);
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.SaveAssets();
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid() && activeScene.isLoaded)
                EditorSceneManager.MarkSceneDirty(activeScene);

            EditorUtility.DisplayDialog(
                "URP material repair complete",
                $"Converted materials: {converted}\nSkipped/null materials: {skipped}\n\nReview the scene, then save it (Ctrl+S). Converted materials were created in {OutputFolder}.",
                "OK");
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
            CopyFloat(source, result, "_BumpScale", "_BumpScale");
            CopyTexture(source, result, "_BumpMap", "_BumpMap", "_BumpMap", "_NormalTexture");
            CopyTexture(source, result, "_EmissionMap", "_EmissionMap", "_EmissionMap", "_EmissiveTexture");

            if (source.IsKeywordEnabled("_EMISSION") || source.HasProperty("_EmissionColor"))
            {
                Color emission = source.HasProperty("_EmissionColor")
                    ? source.GetColor("_EmissionColor")
                    : Color.black;
                if (result.HasProperty("_EmissionColor"))
                {
                    result.SetColor("_EmissionColor", emission);
                    if (source.GetTexture("_EmissionMap") != null)
                        result.EnableKeyword("_EMISSION");
                }
            }

            string fileName = MakeSafeName(rendererName + "_" + source.name + "_slot" + slot + ".mat");
            string path = AssetDatabase.GenerateUniqueAssetPath(OutputFolder + "/" + fileName);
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
            {
                if (!source.HasProperty(candidate))
                    continue;

                target.SetColor(targetProperty, source.GetColor(candidate));
                return;
            }
        }

        private static void CopyFloat(Material source, Material target, string targetProperty, params string[] candidates)
        {
            if (!target.HasProperty(targetProperty))
                return;

            foreach (string candidate in candidates)
            {
                if (!source.HasProperty(candidate))
                    continue;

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
            return value.Replace('/', '_').Replace('\\', '_');
        }
    }
}
#endif
