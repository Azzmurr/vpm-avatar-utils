#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaFastFur : MaterialMeta {
        private const string ShaderMarker = "Fast Fur";

        public MaterialMetaFastFur(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool NotLockable => false;

        public override string ShaderVersion =>
            ShaderLocked ? Shader.name.Split("/")[2] : Shader.name.Split("/")[0];

        public override bool? ShaderVersionError => null;
    }
}
