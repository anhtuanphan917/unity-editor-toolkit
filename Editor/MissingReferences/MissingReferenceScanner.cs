using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AnhTuanPhan.EditorToolkit.MissingReferences
{
    /// <summary>
    /// Finds missing scripts and broken object references in open scenes or in every prefab.
    /// These errors are silent in the editor and usually only show up as NullReferenceExceptions at runtime.
    /// </summary>
    public static class MissingReferenceScanner
    {
        private const string PROGRESS_TITLE = "Scanning prefabs";
        private const string MISSING_SCRIPT_LABEL = "(Missing Script)";

        public static List<MissingReferenceIssue> ScanOpenScenes()
        {
            var issues = new List<MissingReferenceIssue>();

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded)
                {
                    continue;
                }

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    ScanHierarchy(root, scene.path, root, issues);
                }
            }

            return issues;
        }

        public static List<MissingReferenceIssue> ScanAllPrefabs()
        {
            var issues = new List<MissingReferenceIssue>();
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });

            try
            {
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    float progress = (float)i / guids.Length;
                    if (EditorUtility.DisplayCancelableProgressBar(PROGRESS_TITLE, path, progress))
                    {
                        break;
                    }

                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab != null)
                    {
                        // Select the prefab asset itself: its children cannot be selected from the Project window.
                        ScanHierarchy(prefab, path, prefab, issues);
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            return issues;
        }

        private static void ScanHierarchy(GameObject root, string assetPath, Object prefabContext, List<MissingReferenceIssue> issues)
        {
            bool isSceneObject = root.scene.IsValid();

            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                GameObject gameObject = transform.gameObject;
                Object context = isSceneObject ? gameObject : prefabContext;
                string objectPath = BuildHierarchyPath(transform);

                foreach (Component component in gameObject.GetComponents<Component>())
                {
                    if (component == null)
                    {
                        issues.Add(new MissingReferenceIssue(
                            MissingReferenceKind.MissingScript, assetPath, objectPath,
                            MISSING_SCRIPT_LABEL, string.Empty, context));
                        continue;
                    }

                    ScanSerializedFields(component, assetPath, objectPath, context, issues);
                }
            }
        }

        private static void ScanSerializedFields(
            Component component,
            string assetPath,
            string objectPath,
            Object context,
            List<MissingReferenceIssue> issues)
        {
            using (var serializedObject = new SerializedObject(component))
            {
                SerializedProperty property = serializedObject.GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType != SerializedPropertyType.ObjectReference)
                    {
                        continue;
                    }

                    // A broken reference still stores an id even though the object is gone;
                    // an intentionally empty field stores 0. That difference is the whole check.
                    bool isBroken = property.objectReferenceValue == null && property.objectReferenceInstanceIDValue != 0;
                    if (isBroken)
                    {
                        issues.Add(new MissingReferenceIssue(
                            MissingReferenceKind.BrokenReference, assetPath, objectPath,
                            component.GetType().Name, property.propertyPath, context));
                    }
                }
            }
        }

        private static string BuildHierarchyPath(Transform transform)
        {
            var builder = new StringBuilder(transform.name);
            Transform parent = transform.parent;

            while (parent != null)
            {
                builder.Insert(0, parent.name + "/");
                parent = parent.parent;
            }

            return builder.ToString();
        }
    }
}
