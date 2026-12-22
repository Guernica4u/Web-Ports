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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4932

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AnimateUi : MonoBehaviour
{
    [global::System.NonSerialized] public float fps; // 0x20
    [global::System.NonSerialized] public float nextUpdateTime; // 0x24
    public float rotationAmount; // 0x28
    public float rotationSpeed; // 0x2c
    public float scaleAmount; // 0x30
    public float scaleSpeed; // 0x34
    public bool animateScale; // 0x38
    [global::System.NonSerialized] public float defaultZRot; // 0x3c
    // RVA: 0x515950 VA: 0x180515950
    public void Awake()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localEulerAngles;
        this.defaultZRot = vector31.z;
    }
    // RVA: 0x515990 VA: 0x180515990
    public void Update()
    {
        if (this.nextUpdateTime > Time.time) return;
        this.nextUpdateTime = 1f / this.fps + Time.time;
        if (this.animateScale) this.transform.localScale = Vector3.one * (Mathf.Sin(Time.time * this.scaleSpeed) * this.scaleAmount + 1f);
        this.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(Time.time * this.rotationSpeed) * this.rotationAmount + this.defaultZRot);
    }
    // RVA: 0x515B00 VA: 0x180515B00
    public AnimateUi() : base()
    {
        this.fps = 7.0f;
        this.rotationAmount = 4.0f;
        this.rotationSpeed = 3.0f;
        this.scaleAmount = 0.05f;
        this.scaleSpeed = 6.0f;
        this.animateScale = true;
        {} return;
    }
}
