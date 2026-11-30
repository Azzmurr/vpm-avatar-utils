#nullable enable

using System;
using UnityEngine;

namespace Azzmurr.Utils {
    internal sealed class MaterialMetaVRChatMobile : MaterialMeta {
        private static readonly string[] ShaderNames = {
            "VRChat/Mobile/Standard Lite",
            "VRChat/Mobile/Toon Standard",
            "VRChat/Mobile/Toon Lit"
        };

        public MaterialMetaVRChatMobile(Material material) : base(material) { }

        public static bool Matches(Shader shader) => shader != null && Array.IndexOf(ShaderNames, shader.name) >= 0;

        public override bool ShaderLocked => false;

        public override bool Lockable => false;

        public override string ShaderVersion => NotApplicable;

        public override bool? ShaderVersionError => null;
    }
}
