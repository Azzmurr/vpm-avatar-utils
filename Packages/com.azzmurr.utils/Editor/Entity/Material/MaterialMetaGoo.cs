#nullable enable

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaGoo : MaterialMeta {
        private const string ShaderMarker = "Goo 2";
        private const string UnlockedShaderNameTag = "VFG2_UnlockedShaderName";
        private const string LockMenuItem = "Assets/ValueFactory/Goo 2/Lock All Materials";
        private const string UnlockMenuItem = "Assets/ValueFactory/Goo 2/Unlock All Materials";
        private const string LockedShaderPrefix = "Hidden/ValueFactoryLocked/";
        private const string LockedNonceMarker = ".LockedNonce.";
        private const string VersionTypeName = "ValueFactory_Goo_2.Version, ValueFactory_Goo_2_Editor";
        private const string VersionStringField = "VERSION_STR";

        private static readonly string[] VersionPartFields = {
            "VERSION_BREAKING",
            "VERSION_FEATURE",
            "VERSION_MINOR",
            "VERSION_PATCH"
        };

        private static string? _installedVersion;
        private static bool _installedVersionResolved;

        public MaterialMetaGoo(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && shader.name.Contains(ShaderMarker);

        public override bool ShaderLocked => ThryLocked;

        public override bool Lockable => true;

        public override string ShaderVersion => InstalledVersion ?? SourceShaderPackageVersion ?? UnknownVersion;

        public override bool? ShaderVersionError => null;

        public override bool CanLock => !ShaderLocked;

        public override bool CanUnlock => ShaderLocked && SourceShaderAvailable;

        protected override void Lock(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(LockMenuItem, metas);

        protected override void Unlock(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(UnlockMenuItem, metas);

        private static string? InstalledVersion {
            get {
                if (_installedVersionResolved) return _installedVersion;

                _installedVersionResolved = true;
                _installedVersion = ReadInstalledVersion();

                return _installedVersion;
            }
        }

        private static string? ReadInstalledVersion() {
            var version = ReflectMeta.OfType(VersionTypeName);
            if (version.Type == null) return null;

            if (version.Get(VersionStringField).Object is string versionString && !string.IsNullOrEmpty(versionString))
                return versionString;

            var parts = new List<string>();

            foreach (var fieldName in VersionPartFields) {
                var part = version.Get(fieldName).Object;
                if (part == null) return null;

                parts.Add($"{part}");
            }

            return string.Join(".", parts);
        }

        protected override string SourceShaderName {
            get {
                var taggedName = Material.GetTag(UnlockedShaderNameTag, false, string.Empty);
                if (!string.IsNullOrEmpty(taggedName)) return taggedName;

                var name = Shader.name;
                if (!name.StartsWith(LockedShaderPrefix, StringComparison.Ordinal)) return name;

                var unlockedName = name.Substring(LockedShaderPrefix.Length);
                var nonce = unlockedName.LastIndexOf(LockedNonceMarker, StringComparison.Ordinal);

                return nonce < 0 ? unlockedName : unlockedName.Substring(0, nonce);
            }
        }
    }
}
