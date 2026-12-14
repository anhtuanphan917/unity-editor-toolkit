using System;

namespace AnhTuanPhan.EditorToolkit.UnusedAssets
{
    /// <summary>
    /// Decides which asset paths may be reported as unused.
    /// Pure string rules with no Unity API, so the rules are unit tested on their own.
    /// </summary>
    public static class UnusedAssetFilter
    {
        private const string ASSETS_ROOT = "Assets/";

        // Unity uses these without a scene or prefab referencing them, so a missing dependency means nothing.
        private static readonly string[] IGNORED_EXTENSIONS =
        {
            ".cs", ".asmdef", ".asmref", ".dll", ".rsp",
            ".shader", ".shadergraph", ".shadersubgraph", ".compute", ".hlsl", ".cginc",
            ".meta"
        };

        // Special folders that Unity loads by name or that only exist in the editor.
        private static readonly string[] IGNORED_FOLDERS =
        {
            "Editor", "Editor Default Resources", "Gizmos", "Plugins", "StreamingAssets", "Resources"
        };

        private const string RESOURCES_FOLDER = "Resources";

        public static bool IsCandidate(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return false;
            }

            string path = Normalize(assetPath);
            if (!path.StartsWith(ASSETS_ROOT, StringComparison.Ordinal))
            {
                return false;
            }

            foreach (string extension in IGNORED_EXTENSIONS)
            {
                if (path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            foreach (string folder in IGNORED_FOLDERS)
            {
                if (IsInsideFolder(path, folder))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Assets in any Resources folder can be loaded by string at runtime, so they count as roots.</summary>
        public static bool IsInResourcesFolder(string assetPath)
        {
            return !string.IsNullOrEmpty(assetPath) && IsInsideFolder(Normalize(assetPath), RESOURCES_FOLDER);
        }

        private static bool IsInsideFolder(string path, string folderName)
        {
            return path.IndexOf("/" + folderName + "/", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string Normalize(string path)
        {
            return path.Replace('\\', '/');
        }
    }
}
