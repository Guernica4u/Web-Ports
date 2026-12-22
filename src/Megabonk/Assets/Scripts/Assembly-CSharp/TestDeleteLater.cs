using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5216

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class TestDeleteLater : MonoBehaviour
{
    [global::System.NonSerialized] public Rigidbody[] rbs; // 0x20
    public GameObject ragdoll; // 0x28
    public GameObject torso; // 0x30
    // RVA: 0x391180 VA: 0x180391180
    public void MakeRagdoll()
    {
        this.ragdoll.gameObject.SetActive(true);
        this.ragdoll.transform.SetParent(null);
        this.ragdoll.transform.position = MyPlayer.Instance.playerRenderer.transform.position;
        MyPlayer.Instance.playerRenderer.gameObject.SetActive(false);
        Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
        foreach (Collider collider in this.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
        MyPlayer.Instance.playerMovement.rb.isKinematic = true;
        Rigidbody[] rigidbodies = this.ragdoll.GetComponentsInChildren<Rigidbody>(true);
        foreach (Rigidbody rigidbody in rigidbodies)
        {
            rigidbody.velocity = velocity;
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidbody.maxAngularVelocity = 99999f;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rigidbody.AddTorque(UnityEngine.Random.insideUnitSphere * 10f, ForceMode.Impulse);
        }
        MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(EWeapon.CorruptSword, false);
        MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(EWeapon.HeroSword, false);
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void LateUpdate()
    {
    }
    // RVA: 0x391130 VA: 0x180391130
    public void HoverboardFlying()
    {
        TestDeleteLater.Hoverboard hoverboard1 = new TestDeleteLater.Hoverboard();
        if (hoverboard1 == null)
        {
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TestDeleteLater() : base()
    {
        {} return;
    }

    public partial class Hoverboard
    {
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void Do()
        {
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public Hoverboard() : base()
        {
        }
    }
}
