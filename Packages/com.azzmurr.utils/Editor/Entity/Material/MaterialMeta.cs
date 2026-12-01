#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Azzmurr.Utils {
    [Serializable]
    internal abstract class MaterialMeta {
        protected const string UnknownVersion = "Unknown";
        protected const string NotApplicable = "---";

        private const string ThryOriginalShaderTag = "OriginalShader";
        private const string TranslateToProMenuItem = "Assets/Poiyomi/Materials/Translate to Poiyomi Pro";
        private const string PoiyomiProShader = ".poiyomi/Poiyomi Pro";

        private static readonly Regex VersionPattern = new(@"\d+(?:\.\d+)+");

        protected MaterialMeta(Material material) {
            Material = material;
        }

        public static MaterialMeta? Wrap(Material? material) {
            if (material == null) return null;

            var shader = material.shader;

            if (MaterialMetaPoiyomi.Matches(shader)) return new MaterialMetaPoiyomi(material);
            if (MaterialMetaLilToon.Matches(shader)) return new MaterialMetaLilToon(material);
            if (MaterialMetaGoo.Matches(shader)) return new MaterialMetaGoo(material);
            if (MaterialMetaFastFur.Matches(shader)) return new MaterialMetaFastFur(material);
            if (MaterialMetaVRChatMobile.Matches(shader)) return new MaterialMetaVRChatMobile(material);
            if (MaterialMetaStandard.Matches(shader)) return new MaterialMetaStandard(material);

            return new MaterialMetaUnknown(material);
        }

        public List<TextureMeta> Textures => GetTextures();

        public string Name => Material.name;

        public Material Material { get; }

        public Shader Shader => Material.shader;

        public abstract bool ShaderLocked { get; }

        public abstract bool Lockable { get; }

        public abstract string ShaderVersion { get; }

        public abstract bool? ShaderVersionError { get; }

        public virtual string ShaderName => SourceShaderName.Split("/")[^1];

        public string ShaderLockedString => Lockable ? ShaderLocked.ToString() : NotApplicable;

        public bool? ShaderLockedError => Lockable ? !ShaderLocked : null;

        protected bool ThryLocked => Shader.name.Contains("Hidden");

        protected virtual string SourceShaderName {
            get {
                var originalName = Material.GetTag(ThryOriginalShaderTag, false, string.Empty);
                return ShaderLocked && !string.IsNullOrEmpty(originalName) ? originalName : Shader.name;
            }
        }

        protected Shader? SourceShader {
            get {
                var sourceName = SourceShaderName;
                if (sourceName == Shader.name) return ShaderLocked ? null : Shader;

                return Shader.Find(sourceName);
            }
        }

        protected bool SourceShaderAvailable => SourceShader != null;

        protected string? SourceShaderPackageVersion {
            get {
                var sourceShader = SourceShader;
                if (sourceShader == null) return null;

                var path = AssetDatabase.GetAssetPath(sourceShader);
                if (string.IsNullOrEmpty(path)) return null;

                return UnityEditor.PackageManager.PackageInfo.FindForAssetPath(path)?.version;
            }
        }

        public void LockMaterial() => LockMaterials(new[] { this });

        public void UnlockMaterial() => UnlockMaterials(new[] { this });

        public void UpdateMaterial() => UpdateMaterials(new[] { this });

        public void TranslateMaterial() => TranslateMaterials(new[] { this });

        public virtual bool CanLock => false;

        public virtual bool CanUnlock => false;

        public virtual bool CanUpdate => false;

        public virtual bool CanTranslate => false;

        protected static bool PoiyomiProInstalled => Shader.Find(PoiyomiProShader) != null;

        protected virtual void Lock(IReadOnlyList<MaterialMeta> metas) { }

        protected virtual void Unlock(IReadOnlyList<MaterialMeta> metas) { }

        protected virtual void Update(IReadOnlyList<MaterialMeta> metas) { }

        protected virtual void Translate(IReadOnlyList<MaterialMeta> metas) =>
            ExecuteMenuItemOnMaterials(TranslateToProMenuItem, metas);

        protected static void ExecuteMenuItemOnMaterials(string menuItem, IReadOnlyList<MaterialMeta> metas) {
            if (metas.Count == 0) return;

            var selection = Selection.objects;

            Selection.objects = metas.Select(meta => meta.Material).ToArray();
            EditorApplication.ExecuteMenuItem(menuItem);
            Selection.objects = selection;
        }

        public virtual Material GetQuestMaterial() {
            Material newQuestMaterial = new(Material) {
                shader = Shader.Find("VRChat/Mobile/Toon Standard")
            };
            return newQuestMaterial;
        }

        public T? GetPropertyValue<T>(string propertyName) {
            if (!Material.HasProperty(propertyName))
                return default;

            var type = typeof(T);

            return type switch {
                not null when type == typeof(float) => (T)(object)Material.GetFloat(propertyName),
                not null when type == typeof(int) => (T)(object)Material.GetInt(propertyName),
                not null when type == typeof(Color) => (T)(object)Material.GetColor(propertyName),
                not null when type == typeof(Vector4) => (T)(object)Material.GetVector(propertyName),
                not null when type == typeof(Matrix4x4) => (T)(object)Material.GetMatrix(propertyName),
                not null when type == typeof(Texture) => (T)(object)Material.GetTexture(propertyName)!,
                not null when type == typeof(Texture2D) => (T)(object)Material.GetTexture(propertyName)!,
                _ => throw new ArgumentException($"Unsupported property type: {type}")
            };
        }

        public void SetPropertyValue(string propertyName, object value) {
            if (!Material.HasProperty(propertyName))
                return;

            switch (value) {
                case not null when value is float f:
                    Material.SetFloat(propertyName, f);
                    break;

                case not null when value is int i:
                    Material.SetInt(propertyName, i);
                    break;

                case not null when value is Color color:
                    Material.SetColor(propertyName, color);
                    break;

                case not null when value is Vector4 vector4:
                    Material.SetVector(propertyName, vector4);
                    break;

                case not null when value is Texture texture:
                    Material.SetTexture(propertyName, texture);
                    break;

                case not null when value is Matrix4x4 x4:
                    Material.SetMatrix(propertyName, x4);
                    break;

                case null:
                    Debug.LogWarning($"You trying to set {propertyName} to null, but it's not supported");
                    break;

                default:
                    throw new ArgumentException($"Unsupported property type");
            }
        }

        private List<TextureMeta> GetTextures() {
            var textureNames = Material.GetTexturePropertyNames();
            var textureIds = Material.GetTexturePropertyNameIDs();

            var seen = new HashSet<Texture>();
            var result = new List<TextureMeta>();

            for (var i = 0; i < textureIds.Length; i++) {
                var id = textureIds[i];
                if (!Material.HasProperty(id)) continue;
                var texture = Material.GetTexture(id);
                if (texture == null) continue;
                if (!seen.Add(texture)) continue;

                result.Add(new TextureMeta(texture, textureNames[i]));
            }

            return result;
        }
        
        protected static string? ShaderPropertyLabel(Shader shader, string propertyName) {
            if (shader == null) return null;

            var propertyIndex = shader.FindPropertyIndex(propertyName);
            return propertyIndex < 0 ? null : shader.GetPropertyDescription(propertyIndex);
        }

        protected static string? ExtractVersion(string? text) {
            if (string.IsNullOrEmpty(text)) return null;

            var match = VersionPattern.Match(Regex.Replace(text, "<.*?>", string.Empty));
            return match.Success ? match.Value : null;
        }
        
        public static void LockMaterials(IEnumerable<MaterialMeta?> metas) =>
            DispatchByFamily(metas, meta => meta.CanLock, (family, group) => family.Lock(group));

        public static void UnlockMaterials(IEnumerable<MaterialMeta?> metas) =>
            DispatchByFamily(metas, meta => meta.CanUnlock, (family, group) => family.Unlock(group));

        public static void UpdateMaterials(IEnumerable<MaterialMeta?> metas) =>
            DispatchByFamily(metas, meta => meta.CanUpdate, (family, group) => family.Update(group));

        public static void TranslateMaterials(IEnumerable<MaterialMeta?> metas) =>
            DispatchByFamily(metas, meta => meta.CanTranslate, (family, group) => family.Translate(group));
        
        private static void DispatchByFamily(IEnumerable<MaterialMeta?> metas, Func<MaterialMeta, bool> capable, Action<MaterialMeta, IReadOnlyList<MaterialMeta>> action) {
            var families = metas
                .Where(meta => meta != null && capable(meta))
                .GroupBy(meta => meta!.GetType());

            foreach (var family in families) {
                var group = family.Select(meta => meta!).ToList();
                action(group[0], group);
            }
        }
    }
}
