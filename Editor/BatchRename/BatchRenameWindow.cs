using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AnhTuanPhan.EditorToolkit.BatchRename
{
    /// <summary>
    /// Renames the current selection (assets in the Project window or GameObjects in a scene)
    /// with a live preview. Scene renames support Undo; asset renames go through AssetDatabase
    /// so GUIDs and references are preserved.
    /// </summary>
    public sealed class BatchRenameWindow : EditorWindow
    {
        private const string WINDOW_TITLE = "Batch Rename";
        private const string UNDO_NAME = "Batch Rename";

        private readonly RenameRule _rule = new RenameRule();
        private List<UnityEngine.Object> _targets = new List<UnityEngine.Object>();
        private Vector2 _scrollPosition;

        [MenuItem(ToolkitMenu.ROOT + "Batch Rename")]
        private static void Open()
        {
            GetWindow<BatchRenameWindow>(WINDOW_TITLE);
        }

        private void OnEnable()
        {
            RefreshTargets();
        }

        private void OnSelectionChange()
        {
            RefreshTargets();
            Repaint();
        }

        private void RefreshTargets()
        {
            _targets = new List<UnityEngine.Object>(Selection.objects);

            // Selection order is not stable across editor versions; sorting by name makes numbering predictable.
            _targets.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
        }

        private void OnGUI()
        {
            DrawRuleFields();
            EditorGUILayout.Space();

            List<string> newNames = BuildPreviewNames();
            HashSet<string> duplicates = RenameRule.FindDuplicates(newNames);
            bool hasErrors = DrawPreview(newNames, duplicates);

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(_targets.Count == 0 || hasErrors))
            {
                if (GUILayout.Button($"Rename {_targets.Count} object(s)"))
                {
                    ApplyRename(newNames);
                }
            }
        }

        private void DrawRuleFields()
        {
            EditorGUILayout.LabelField("Rule", EditorStyles.boldLabel);
            _rule.Find = EditorGUILayout.TextField("Find", _rule.Find);
            _rule.Replace = EditorGUILayout.TextField("Replace", _rule.Replace);
            _rule.Prefix = EditorGUILayout.TextField("Prefix", _rule.Prefix);
            _rule.Suffix = EditorGUILayout.TextField("Suffix", _rule.Suffix);

            _rule.UseNumbering = EditorGUILayout.Toggle("Add Numbering", _rule.UseNumbering);
            using (new EditorGUI.DisabledScope(!_rule.UseNumbering))
            {
                _rule.StartNumber = EditorGUILayout.IntField("Start Number", _rule.StartNumber);
                _rule.NumberPadding = EditorGUILayout.IntSlider("Digits", _rule.NumberPadding, 1, 5);
                _rule.NumberSeparator = EditorGUILayout.TextField("Separator", _rule.NumberSeparator);
            }
        }

        private List<string> BuildPreviewNames()
        {
            var names = new List<string>(_targets.Count);
            for (int i = 0; i < _targets.Count; i++)
            {
                names.Add(_rule.Apply(_targets[i].name, i));
            }

            return names;
        }

        /// <returns>True if any new name is invalid or duplicated.</returns>
        private bool DrawPreview(List<string> newNames, HashSet<string> duplicates)
        {
            EditorGUILayout.LabelField($"Preview ({_targets.Count} selected)", EditorStyles.boldLabel);

            if (_targets.Count == 0)
            {
                EditorGUILayout.HelpBox("Select assets or GameObjects to rename.", MessageType.Info);
                return false;
            }

            bool hasErrors = false;
            using (var scrollView = new EditorGUILayout.ScrollViewScope(_scrollPosition))
            {
                _scrollPosition = scrollView.scrollPosition;

                for (int i = 0; i < _targets.Count; i++)
                {
                    string newName = newNames[i];
                    bool isInvalid = !RenameRule.IsValidName(newName);
                    bool isDuplicate = duplicates.Contains(newName);
                    hasErrors |= isInvalid || isDuplicate;

                    string warning = isInvalid ? "  ⚠ invalid name" : isDuplicate ? "  ⚠ duplicate" : string.Empty;
                    EditorGUILayout.LabelField($"{_targets[i].name}  →  {newName}{warning}");
                }
            }

            if (hasErrors)
            {
                EditorGUILayout.HelpBox("Fix invalid or duplicate names before renaming.", MessageType.Warning);
            }

            return hasErrors;
        }

        private void ApplyRename(List<string> newNames)
        {
            int failedCount = 0;

            for (int i = 0; i < _targets.Count; i++)
            {
                if (!TryRename(_targets[i], newNames[i]))
                {
                    failedCount++;
                }
            }

            if (failedCount > 0)
            {
                Debug.LogError($"[Editor Toolkit] Batch rename: {failedCount} object(s) could not be renamed. See errors above.");
            }

            RefreshTargets();
        }

        private static bool TryRename(UnityEngine.Object target, string newName)
        {
            string assetPath = AssetDatabase.GetAssetPath(target);

            if (string.IsNullOrEmpty(assetPath))
            {
                Undo.RecordObject(target, UNDO_NAME);
                target.name = newName;
                return true;
            }

            string error = AssetDatabase.RenameAsset(assetPath, newName);
            if (!string.IsNullOrEmpty(error))
            {
                Debug.LogError($"[Editor Toolkit] Could not rename '{assetPath}': {error}");
                return false;
            }

            return true;
        }
    }
}
