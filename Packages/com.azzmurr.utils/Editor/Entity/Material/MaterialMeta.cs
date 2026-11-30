#nullable enable

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Azzmurr.Utils {
    [Serializable]
    internal abstract class MaterialMeta {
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

        public abstract bool NotLockable { get; }

        public abstract string ShaderVersion { get; }

        public abstract bool? ShaderVersionError { get; }

        public virtual string ShaderName => ShaderLocked ? Shader.name.Split("/")[^2] : Shader.name.Split("/")[^1];

        public string ShaderLockedString => NotLockable ? "---" : ShaderLocked.ToString();

        public bool? ShaderLockedError => !NotLockable ? !ShaderLocked : null;

        protected bool ThryLocked => Shader.name.Contains("Hidden");

        public virtual void UpdateMaterial() { }

        public virtual Material GetQuestMaterial() {
            Material newQuestMaterial = new(Material) {
                shader = Shader.Find("VRChat/Mobile/Toon Standard")
            };
            return newQuestMaterial;
        }

        public void UnlockMaterial() {
            Selection.objects = new[] { Material };
            EditorApplication.ExecuteMenuItem("Assets/Thry/Materials/Unlock All");
        }

        public void LockMaterial() {
            Selection.objects = new[] { Material };
            EditorApplication.ExecuteMenuItem("Assets/Thry/Materials/Lock All");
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
    }
}
