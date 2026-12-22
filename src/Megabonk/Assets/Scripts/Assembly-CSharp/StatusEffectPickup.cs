using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Pickups;
using Utility;
using System.Linq;
using UnityEngine.Pool;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4799

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class StatusEffectPickup : MonoBehaviour
{
    public EPickup ePickup; // 0x20
    public EStatusEffect statusEffect; // 0x24
    public GameObject sparksEffect; // 0x28
    public GameObject pickupImpactEffect; // 0x30
    public bool rotateToPlayerVelocity; // 0x38
    public bool useFeetPosition; // 0x39
    [global::System.NonSerialized] public float timeLeft; // 0x3c
    // RVA: 0x4F5680 VA: 0x1804F5680
    public void Set()
    {
        if (GameManager.Instance == null)
        {
            if (this.pickupImpactEffect != null) this.pickupImpactEffect.transform.SetParent(null);
            Destroy(this.gameObject);
            return;
        }
        PlayerStatusEffects effects = GameManager.Instance.GetPlayerInventory().statusEffects;
        if (effects.HasStatusEffect(this.statusEffect))
        {
            StatusEffect active = effects.statusEffects[this.statusEffect];
            if (active.addedTime < MyTime.time)
            {
                if (this.pickupImpactEffect != null) this.pickupImpactEffect.transform.SetParent(null);
                Destroy(this.gameObject);
                return;
            }
        }

        MyPlayer player = GameManager.Instance.GetPlayer();
        if (player != null)
        {
            Vector3 pos = this.useFeetPosition
                ? GameManager.Instance.GetPlayerMovement().GetRbFeetPosition()
                : GameManager.Instance.GetPlayerMovement().transform.position;
            this.transform.position = pos;
            this.transform.SetParent(player.transform);
            if (this.sparksEffect != null)
            {
                this.sparksEffect.transform.SetParent(player.transform);
                this.sparksEffect.transform.localPosition = Vector3.zero;
            }
            if (this.pickupImpactEffect != null)
                this.pickupImpactEffect.transform.position = player.transform.position;
        }

        Pickup.A_PickupTriggered += this.OnPickupTriggered;
        this.timeLeft = PowerupConstants.GetTime(this.statusEffect);
    }
    // RVA: 0x4F5640 VA: 0x1804F5640
    public void OnPickupTriggered(Pickup pickup)
    {
        if (pickup == null)
        {
            throw new NullReferenceException();
        }
        if (unchecked((int)(pickup.ePickup)) != unchecked((int)(this.ePickup)))
        {
            EPickup ePickup1 = this.ePickup;
        }
        else
        {
            float real1 = PowerupConstants.GetTime(this.statusEffect);
            this.timeLeft = real1;
        }
    }
    // RVA: 0x4F5D20 VA: 0x1804F5D20
    public void Update()
    {
        this.timeLeft -= MyTime.deltaTime;
        if (this.timeLeft <= 0f)
        {
            Destroy(this.gameObject);
            return;
        }
        if (GameManager.Instance.GetPlayer() == null)
            return;
        if (!this.rotateToPlayerVelocity)
            return;
        Vector3 velocity = VectorExtensions.XZVector(GameManager.Instance.GetPlayerMovement().GetVelocity());
        if (velocity.sqrMagnitude < 1e-10f)
            return;
        this.transform.rotation = Quaternion.LookRotation(velocity);
    }
    // RVA: 0x4F5300 VA: 0x1804F5300
    public bool HasStatusEffect()
    {
        // Faithful to the native body: no GameManager means "true", and an already expired effect
        // is reported as present while a still running one is not. Weird, but that is the shipped code.
        if (GameManager.Instance == null)
            return true;
        if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(this.statusEffect)
            && GameManager.Instance.GetPlayerInventory().statusEffects.statusEffects[this.statusEffect].addedTime >= MyTime.time)
            return false;
        return GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(this.statusEffect);
    }
    // RVA: 0x4F52A0 VA: 0x1804F52A0
    public void DestroySelf()
    {
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject1); return;
    }
    // RVA: 0x4F54C0 VA: 0x1804F54C0
    public void OnDestroy()
    {
        Pickup.A_PickupTriggered -= this.OnPickupTriggered;
        if (this.sparksEffect != null)
            Destroy(this.sparksEffect);
    }
    // RVA: 0x4F5FB0 VA: 0x1804F5FB0
    public StatusEffectPickup() : base()
    {
        this.useFeetPosition = true;
        {} return;
    }
}
