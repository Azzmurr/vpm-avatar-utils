#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaUnknown : MaterialMeta {
        public MaterialMetaUnknown(Material material) : base(material) { }

        public override bool ShaderLocked => ThryLocked;

        public override bool Lockable => false;

        public override string ShaderVersion => SourceShaderPackageVersion ?? UnknownVersion;

        public override bool? ShaderVersionError => null;
    }
}
