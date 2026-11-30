#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaFastFur : MaterialMeta {
        private const string ShaderMarker = "Fast Fur";

        public MaterialMetaFastFur(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool Lockable => true;

        public override string ShaderVersion => SourceShaderPackageVersion ?? UnknownVersion;

        public override bool? ShaderVersionError => null;
    }
}
