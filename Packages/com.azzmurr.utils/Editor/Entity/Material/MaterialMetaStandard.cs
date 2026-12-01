#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaStandard : MaterialMeta {
        private const string StandardShaderName = "Standard";
        private const string SpecularSetupShaderName = "Standard (Specular setup)";

        public MaterialMetaStandard(Material material) : base(material) { }

        public static bool Matches(Shader shader) =>
            shader != null && (shader.name == StandardShaderName || shader.name == SpecularSetupShaderName);

        public override bool ShaderLocked => false;

        public override bool Lockable => false;

        public override string ShaderVersion => NotApplicable;

        public override bool? ShaderVersionError => null;

        public override bool CanTranslate => PoiyomiProInstalled;
    }
}
