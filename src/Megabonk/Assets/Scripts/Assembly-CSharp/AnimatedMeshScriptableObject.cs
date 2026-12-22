// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4618

using System.Collections.Generic;
using UnityEngine;

public partial class AnimatedMeshScriptableObject : ScriptableObject
{
    public int AnimationFPS; // 0x18
    public List<AnimatedMeshScriptableObject.Animation> Animations; // 0x20
    // RVA: 0x331BB0 VA: 0x180331BB0
    public AnimatedMeshScriptableObject() : base()
    {
        List<AnimatedMeshScriptableObject.Animation> list11 = new List<AnimatedMeshScriptableObject.Animation>();
        this.Animations = list11;
    }
[global::System.Serializable] 
    public partial struct Animation
    {
        public string Name; // 0x10
        public List<Mesh> Meshes; // 0x18
    }
}
