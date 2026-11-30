#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaGoo : MaterialMeta {
        private const string ShaderMarker = ".ValueFactory";

        public MaterialMetaGoo(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool NotLockable => false;

        public override string ShaderVersion =>
            ShaderLocked ? Shader.name.Split("/")[3] : Shader.name.Split("/")[1];

        public override bool? ShaderVersionError => null;
    }
}
