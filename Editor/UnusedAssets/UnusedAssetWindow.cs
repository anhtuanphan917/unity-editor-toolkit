using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AnhTuanPhan.EditorToolkit.UnusedAssets
{
    /// <summary>
    /// Read-only report: it never deletes anything. Some assets are loaded in ways no static
    /// analysis can see (Addressables, AssetBundles, string paths), so a human reviews before deleting.
    /// </summary>
    public sealed class UnusedAssetWindow : EditorWindow
    {
        private const string WINDOW_TITLE = "Unused Assets";
        private const string KEEP_FOLDERS_PREF_KEY = "AnhTuanPhan.EditorToolkit.UnusedAssets.KeepFolders";
        private const float SIZE_COLUMN_WIDTH = 70f;
        private const float PING_BUTTON_WIDTH = 45f;
        private const char FOLDER_SEPARATOR = ';';

        private List<UnusedAsset> _results = new List<UnusedAsset>();
        private string _keepFolders = string.Empty;
        private long _totalBytes;
        private bool _hasScanned;
        private Vector2 _scrollPosition;

        [MenuItem(ToolkitMenu.ROOT + "Unused Asset Finder")]
        private static void Open()
        {
            GetWindow<UnusedAssetWindow>(WINDOW_TITLE);
        }

        private void OnEnable()
        {
            _keepFolders = EditorPrefs.GetString(KEEP_FOLDERS_PREF_KEY, string.Empty);
        }

        private void OnGUI()
        {
            DrawSettings();
            DrawSummary();
            DrawResults();
        }

        private void DrawSettings()
        {
            EditorGUILayout.LabelField("Keep folders (separated by ';')", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            _keepFolders = EditorGUILayout.TextField(_keepFolders);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(KEEP_FOLDERS_PREF_KEY, _keepFolders);
            }

            EditorGUILayout.HelpBox(
                "Build scenes, Resources folders, preloaded assets and render pipeline assets are always treated as used. " +
                "Add folders loaded by Addressables or AssetBundles here.",
                MessageType.None);

            if (GUILayout.Button("Scan"))
            {
                Scan();
            }
        }

        private void Scan()
        {
            _results = UnusedAssetFinder.Find(ParseKeepFolders());
            _totalBytes = 0L;
            foreach (UnusedAsset asset in _results)
            {
                _totalBytes += asset.SizeInBytes;
            }

            _hasScanned = true;
        }

        private List<string> ParseKeepFolders()
        {
            var folders = new List<string>();
            foreach (string part in _keepFolders.Split(new[] { FOLDER_SEPARATOR }, StringSplitOptions.RemoveEmptyEntries))
            {
                string folder = part.Trim().TrimEnd('/');
                if (folder.Length > 0)
                {
                    folders.Add(folder);
                }
            }

            return folders;
        }

        private void DrawSummary()
        {
            if (!_hasScanned)
            {
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"{_results.Count} unused asset(s) · {FileSizeFormatter.Format(_totalBytes)}", EditorStyles.boldLabel);

                using (new EditorGUI.DisabledScope(_results.Count == 0))
                {
                    if (GUILayout.Button("Select All in Project"))
                    {
                        SelectAllResults();
                    }
                }
            }
        }

        private void SelectAllResults()
        {
            var objects = new List<UnityEngine.Object>(_results.Count);
            foreach (UnusedAsset asset in _results)
            {
                UnityEngine.Object loaded = AssetDatabase.LoadMainAssetAtPath(asset.Path);
                if (loaded != null)
                {
                    objects.Add(loaded);
                }
            }

            Selection.objects = objects.ToArray();
        }

        private void DrawResults()
        {
            using (var scrollView = new EditorGUILayout.ScrollViewScope(_scrollPosition))
            {
                _scrollPosition = scrollView.scrollPosition;

                foreach (UnusedAsset asset in _results)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.LabelField(FileSizeFormatter.Format(asset.SizeInBytes), GUILayout.Width(SIZE_COLUMN_WIDTH));
                        EditorGUILayout.LabelField(asset.Path);

                        if (GUILayout.Button("Ping", GUILayout.Width(PING_BUTTON_WIDTH)))
                        {
                            EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(asset.Path));
                        }
                    }
                }
            }
        }
    }
}
