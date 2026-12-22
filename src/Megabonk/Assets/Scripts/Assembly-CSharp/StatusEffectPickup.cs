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
        float real1 = this.timeLeft;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real2 = real1 - MyTime.deltaTime;
        this.timeLeft = real2;
        if ((0f >= real2) == true)
        {
            GameObject gameObject1 = this.gameObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            GameManager gameManager1;
            if (GameManager.Instance == null)
            {
                gameManager1 = GameManager.Instance;
            }
            else
            {
                MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                bool flag1 = (myPlayer1 == null);
                if (flag1)
                {
                    return;
                }
                if (this.rotateToPlayerVelocity == flag1)
                {
                    return;
                }
                if (GameManager.Instance == null)
                {
                    gameManager1 = GameManager.Instance;
                }
                else
                {
                    PlayerMovement playerMovement1 = GameManager.Instance.GetPlayerMovement();
                    if (playerMovement1 != null)
                    {
                        Vector3 vector31 = playerMovement1.GetVelocity();
                        float real3 = vector31.z;
                        float real4 = vector31.x;
                        float real5 = vector31.y;
                        float real6 = vector31.z;
                        float real7 = vector31.x;
                        float real8 = vector31.y;
                        vector31 = VectorExtensions.XZVector(new Vector3 { x = real4, y = real5, z = real6 });
                        Vector3 vector32 = Vector3.zero;
                        float real9 = (vector31.z - Vector3.zero.z) * (vector31.z - Vector3.zero.z);
                        float real10 = (vector31.x - vector32.x) * (vector31.x - vector32.x);
                        bool flag2 = (9.9999994e-11f > (vector31.y - Vector3.zero.y) * (vector31.y - Vector3.zero.y) + real10 + real9) == true;
                        float real11 = (vector31.y - Vector3.zero.y) * (vector31.y - Vector3.zero.y) + real10 + (vector31.z - Vector3.zero.z) * (vector31.z - Vector3.zero.z);
                        if (flag2)
                        {
                            float real12 = vector31.z;
                            float real13 = Vector3.zero.y;
                            float real14 = Vector3.zero.x;
                            float real15 = vector31.y;
                            float real16 = vector31.x;
                            var obj17 = vector31.z;
                            return;
                        }
                        float real17 = vector31.z;
                        float real18 = Vector3.zero.y;
                        float real19 = Vector3.zero.x;
                        float real20 = vector31.y;
                        float real21 = vector31.x;
                        float real22 = (vector31.x - vector32.x) * (vector31.x - vector32.x);
                        float real23 = vector31.y;
                        float real24 = vector31.x;
                        Vector3 vector33 = Vector3.zero;
                        Transform transform1 = this.transform;
                        Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real24, y = real23, z = real17 });
                        if (transform1 == null)
                        {
                            float real25 = quaternion1.w;
                            float real26 = quaternion1.z;
                            float real27 = quaternion1.y;
                            float real28 = quaternion1.x;
                        }
                        else
                        {
                            float real29 = quaternion1.x;
                            float real30 = quaternion1.y;
                            float real31 = quaternion1.z;
                            float real32 = quaternion1.w;
                            float real33 = quaternion1.x;
                            float real34 = quaternion1.y;
                            float real35 = quaternion1.z;
                            float real36 = quaternion1.w;
                            transform1.rotation = new Quaternion { x = real29, y = real30, z = real31, w = real32 };
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4F5300 VA: 0x1804F5300
    public bool HasStatusEffect()
    {
        unsafe
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 == null)
            {
                return true;
            }
            if (GameManager.Instance != null)
            {
                goto L_1804f54bb;
            }
            var obj4 = GameManager.Instance;
            L_1804f54ba:
            throw new NullReferenceException();
            L_1804f54bb:
            PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory1 == null)
            {
                throw new NullReferenceException();
            }
            if (playerInventory1.statusEffects == null)
            {
                throw new NullReferenceException();
            }
            if (playerInventory1.statusEffects.HasStatusEffect(this.statusEffect))
            {
                object obj7;
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                PlayerInventory playerInventory2 = GameManager.Instance.GetPlayerInventory();
                if (playerInventory2 == null)
                {
                    throw new NullReferenceException();
                }
                if (playerInventory2.statusEffects == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<EStatusEffect, StatusEffect> dictionary21 = playerInventory2.statusEffects.statusEffects;
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                var obj9 = dictionary21[this.statusEffect];
                if (obj9 == null)
                {
                    throw new NullReferenceException();
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if ((obj9.addedTime >= MyTime.time) != false)
                {
                    return false;
                }
            }
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            PlayerInventory playerInventory3 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory3 == null)
            {
                throw new NullReferenceException();
            }
            if (playerInventory3.statusEffects == null)
            {
                throw new NullReferenceException();
            }
            return playerInventory3.statusEffects.HasStatusEffect(this.statusEffect); /* tail */
        }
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
        Action<Pickup> action11 = Pickup.A_PickupTriggered;
        Action<Pickup> action12 = new Action<Pickup>(this.OnPickupTriggered);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Pickup> action13 = delegate1 as Action<Pickup>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Pickup.A_PickupTriggered = action13;
            Action<Pickup> action14 = delegate1 as Action<Pickup>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Pickup.A_PickupTriggered = null;
        }
        GameObject gameObject1 = this.sparksEffect;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject1 != null)
        {
            GameObject gameObject2 = this.sparksEffect;
            UnityEngine.Object.Destroy(gameObject2);
        }
    }
    // RVA: 0x4F5FB0 VA: 0x1804F5FB0
    public StatusEffectPickup() : base()
    {
        this.useFeetPosition = true;
        {} return;
    }
}
