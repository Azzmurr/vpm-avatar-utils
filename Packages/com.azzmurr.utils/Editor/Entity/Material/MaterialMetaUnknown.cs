#nullable enable

using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaUnknown : MaterialMeta {
        public MaterialMetaUnknown(Material material) : base(material) { }

        public override bool ShaderLocked => ThryLocked;

        public override bool NotLockable => true;

        public override string ShaderVersion => "Unknown";

        public override bool? ShaderVersionError => null;
    }
}
