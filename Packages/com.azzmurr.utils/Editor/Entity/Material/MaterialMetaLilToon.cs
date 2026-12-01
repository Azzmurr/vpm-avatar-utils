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

        public override bool Lockable => false;

        public override string ShaderVersion => SourceShaderPackageVersion ?? UnknownVersion;

        public override bool CanTranslate => PoiyomiProInstalled;

        public override bool? ShaderVersionError {
            get {
                var propertyIndex = Shader.FindPropertyIndex(VersionProperty);
                if (propertyIndex < 0) return null;

                var installed = Shader.GetPropertyDefaultFloatValue(propertyIndex);
                var actual = GetPropertyValue<float>(VersionProperty);

                return !Mathf.Approximately(actual, installed);
            }
        }
    }
}
