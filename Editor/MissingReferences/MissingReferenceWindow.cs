using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AnhTuanPhan.EditorToolkit.MissingReferences
{
    public sealed class MissingReferenceWindow : EditorWindow
    {
        private const string WINDOW_TITLE = "Missing References";
        private const float SELECT_BUTTON_WIDTH = 60f;

        private List<MissingReferenceIssue> _issues = new List<MissingReferenceIssue>();
        private Vector2 _scrollPosition;
        private string _lastScanLabel = "No scan yet.";

        [MenuItem(ToolkitMenu.ROOT + "Missing Reference Finder")]
        private static void Open()
        {
            GetWindow<MissingReferenceWindow>(WINDOW_TITLE);
        }

        private void OnGUI()
        {
            DrawToolbar();
            EditorGUILayout.LabelField(_lastScanLabel, EditorStyles.miniLabel);
            DrawIssues();
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                if (GUILayout.Button("Scan Open Scenes", EditorStyles.toolbarButton))
                {
                    _issues = MissingReferenceScanner.ScanOpenScenes();
                    _lastScanLabel = $"Open scenes: {_issues.Count} issue(s).";
                }

                if (GUILayout.Button("Scan All Prefabs", EditorStyles.toolbarButton))
                {
                    _issues = MissingReferenceScanner.ScanAllPrefabs();
                    _lastScanLabel = $"Prefabs: {_issues.Count} issue(s).";
                }

                GUILayout.FlexibleSpace();
            }
        }

        private void DrawIssues()
        {
            if (_issues.Count == 0)
            {
                EditorGUILayout.HelpBox("Nothing to show. Run a scan above.", MessageType.Info);
                return;
            }

            using (var scrollView = new EditorGUILayout.ScrollViewScope(_scrollPosition))
            {
                _scrollPosition = scrollView.scrollPosition;

                foreach (MissingReferenceIssue issue in _issues)
                {
                    DrawIssue(issue);
                }
            }
        }

        private static void DrawIssue(MissingReferenceIssue issue)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                string icon = issue.Kind == MissingReferenceKind.MissingScript ? "console.erroricon.sml" : "console.warnicon.sml";
                GUILayout.Label(EditorGUIUtility.IconContent(icon), GUILayout.Width(20f));

                using (new EditorGUILayout.VerticalScope())
                {
                    string detail = string.IsNullOrEmpty(issue.PropertyPath)
                        ? issue.ComponentName
                        : $"{issue.ComponentName}.{issue.PropertyPath}";

                    EditorGUILayout.LabelField(issue.ObjectPath, EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(detail);
                    EditorGUILayout.LabelField(issue.AssetPath, EditorStyles.miniLabel);
                }

                // The context is destroyed when its scene is closed after the scan.
                using (new EditorGUI.DisabledScope(issue.Context == null))
                {
                    if (GUILayout.Button("Select", GUILayout.Width(SELECT_BUTTON_WIDTH)))
                    {
                        Selection.activeObject = issue.Context;
                        EditorGUIUtility.PingObject(issue.Context);
                    }
                }
            }
        }
    }
}
