using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4713

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class HealingZone : MonoBehaviour
{
    [global::System.NonSerialized] public float healInterval; // 0x20
    [global::System.NonSerialized] public float nextHealTime; // 0x24
    [global::System.NonSerialized] public float radius; // 0x28
    [global::System.NonSerialized] public float healPerInterval; // 0x2c
    [global::System.NonSerialized] public float defaultHealingPerInterval; // 0x30
    // RVA: 0x4976F0 VA: 0x1804976F0
    public void Awake()
    {
        Action<EItem> action11 = ItemInventory.A_ItemAdded;
        Action<EItem> action12 = new Action<EItem>(this.OnItemChanged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<EItem> action13 = delegate1 as Action<EItem>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ItemInventory.A_ItemAdded = action13;
            Action<EItem> action14 = delegate1 as Action<EItem>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemInventory.A_ItemAdded = null;
        }
        Action<EItem, bool> action21 = ItemInventory.A_ItemRemoved;
        Action<EItem, bool> action22 = new Action<EItem, bool>(this.OnItemChanged);
        Delegate delegate2 = Delegate.Combine(action21, action22);
        if (delegate2 != null)
        {
            Action<EItem, bool> action23 = delegate2 as Action<EItem, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            ItemInventory.A_ItemRemoved = action23;
            Action<EItem, bool> action24 = delegate2 as Action<EItem, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemInventory.A_ItemRemoved = null;
        }
    }
    // RVA: 0x497B80 VA: 0x180497B80
    public void OnDestroy()
    {
        Action<EItem> action11 = ItemInventory.A_ItemAdded;
        Action<EItem> action12 = new Action<EItem>(this.OnItemChanged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<EItem> action13 = delegate1 as Action<EItem>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ItemInventory.A_ItemAdded = action13;
            Action<EItem> action14 = delegate1 as Action<EItem>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemInventory.A_ItemAdded = null;
        }
        Action<EItem, bool> action21 = ItemInventory.A_ItemRemoved;
        Action<EItem, bool> action22 = new Action<EItem, bool>(this.OnItemChanged);
        Delegate delegate2 = Delegate.Remove(action21, action22);
        if (delegate2 != null)
        {
            Action<EItem, bool> action23 = delegate2 as Action<EItem, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            ItemInventory.A_ItemRemoved = action23;
            Action<EItem, bool> action24 = delegate2 as Action<EItem, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemInventory.A_ItemRemoved = null;
        }
    }
    // RVA: 0x497FD0 VA: 0x180497FD0
    public void Start()
    {
        this.RefreshStats();
        RaycastHit hit = default;
        if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out hit, 2f, GameManager.Instance.whatIsGround))
        {
            this.transform.rotation = this.transform.rotation * Quaternion.FromToRotation(this.transform.up, hit.normal);
        }
    }
    // RVA: 0x497910 VA: 0x180497910
    public void FixedUpdate()
    {
        float real8;
        float real9;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.nextHealTime > MyTime.time) == true)
        {
            float real1 = this.nextHealTime;
            return;
        }
        this.nextHealTime = MyTime.time + this.healInterval;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_180497b60;
        }
        L_180497b5f:
        throw new NullReferenceException();
        L_180497b60:
        Transform transform1 = myPlayer1.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = vector31.z;
        Transform transform2 = this.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform2.position;
        float real10;
        if (1 != 0)
        {
            float real5 = vector31.z;
            float real6 = vector31.y;
            float real7 = vector31.x;
            real8 = real2 - vector31.y;
            real9 = real3 - vector31.x;
            real10 = real4 - vector31.z;
        }
        else
        {
            float real11 = vector31.z;
            float real12 = vector31.y;
            float real13 = vector31.x;
            float real14 = real2 - vector31.y;
            float real15 = real3 - vector31.x;
            float real16 = real4 - vector31.z;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            real8 = real14;
            real9 = real15;
            real10 = real16;
        }
        double real17 = (double)(real8 * real8 + real9 * real9 + real10 * real10);
        double real18 = (0f > real17) == true ? Math.Sqrt(real17) : Math.Sqrt(real17);
        if (((this.radius) >= ((float)(real18))) == false)
        {
            float real19 = this.radius;
            float real20 = (float)(real18);
        }
        else
        {
            object obj18;
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth1 = myPlayer2.inventory.playerHealth;
            if (playerHealth1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = playerHealth1.Heal(this.healPerInterval, true);
        }
    }
    // RVA: 0x497DA0 VA: 0x180497DA0
    public void OnItemChanged(EItem item)
    {
        if (item != EItem.Beacon)
        {
            return;
        }
        this.RefreshStats(); return;
    }
    // RVA: 0x497DA0 VA: 0x180497DA0
    public void OnItemChanged(EItem arg1, bool arg2)
    {
        if (arg1 != EItem.Beacon)
        {
            return;
        }
        this.RefreshStats(); return;
    }
    // RVA: 0x497DB0 VA: 0x180497DB0
    public void RefreshStats()
    {
        ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;
        if (itemInventory.GetAmount(EItem.Beacon) <= 0)
        {
            this.gameObject.SetActive(false);
            return;
        }
        this.radius = 5f;
        this.healPerInterval = 1f;
        ItemBase item = itemInventory.GetItem(EItem.Beacon);
        if (item is ItemBeacon beacon)
        {
            this.radius = beacon.GetRadius();
            this.healPerInterval = beacon.GetHealingPerInterval();
        }
        this.transform.localScale = Vector3.one * this.radius;
    }
    // RVA: 0x392D60 VA: 0x180392D60
    public float GetRadius()
    {
        return this.radius;
    }
    // RVA: 0x497B70 VA: 0x180497B70
    public float GetHealAmount()
    {
        return this.healPerInterval;
    }
    // RVA: 0x498390 VA: 0x180498390
    public HealingZone() : base()
    {
        this.healInterval = 0.5f;
        this.defaultHealingPerInterval = 1.0f;
        {} return;
    }
}
