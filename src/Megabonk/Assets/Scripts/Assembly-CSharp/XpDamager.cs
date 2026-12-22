using UnityEngine.Pool;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4800

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class XpDamager : MonoBehaviour
{
    public Pickup pickup; // 0x20
    [global::System.NonSerialized] public bool isEnabled; // 0x28
    [global::System.NonSerialized] public float damage; // 0x2c
    [global::System.NonSerialized] public float radius; // 0x30
    [global::System.NonSerialized] public Vector3 dir; // 0x34
    public static RaycastHit[] _hits; // static @0x0
    [global::System.NonSerialized] public Vector3 lastPos; // 0x40
    [global::System.NonSerialized] public Dictionary<Collider, float> enemyHitCooldowns; // 0x50
    [global::System.NonSerialized] public float hitCooldown; // 0x58
    public static string damageSource; // static @0x8
    public static DamageContainer reuseDc; // static @0x10
    // RVA: 0x4F65F0 VA: 0x1804F65F0
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else
            {
                ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else if (itemInventory1.items == null)
                {
                    obj2 = myPlayer1.inventory;
                    var obj4 = itemInventory1.items;
                }
                else
                {
                    bool flag1 = itemInventory1.items.ContainsKey(((global::Assets.Scripts.Inventory__Items__Pickups.Items.EItem)((int)(31))));
                    this.isEnabled = flag1;
                    RuntimeHelpers.RunClassConstructor(typeof(ItemShatteredWisdom).TypeHandle);
                    if (this.pickup == null)
                    {
                        obj2 = this.pickup;
                    }
                    else
                    {
                        float real1 = (float)(this.pickup.value) * ItemShatteredWisdom.damage;
                        this.damage = real1;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F5FC0 VA: 0x1804F5FC0
    public void Awake()
    {
        if (this.pickup == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action11 = this.pickup.A_ValueUpdated;
        Pickup pickup1 = this.pickup;
        Action<int> action12 = new Action<int>(this.OnValueUpdated);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            pickup1.A_ValueUpdated = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            pickup1.A_ValueUpdated = null;
        }
    }
    // RVA: 0x4F64F0 VA: 0x1804F64F0
    public void OnDestroy()
    {
        if (this.pickup == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action11 = this.pickup.A_ValueUpdated;
        Pickup pickup1 = this.pickup;
        Action<int> action12 = new Action<int>(this.OnValueUpdated);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            pickup1.A_ValueUpdated = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            pickup1.A_ValueUpdated = null;
        }
    }
    // RVA: 0x4F6730 VA: 0x1804F6730
    public void OnValueUpdated(int value)
    {
        RuntimeHelpers.RunClassConstructor(typeof(ItemShatteredWisdom).TypeHandle);
        if (this.pickup == null)
        {
            throw new NullReferenceException();
        }
        float real1 = (float)(this.pickup.value) * ItemShatteredWisdom.damage;
        this.damage = real1;
    }
    // RVA: 0x4F60C0 VA: 0x1804F60C0
    public void FixedUpdate()
    {
        if (!(this.isEnabled))
        {
            return;
        }
        this.StepMovement();
    }
    // RVA: 0x4F67D0 VA: 0x1804F67D0 Slot: 4
    public virtual void StepMovement()
    {
        this.dir = this.transform.position - this.lastPos;
        int hits = Physics.SphereCastNonAlloc(new Ray(this.transform.position, this.dir.normalized), this.radius, XpDamager._hits,
            this.dir.magnitude, (int)GameManager.Instance.whatIsEnemy);

        for (int i = 0; i < hits; i++)
        {
            this.HitEnemy(XpDamager._hits[i].collider);
        }

        this.lastPos = this.transform.position;
    }
    // RVA: 0x4F60E0 VA: 0x1804F60E0
    public void HitEnemy(Collider collider)
    {
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHit) && this.hitCooldown > MyTime.time - lastHit) return;

        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return;
        if (enemy.IsDead()) return;

        this.enemyHitCooldowns[collider] = MyTime.time;
        XpDamager.reuseDc = WeaponUtility.GetDamageContainer(XpDamager.reuseDc, this.damage, ItemShatteredWisdom.procCoefficient,
            XpDamager.damageSource, this.dir, enemy);
        enemy.DamageFromPlayerOther(XpDamager.reuseDc);

        EffectManager.Instance.EnemyHitEffect(this.transform.position, this.dir, enemy != null, EWeapon.None, null, true);
    }
    // RVA: 0x4F6C00 VA: 0x1804F6C00
    public XpDamager() : base()
    {
        this.radius = 0.4f;
        Dictionary<Collider, float> dictionary21 = new Dictionary<Collider, float>(256);
        this.enemyHitCooldowns = dictionary21;
        this.hitCooldown = 0.2f;
        {} return;
    }
    // RVA: 0x4F6A80 VA: 0x1804F6A80
    static XpDamager()
    {
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        RaycastHit[] raycastHitArray1 = new RaycastHit[EnemyManager.maxNumEnemiesPooled];
        XpDamager._hits = raycastHitArray1;
        Type type1 = typeof(EItem);
        string text1 = (EItem.ShatteredWisdom).ToString();
        XpDamager.damageSource = text1;
        string text2 = XpDamager.damageSource;
        DamageContainer damageContainer1 = new DamageContainer(1.0f, text2);
        XpDamager.reuseDc = damageContainer1;
    }
}
