using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5217

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;
[ExecuteInEditMode] 
public partial class ColorblindSimulationImageEffect : MonoBehaviour
{
    public Material material; // 0x20
    public ColorDeficiencyType selectedDeficiency; // 0x28
    [global::System.NonSerialized] public ColorDeficiencyType currentDeficiency; // 0x2c
    // RVA: 0x381C20 VA: 0x180381C20
    public void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        Material material1 = this.material;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (material1 != null)
        {
            Material material2;
            if (1 != 0)
            {
                material2 = this.material;
            }
            else
            {
                Material material3 = this.material;
                RuntimeHelpers.RunClassConstructor(typeof(Graphics).TypeHandle);
                material2 = material3;
            }
            Graphics.Blit(src, dest, material2); return;
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(Graphics).TypeHandle);
            Graphics.Blit(src, dest); return;
        }
    }
    // RVA: 0x381CE0 VA: 0x180381CE0
    public void Update()
    {
        if (this.selectedDeficiency == this.currentDeficiency) return;
        if (this.material == null)
        {
            Debug.Log("ColorblindSimulationImageEffect:: Cannot change deficiency type, no material set.");
        }
        else if (!this.material.HasProperty("_Deficiency"))
        {
            Debug.Log("ColorblindSimulationImageEffect:: The set material is not compatible with this script.");
        }
        else
        {
            this.material.SetInt("_Deficiency", (int)this.selectedDeficiency);
            this.currentDeficiency = this.selectedDeficiency;
            return;
        }
        this.selectedDeficiency = this.currentDeficiency;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ColorblindSimulationImageEffect() : base()
    {
        {} return;
    }
}
