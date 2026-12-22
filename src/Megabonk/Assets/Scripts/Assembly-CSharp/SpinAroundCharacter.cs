using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4667

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class SpinAroundCharacter : MonoBehaviour
{
    public Transform camera; // 0x20
    public Transform target; // 0x28
    public float distanceFromTarget; // 0x30
    public float cameraHeight; // 0x34
    public Vector3 targetOffset; // 0x38
    public float rotationSpeed; // 0x44
    [global::System.NonSerialized] public float currentAngle; // 0x48
    // RVA: 0x361AC0 VA: 0x180361AC0
    public void Update()
    {
        if (this.target == null) return;
        this.transform.position = this.target.position;
        float num = Time.time * this.rotationSpeed;
        num = Mathf.Repeat(num, 240f);
        num = Mathf.Clamp(num, 0f, 240f);
        num = 120f - Mathf.Abs(num - 120f) - 60f;
        this.currentAngle = Mathf.Lerp(this.currentAngle, num, Mathf.Clamp01(Time.deltaTime * 0.5f));
        this.transform.rotation = Quaternion.Euler(0f, this.currentAngle * 0.017453292f, 0f);
        this.camera.localPosition = new Vector3(0f, this.cameraHeight, -this.distanceFromTarget);
        this.camera.LookAt(this.target.position + this.targetOffset);
    }
    // RVA: 0x361D60 VA: 0x180361D60
    public SpinAroundCharacter() : base()
    {
        this.distanceFromTarget = 10.0f;
        this.cameraHeight = 5.0f;
        this.rotationSpeed = 0.5f;
        {} return;
    }
}
