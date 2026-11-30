#nullable enable

using UnityEditor;
using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaLilToon : MaterialMeta {
        private const string ShaderMarker = "lilToon";
        private const string ShaderContainerMarker = ".lilcontainer";
        private const string VersionProperty = "_lilToonVersion";

        public MaterialMetaLilToon(Material material) : base(material) { }

        public static bool Matches(Shader shader) {
            if (shader == null) return false;
            if (shader.name.Contains(ShaderMarker)) return true;

            var path = AssetDatabase.GetAssetPath(shader);
            return !string.IsNullOrEmpty(path) && path.Contains(ShaderContainerMarker);
        }

        public override bool ShaderLocked => false;

        public override bool NotLockable => true;

        public override string ShaderVersion {
            get {
                var propertyIndex = Shader.FindPropertyIndex(VersionProperty);
                if (propertyIndex < 0) return "Unknown";

                var installed = Shader.GetPropertyDefaultFloatValue(propertyIndex);
                var actual = GetPropertyValue<float>(VersionProperty);

                return Mathf.Approximately(actual, installed) ? "Latest" : $"{(int)actual}";
            }
        }

        public override bool? ShaderVersionError => ShaderVersion == "Unknown" ? null : ShaderVersion != "Latest";
    }
}
