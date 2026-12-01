#nullable enable

using System.Collections.Generic;
using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaPoiyomi : MaterialMeta {
        private const string ShaderMarker = ".poiyomi";
        private const string LatestShader = ".poiyomi/Poiyomi Pro";
        private const string MasterLabelProperty = "shader_master_label";
        private const string LockMenuItem = "Assets/Poiyomi/Materials/Lock Materials";
        private const string UnlockMenuItem = "Assets/Poiyomi/Materials/Unlock Materials";
        private const string UpdateMenuItem = "Assets/Poiyomi/Materials/Update Poiyomi Shaders";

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

        public override bool CanLock => !ShaderLocked;

        public override bool CanUnlock => ShaderLocked && SourceShaderAvailable;

        public override bool CanUpdate => ShaderVersionError == true;

        protected override void Lock(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(LockMenuItem, metas);

        protected override void Unlock(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(UnlockMenuItem, metas);

        protected override void Update(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(UpdateMenuItem, metas);

        private static string? InstalledVersion =>
            ExtractVersion(ShaderPropertyLabel(Shader.Find(LatestShader), MasterLabelProperty));
    }
}
