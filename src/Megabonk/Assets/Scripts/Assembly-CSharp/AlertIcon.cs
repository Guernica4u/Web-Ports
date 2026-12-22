using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4931

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AlertIcon : MonoBehaviour
{
    [global::System.NonSerialized] public float fps; // 0x20
    [global::System.NonSerialized] public float nextUpdateTime; // 0x24
    [global::System.NonSerialized] public float rotationAmount; // 0x28
    [global::System.NonSerialized] public float rotationSpeed; // 0x2c
    [global::System.NonSerialized] public float scaleAmount; // 0x30
    [global::System.NonSerialized] public float scaleSpeed; // 0x34
    [global::System.NonSerialized] public float defaultZRot; // 0x38
    // RVA: 0x514830 VA: 0x180514830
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
    // RVA: 0x514870 VA: 0x180514870
    public void Update()
    {
        if (this.nextUpdateTime > Time.time) return;
        this.nextUpdateTime = Time.time + 1f / this.fps;
        this.transform.localScale = Vector3.one * (Mathf.Sin(Time.time * this.scaleSpeed) * this.scaleAmount + 1f);
        this.transform.localEulerAngles = new Vector3(0f, 0f, this.defaultZRot + Mathf.Sin(Time.time * this.rotationSpeed) * this.rotationAmount);
    }
    // RVA: 0x5149D0 VA: 0x1805149D0
    public AlertIcon() : base()
    {
        this.fps = 7.0f;
        this.rotationAmount = 4.0f;
        this.rotationSpeed = 3.0f;
        this.scaleAmount = 0.05f;
        this.scaleSpeed = 6.0f;
        {} return;
    }
}
