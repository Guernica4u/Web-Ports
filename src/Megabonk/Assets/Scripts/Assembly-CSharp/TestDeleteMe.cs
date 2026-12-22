using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4920

using MK.Toon;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class TestDeleteMe : MonoBehaviour
{
    [global::System.NonSerialized] public Material[] activeMaterials; // 0x20
    public Color colorFreeze; // 0x28
    public Color poisonColor; // 0x38
    // RVA: 0x52B900 VA: 0x18052B900
    public void Start()
    {
        Renderer[] renderers = this.GetComponentsInChildren<Renderer>();
        this.activeMaterials = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            this.activeMaterials[i] = renderers[i].sharedMaterial;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x52B420 VA: 0x18052B420
    public void SetColorBleed()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetIridescence(Properties.iridescence, material, Iridescence.On);
            Pr2_SetColor(Properties.iridescenceColor, material, Color.red);
            Pr2_SetRange(Properties.iridescenceSize, material, 0.18f);
        }
    }
    // RVA: 0x52B6E0 VA: 0x18052B6E0
    public void SetNothing()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
            Pr2_SetIridescence(Properties.iridescence, materials[i], Iridescence.Off);
    }
    // RVA: 0x52B580 VA: 0x18052B580
    public void SetColorFreeze()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetIridescence(Properties.iridescence, material, Iridescence.On);
            Pr2_SetColor(Properties.iridescenceColor, material, this.colorFreeze);
            Pr2_SetRange(Properties.iridescenceSize, material, 0.18f);
        }
    }
    // RVA: 0x52B7A0 VA: 0x18052B7A0
    public void SetPoison()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetIridescence(Properties.iridescence, material, Iridescence.On);
            Pr2_SetColor(Properties.iridescenceColor, material, this.poisonColor);
            Pr2_SetRange(Properties.iridescenceSize, material, 0.5f);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TestDeleteMe() : base()
    {
        {} return;
    }
}
