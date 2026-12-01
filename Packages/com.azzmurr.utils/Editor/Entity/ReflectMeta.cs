using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace Azzmurr.Utils {
    public class ReflectMeta {
        private const BindingFlags FieldFlags =
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly Type _staticType;

        public readonly object Object;
        public Type Type => Object?.GetType() ?? _staticType;
        public string TypeFullName => Type?.FullName;

        public bool IsVrcFury => TypeFullName?.StartsWith("VF") == true;
        public bool IsVrcFuryToggle => IsVrcFury && Get("content").TypeFullName == "VF.Model.Feature.Toggle";
        public bool IsMaterialAction => TypeFullName == "VF.Model.StateAction.MaterialAction";
        public bool IsFlipBookBuilderAction => TypeFullName == "VF.Model.StateAction.FlipBookBuilderAction";
        public bool IsSlider => IsVrcFuryToggle && Get("content").Get("slider").Object is true;
        public bool IsSliderPassthrough => IsSlider && Get("content").Get("sliderInactiveAtZero").Object is true;

        public string VrcFuryGlobalParameter => Get("content").Get("globalParam").Object?.ToString();
        public string VrcFuryExclusiveTag => Get("content").Get("exclusiveTag").Object?.ToString();
        public Component Component => Object as Component;

        public ReflectMeta(object component) {
            Object = component;
        }

        private ReflectMeta(Type staticType) {
            _staticType = staticType;
        }

        public static ReflectMeta OfType(string assemblyQualifiedName) => new(Type.GetType(assemblyQualifiedName));

        public ReflectMeta Get(string fieldName) {
            var field = Type?.GetField(fieldName, FieldFlags);

            return new ReflectMeta(field?.GetValue(Object));
        }

        public ReflectMeta Set<T>(string fieldName, T newValue) {
            var field = Type?.GetField(fieldName, FieldFlags);

            field?.SetValue(Object, newValue);

            return new ReflectMeta(field?.GetValue(Object));
        }

        public void ForEach(Action<ReflectMeta> action) {
            if (Object is not IEnumerable list) return;

            foreach (var listObject in list) {
                action(new ReflectMeta(listObject));
            }
        }
    }
}
