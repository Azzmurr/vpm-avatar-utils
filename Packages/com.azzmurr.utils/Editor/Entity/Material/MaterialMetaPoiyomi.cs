#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaPoiyomi : MaterialMeta {
        private const string ShaderMarker = ".poiyomi";
        private const string LatestShader = ".poiyomi/Poiyomi Pro";
        private const string MasterLabelProperty = "shader_master_label";

        public MaterialMetaPoiyomi(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool Lockable => true;

        public override string ShaderVersion => ExtractVersion(ShaderPropertyLabel(Shader, MasterLabelProperty)) ?? UnknownVersion;

        public override bool? ShaderVersionError {
            get {
                var version = ShaderVersion;
                var installed = InstalledVersion;

                if (version == UnknownVersion || installed == null) return null;

                return version != installed;
            }
        }

        public override void UpdateMaterial() {
            if (ShaderLocked) return;

            Material.shader = Shader.Find(LatestShader);
        }

        private static string? InstalledVersion =>
            ExtractVersion(ShaderPropertyLabel(Shader.Find(LatestShader), MasterLabelProperty));
    }
}
