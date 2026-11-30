#nullable enable

using System.Collections.Generic;
using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaGoo : MaterialMeta {
        private const string ShaderMarker = ".ValueFactory";
        private const string UnlockedShaderNameTag = "VFG2_UnlockedShaderName";
        private const string LockMenuItem = "Assets/ValueFactory/Goo 2/Lock All Materials";
        private const string UnlockMenuItem = "Assets/ValueFactory/Goo 2/Unlock All Materials";

        public MaterialMetaGoo(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool Lockable => true;

        public override string ShaderVersion => SourceShaderPackageVersion ?? UnknownVersion;

        public override bool? ShaderVersionError => null;

        public override bool CanLock => !ShaderLocked;

        public override bool CanUnlock => ShaderLocked;

        protected override void Lock(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(LockMenuItem, metas);

        protected override void Unlock(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(UnlockMenuItem, metas);

        protected override string SourceShaderName {
            get {
                var originalName = Material.GetTag(UnlockedShaderNameTag, false, string.Empty);
                return string.IsNullOrEmpty(originalName) ? Shader.name : originalName;
            }
        }
    }
}
