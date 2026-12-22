using System;
using System.Reflection;
using UnityEngine;

namespace WebPort
{
    /// <summary>
    /// MK.Toon.dll ships as a metadata-only shell in this WebGL build: Properties..cctor is a
    /// bare `ret`, so every static property object in MK.Toon.Properties (ColorProperty,
    /// TextureProperty, RangeProperty, EnumProperty&lt;T&gt;, ...) stays null and the first
    /// dereference throws NullReferenceException - PlayerRenderer.CreateMaterials,
    /// RefreshStatusEffectColor, SetRim, SetRimOff, SetOutlineColor and the iridescence paths.
    ///
    /// Rebuild the statics once at boot: construct each field's declared type through its
    /// public constructor (they all take a MK.Toon.Uniform first), falling back to an
    /// uninitialized instance if a constructor is ever missing. The callers keep passing their
    /// own colors (white albedo, black emission, this.colorNothing, ...); the property objects
    /// only need to be non-null because MK.Toon's setters are shells in this build too.
    /// The writes go through FieldInfo.SetValue: IL2CPP's RuntimeFieldInfo::SetValueInternal
    /// writes static storage directly and rejects only literal (const) fields, not readonly.
    /// </summary>
    public static class MKToonBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            Init();
        }

        public static void Init()
        {
            InitStatics(typeof(MK.Toon.Properties));
        }

        private static void InitStatics(Type holder)
        {
            FieldInfo[] fields = holder.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            foreach (FieldInfo field in fields)
            {
                if (field.IsLiteral) continue;   // const: cannot be written and needs no instance
                try
                {
                    if (field.GetValue(null) != null) continue;
                    object value = Create(field.FieldType, field.Name);
                    if (value != null) field.SetValue(null, value);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[MKToonBoot] " + holder.FullName + "." + field.Name + ": " + e);
                }
            }
        }

        private static object Create(Type type, string name)
        {
            if (type == typeof(string)) return string.Empty;
            if (type.IsArray) return Array.CreateInstance(type.GetElementType(), 0);
            if (type.IsAbstract || type.IsInterface) return null;

            object uniform = new MK.Toon.Uniform(name);
            ConstructorInfo best = null;
            foreach (ConstructorInfo ctor in type.GetConstructors(BindingFlags.Public | BindingFlags.Instance))
            {
                if (best == null || ctor.GetParameters().Length < best.GetParameters().Length) best = ctor;
            }
            if (best != null)
            {
                ParameterInfo[] ps = best.GetParameters();
                object[] args = new object[ps.Length];
                for (int i = 0; i < ps.Length; i++)
                {
                    Type pt = ps[i].ParameterType;
                    if (i == 0 && pt.IsInstanceOfType(uniform)) args[i] = uniform;
                    else if (ps[i].IsDefined(typeof(ParamArrayAttribute), false)) args[i] = Array.CreateInstance(pt.GetElementType(), 0);
                    else if (pt.IsValueType) args[i] = Activator.CreateInstance(pt);
                    else args[i] = null;
                }
                try { return Activator.CreateInstance(type, args); }
                catch (Exception) { }
            }
            try { return System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type); }
            catch (Exception) { return null; }
        }
    }
}
