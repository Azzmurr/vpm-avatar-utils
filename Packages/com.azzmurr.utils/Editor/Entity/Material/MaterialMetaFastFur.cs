#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaFastFur : MaterialMeta {
        private const string ShaderMarker = "Fast Fur";
        private const string VersionProperty = "_WFFSVersion";
        private const string ReferenceShader = "Warren's Fast Fur - V5/Fast Fur - Lite";

        public MaterialMetaFastFur(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool Lockable => true;

        public override string ShaderVersion => ShaderPropertyLabel(Shader, VersionProperty) ?? UnknownVersion;

        public override bool? ShaderVersionError {
            get {
                var version = ShaderVersion;
                var installed = InstalledVersion;

                if (version == UnknownVersion || installed == null) return null;

                return version != installed;
            }
        }

        private static string? InstalledVersion => ShaderPropertyLabel(Shader.Find(ReferenceShader), VersionProperty);
    }
}
