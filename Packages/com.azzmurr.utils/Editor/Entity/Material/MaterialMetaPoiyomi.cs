#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaPoiyomi : MaterialMeta {
        private const string ShaderMarker = ".poiyomi";
        private const string OldVersionsMarker = "Old Versions";
        private const string LatestShader = ".poiyomi/Poiyomi Pro";

        public MaterialMetaPoiyomi(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool NotLockable => false;

        public override string ShaderVersion {
            get {
                if (!Shader.name.Contains(OldVersionsMarker)) return "Latest";

                return ShaderLocked ? Shader.name.Split("/")[4] : Shader.name.Split("/")[2];
            }
        }

        public override bool? ShaderVersionError => ShaderVersion != "Latest";

        public override void UpdateMaterial() {
            if (ShaderLocked) return;

            Material.shader = Shader.Find(LatestShader);
        }
    }
}
