using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4742

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Rail : MonoBehaviour
{
    [global::System.NonSerialized] public bool isRailingPlayer; // 0x20
    [global::System.NonSerialized] public float stopRailTime; // 0x24
    public SplineContainer splineContainer; // 0x28
    [global::System.NonSerialized] public float restoreCollisionAtTime; // 0x30
    [global::System.NonSerialized] public bool isIgnoringCollision; // 0x34
    public Collider renderCollider; // 0x38
    [global::System.NonSerialized] public Collider playerCollider; // 0x40
    // RVA: 0x49BA20 VA: 0x18049BA20
    public bool IsOnCooldown()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        return (this.restoreCollisionAtTime > MyTime.time) == true;
    }
    // RVA: 0x49B890 VA: 0x18049B890
    public void Cooldown(Collider playerCollider)
    {
        this.isIgnoringCollision = true;
        this.playerCollider = playerCollider;
        Collider collider1 = this.renderCollider;
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        Physics.IgnoreCollision(collider1, playerCollider, true);
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.restoreCollisionAtTime = MyTime.time + 0.5f;
    }
    // RVA: 0x49B960 VA: 0x18049B960
    public void FixedUpdate()
    {
        if (this.isIgnoringCollision)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            if (((real1) > (this.restoreCollisionAtTime)) != false)
            {
                Collider collider1 = this.renderCollider;
                Collider collider2 = this.playerCollider;
                RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                Physics.IgnoreCollision(collider1, collider2, false);
                this.isIgnoringCollision = false;
            }
        }
    }
    // RVA: 0x49BA80 VA: 0x18049BA80
    public bool IsValidPosition()
    {
        Transform t = this.splineContainer.transform;
        Spline spline = this.splineContainer.Spline;
        for (int i = 0; i < 20; i++)
        {
            Vector3 a = t.TransformPoint((Vector3)SplineUtility.EvaluatePosition(spline, i / 20f)) + Vector3.up * 0.5f;
            Vector3 b = t.TransformPoint((Vector3)SplineUtility.EvaluatePosition(spline, (i + 1) / 20f)) + Vector3.up * 0.5f;
            foreach (RaycastHit hit in Physics.RaycastAll(a, b - a, (b - a).magnitude, GameManager.Instance.whatIsBlockingRails))
                if (hit.collider != this.renderCollider) return false;
        }
        return true;
    }
    // RVA: 0x49BFB0 VA: 0x18049BFB0
    public void OnValidate()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            if (transform2 != null)
            {
                SplineContainer splineContainer1 = transform2.GetComponentInChildren<SplineContainer>();
                this.splineContainer = splineContainer1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public Rail() : base()
    {
        {} return;
    }
}
