#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaStandard : MaterialMeta {
        private const string StandardShaderName = "Standard";

        public MaterialMetaStandard(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name == StandardShaderName;

        public override bool ShaderLocked => false;

        public override bool Lockable => false;

        public override string ShaderVersion => NotApplicable;

        public override bool? ShaderVersionError => null;
    }
}
