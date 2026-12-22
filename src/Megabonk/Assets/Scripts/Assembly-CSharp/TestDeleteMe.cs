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
        if (this.activeMaterials != null)
        {
            goto L_18052b57a;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_18052b579:
        throw new NullReferenceException();
        L_18052b57a:
        int num1 = 0;
        Material[] materialArray2 = this.activeMaterials;
        float real1 = 0.18f;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            EnumProperty<Iridescence> enumProperty11 = Properties.iridescence;
            if (enumProperty11 == null)
            {
                throw new NullReferenceException();
            }
            enumProperty11.SetValue(material1, Iridescence.On);
            ColorProperty colorProperty1 = Properties.iridescenceColor;
            if (colorProperty1 == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = Color.red;
            colorProperty1.SetValue(material1, color1);
            RangeProperty rangeProperty1 = Properties.iridescenceSize;
            if (rangeProperty1 == null)
            {
                throw new NullReferenceException();
            }
            rangeProperty1.SetValue(material1, real1);
            num1 += 1;
        }
        return;
        L_18052b573:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x52B6E0 VA: 0x18052B6E0
    public void SetNothing()
    {
        if (this.activeMaterials != null)
        {
            goto L_18052b797;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_18052b796:
        throw new NullReferenceException();
        L_18052b797:
        int num1 = 0;
        Material[] materialArray2 = this.activeMaterials;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            EnumProperty<Iridescence> enumProperty11 = Properties.iridescence;
            if (enumProperty11 == null)
            {
                throw new NullReferenceException();
            }
            enumProperty11.SetValue(material1, Iridescence.Off);
            num1 += 1;
        }
        return;
        L_18052b790:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x52B580 VA: 0x18052B580
    public void SetColorFreeze()
    {
        if (this.activeMaterials != null)
        {
            goto L_18052b6cf;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_18052b6ce:
        throw new NullReferenceException();
        L_18052b6cf:
        int num1 = 0;
        Material[] materialArray2 = this.activeMaterials;
        float real1 = 0.18f;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            EnumProperty<Iridescence> enumProperty11 = Properties.iridescence;
            if (enumProperty11 == null)
            {
                throw new NullReferenceException();
            }
            enumProperty11.SetValue(material1, Iridescence.On);
            ColorProperty colorProperty1 = Properties.iridescenceColor;
            if (colorProperty1 == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.colorFreeze;
            colorProperty1.SetValue(material1, color1);
            RangeProperty rangeProperty1 = Properties.iridescenceSize;
            if (rangeProperty1 == null)
            {
                throw new NullReferenceException();
            }
            rangeProperty1.SetValue(material1, real1);
            num1 += 1;
        }
        return;
        L_18052b6c8:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x52B7A0 VA: 0x18052B7A0
    public void SetPoison()
    {
        if (this.activeMaterials != null)
        {
            goto L_18052b8ef;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_18052b8ee:
        throw new NullReferenceException();
        L_18052b8ef:
        int num1 = 0;
        Material[] materialArray2 = this.activeMaterials;
        float real1 = 0.5f;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            EnumProperty<Iridescence> enumProperty11 = Properties.iridescence;
            if (enumProperty11 == null)
            {
                throw new NullReferenceException();
            }
            enumProperty11.SetValue(material1, Iridescence.On);
            ColorProperty colorProperty1 = Properties.iridescenceColor;
            if (colorProperty1 == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.poisonColor;
            colorProperty1.SetValue(material1, color1);
            RangeProperty rangeProperty1 = Properties.iridescenceSize;
            if (rangeProperty1 == null)
            {
                throw new NullReferenceException();
            }
            rangeProperty1.SetValue(material1, real1);
            num1 += 1;
        }
        return;
        L_18052b8e8:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TestDeleteMe() : base()
    {
        {} return;
    }
}
