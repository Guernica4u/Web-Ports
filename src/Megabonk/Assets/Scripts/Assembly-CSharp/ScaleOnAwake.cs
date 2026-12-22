using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4903

using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ScaleOnAwake : MonoBehaviour
{
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x20
    public float scaleTime; // 0x2c
    [global::System.NonSerialized] public float t; // 0x30
    // RVA: 0x525800 VA: 0x180525800
    public void OnEnable()
    {
        float real2;
        float real1 = (this.defaultScale.y - Vector3.zero.y) * (this.defaultScale.y - Vector3.zero.y) + (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x) + (this.defaultScale.z - Vector3.zero.z) * (this.defaultScale.z - Vector3.zero.z);
        if ((9.9999994e-11f > real1) == false)
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = Vector3.zero;
                real2 = vector31.z;
                float real3 = Vector3.zero.x;
                float real4 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                transform1.localScale = new Vector3 { x = real3, y = real4, z = real2 };
                this.t = 0.0f;
                return;
            }
        }
        else
        {
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                Vector3 vector33 = transform2.localScale;
                float real5 = vector33.x;
                float real6 = vector33.x;
                float real7 = vector33.y;
                float real8 = vector33.y;
                this.defaultScale.x = real6;
                this.defaultScale.y = real8;
                float real9 = vector33.z;
                this.defaultScale.z = real9;
                Transform transform3 = this.transform;
                if (transform3 != null)
                {
                    Vector3 vector34 = Vector3.zero;
                    real2 = vector34.z;
                    float real10 = Vector3.zero.x;
                    float real11 = Vector3.zero.y;
                    Vector3 vector35 = Vector3.zero;
                    transform3.localScale = new Vector3 { x = real10, y = real11, z = real2 };
                    this.t = 0.0f;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5257C0 VA: 0x1805257C0
    public void FindScale()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localScale;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.defaultScale.x = real2;
        this.defaultScale.y = real4;
        float real5 = vector31.z;
        this.defaultScale.z = real5;
    }
    // RVA: 0x525950 VA: 0x180525950
    public void Update()
    {
        if (this.t >= 1f) return;
        this.t += Time.deltaTime / this.scaleTime;
        this.transform.localScale = Vector3.Lerp(this.transform.localScale, this.defaultScale, Easing.InOutCirc(Mathf.Clamp01(this.t)));
    }
    // RVA: 0x525B80 VA: 0x180525B80
    public ScaleOnAwake() : base()
    {
        this.scaleTime = 0.5f;
        {} return;
    }
}
