using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AnhTuanPhan.EditorToolkit.UnusedAssets
{
    public readonly struct UnusedAsset
    {
        public string Path { get; }
        public long SizeInBytes { get; }

        public UnusedAsset(string path, long sizeInBytes)
        {
            Path = path;
            SizeInBytes = sizeInBytes;
        }
    }

    /// <summary>
    /// Lists assets that nothing in the build depends on.
    /// Roots = enabled build scenes, Resources folders, preloaded assets, render pipeline assets,
    /// and any extra folders the user marks as "keep" (e.g. Addressables groups).
    /// </summary>
    public static class UnusedAssetFinder
    {
        private const string PROGRESS_TITLE = "Finding unused assets";
        private const int PROGRESS_UPDATE_INTERVAL = 200;

        public static List<UnusedAsset> Find(IEnumerable<string> keepFolders)
        {
            string[] allPaths = AssetDatabase.GetAllAssetPaths();
            List<string> roots = CollectRoots(allPaths, keepFolders);
            var usedPaths = new HashSet<string>(AssetDatabase.GetDependencies(roots.ToArray(), true), StringComparer.OrdinalIgnoreCase);

            var unusedAssets = new List<UnusedAsset>();
            try
            {
                for (int i = 0; i < allPaths.Length; i++)
                {
                    string path = allPaths[i];

                    // Updating the progress bar every item is slower than the scan itself.
                    bool shouldUpdateProgress = i % PROGRESS_UPDATE_INTERVAL == 0;
                    if (shouldUpdateProgress && EditorUtility.DisplayCancelableProgressBar(PROGRESS_TITLE, path, (float)i / allPaths.Length))
                    {
                        break;
                    }

                    if (usedPaths.Contains(path) || !UnusedAssetFilter.IsCandidate(path) || AssetDatabase.IsValidFolder(path))
                    {
                        continue;
                    }

                    unusedAssets.Add(new UnusedAsset(path, GetFileSize(path)));
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            unusedAssets.Sort((a, b) => b.SizeInBytes.CompareTo(a.SizeInBytes));
            return unusedAssets;
        }

        private static List<string> CollectRoots(string[] allPaths, IEnumerable<string> keepFolders)
        {
            var roots = new List<string>();

            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    roots.Add(scene.path);
                }
            }

            foreach (string path in allPaths)
            {
                if (UnusedAssetFilter.IsInResourcesFolder(path))
                {
                    roots.Add(path);
                }
            }

            foreach (UnityEngine.Object preloaded in PlayerSettings.GetPreloadedAssets())
            {
                AddAssetRoot(preloaded, roots);
            }

            // Render pipeline assets are referenced from ProjectSettings, which GetDependencies does not see.
            AddAssetRoot(GraphicsSettings.defaultRenderPipeline, roots);
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                AddAssetRoot(QualitySettings.GetRenderPipelineAssetAt(i), roots);
            }

            AddKeepFolders(keepFolders, roots);
            return roots;
        }

        private static void AddKeepFolders(IEnumerable<string> keepFolders, List<string> roots)
        {
            if (keepFolders == null)
            {
                return;
            }

            foreach (string folder in keepFolders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    Debug.LogError($"[Editor Toolkit] Keep folder not found: '{folder}'.");
                    continue;
                }

                foreach (string guid in AssetDatabase.FindAssets(string.Empty, new[] { folder }))
                {
                    roots.Add(AssetDatabase.GUIDToAssetPath(guid));
                }
            }
        }

        private static void AddAssetRoot(UnityEngine.Object asset, List<string> roots)
        {
            if (asset == null)
            {
                return;
            }

            string path = AssetDatabase.GetAssetPath(asset);
            if (!string.IsNullOrEmpty(path))
            {
                roots.Add(path);
            }
        }

        private static long GetFileSize(string assetPath)
        {
            var file = new FileInfo(Path.GetFullPath(assetPath));
            return file.Exists ? file.Length : 0L;
        }
    }
}
