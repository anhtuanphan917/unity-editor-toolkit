using UnityEngine;

namespace AnhTuanPhan.EditorToolkit.MissingReferences
{
    public enum MissingReferenceKind
    {
        /// <summary>A component whose script was deleted or failed to compile.</summary>
        MissingScript,

        /// <summary>A serialized field that points to an object that no longer exists.</summary>
        BrokenReference
    }

    public sealed class MissingReferenceIssue
    {
        public MissingReferenceKind Kind { get; }

        /// <summary>Scene or prefab path that contains the problem.</summary>
        public string AssetPath { get; }

        /// <summary>Hierarchy path of the GameObject, e.g. "Canvas/Shop/BuyButton".</summary>
        public string ObjectPath { get; }

        public string ComponentName { get; }
        public string PropertyPath { get; }

        /// <summary>Object to select when the user clicks the issue. May be destroyed if its scene was closed.</summary>
        public Object Context { get; }

        public MissingReferenceIssue(
            MissingReferenceKind kind,
            string assetPath,
            string objectPath,
            string componentName,
            string propertyPath,
            Object context)
        {
            Kind = kind;
            AssetPath = assetPath;
            ObjectPath = objectPath;
            ComponentName = componentName;
            PropertyPath = propertyPath;
            Context = context;
        }
    }
}
