using System.Collections;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4622

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class AuraAttacks : MonoBehaviour
{
    [global::System.NonSerialized] public Dictionary<EWeapon, ConstantAttack> auras; // 0x20
    public AegisAttack aegisAttack; // 0x28
    // RVA: 0x3322F0 VA: 0x1803322F0
    public void Awake()
    {
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action<WeaponBase> action15 = WeaponInventory.A_WeaponRemoved;
        Action<WeaponBase> action16 = new Action<WeaponBase>(this.OnWeaponRemoved);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<WeaponBase> action17 = delegate2 as Action<WeaponBase>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponRemoved = action17;
            Action<WeaponBase> action18 = delegate2 as Action<WeaponBase>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponRemoved = null;
        }
        Action<WeaponBase> action19 = WeaponInventory.A_WeaponToggled;
        Action<WeaponBase> action110 = new Action<WeaponBase>(this.OnWeaponToggle);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<WeaponBase> action111 = delegate3 as Action<WeaponBase>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponToggled = action111;
            Action<WeaponBase> action112 = delegate3 as Action<WeaponBase>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponToggled = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action113 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action114 = new Action<PlayerInventory>(this.OnInventoryInitialized);
        Delegate delegate4 = Delegate.Combine(action113, action114);
        if (delegate4 != null)
        {
            Action<PlayerInventory> action115 = delegate4 as Action<PlayerInventory>;
            if (action115 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action115;
            Action<PlayerInventory> action116 = delegate4 as Action<PlayerInventory>;
            if (action116 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x3326F0 VA: 0x1803326F0
    public void OnDestroy()
    {
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<WeaponBase> action13 = delegate1 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate1 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action<WeaponBase> action15 = WeaponInventory.A_WeaponRemoved;
        Action<WeaponBase> action16 = new Action<WeaponBase>(this.OnWeaponRemoved);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<WeaponBase> action17 = delegate2 as Action<WeaponBase>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponRemoved = action17;
            Action<WeaponBase> action18 = delegate2 as Action<WeaponBase>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponRemoved = null;
        }
        Action<WeaponBase> action19 = WeaponInventory.A_WeaponToggled;
        Action<WeaponBase> action110 = new Action<WeaponBase>(this.OnWeaponToggle);
        Delegate delegate3 = Delegate.Remove(action19, action110);
        if (delegate3 != null)
        {
            Action<WeaponBase> action111 = delegate3 as Action<WeaponBase>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponToggled = action111;
            Action<WeaponBase> action112 = delegate3 as Action<WeaponBase>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponToggled = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action113 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action114 = new Action<PlayerInventory>(this.OnInventoryInitialized);
        Delegate delegate4 = Delegate.Remove(action113, action114);
        if (delegate4 != null)
        {
            Action<PlayerInventory> action115 = delegate4 as Action<PlayerInventory>;
            if (action115 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action115;
            Action<PlayerInventory> action116 = delegate4 as Action<PlayerInventory>;
            if (action116 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x332AF0 VA: 0x180332AF0
    public void OnInventoryInitialized(PlayerInventory inventory)
    {
        this.Refresh(); return;
    }
    // RVA: 0x3332A0 VA: 0x1803332A0
    public void Start()
    {
        this.Refresh();
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        global::WebPort.Raw.SetParent(transform1, null); return;
    }
    // RVA: 0x333080 VA: 0x180333080
    public void Refresh()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            if (MyPlayer.Instance.inventory == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 != null)
            {
                object obj6;
                if (myPlayer3.inventory == null)
                {
                    obj6 = myPlayer3.inventory;
                }
                else
                {
                    WeaponInventory weaponInventory1 = myPlayer3.inventory.weaponInventory;
                    if (weaponInventory1 == null)
                    {
                        obj6 = myPlayer3.inventory;
                    }
                    else if (weaponInventory1.weapons == null)
                    {
                        obj6 = myPlayer3.inventory;
                        var obj8 = weaponInventory1.weapons;
                    }
                    else
                    {
                        var obj9 = (weaponInventory1.weapons.Values);
                        if (obj9 != null)
                        {
                            long num1;
                            var __e10712_0 = weaponInventory1.weapons.Values.GetEnumerator();
                            ;
                            ;
                            num1 = 0;
                            object obj14 = null;
                            try
                            {
                                while (true)
                                {
                                    if (!((bool)__e10712_0.MoveNext()))
                                    {
                                        break;
                                    }
                                    this.OnWeaponAdded(__e10712_0.Current);
                                }
                            }
                            catch (System.Exception __ex)
                            {
                                object obj15 = null;
                                throw;
                            }
                            object obj16 = null;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x332B00 VA: 0x180332B00
    public void OnWeaponAdded(WeaponBase weaponBase)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (MyPlayer.Instance.inventory == null)
            {
                return;
            }
            if (weaponBase != null)
            {
                object obj8;
                if (weaponBase.weaponData == null)
                {
                    obj8 = weaponBase.weaponData;
                }
                else
                {
                    object obj9;
                    object obj10;
                    if (!weaponBase.weaponData.isAura)
                    {
                        obj9 = weaponBase.weaponData;
                        return;
                    }
                    if (this.auras == null)
                    {
                        obj8 = weaponBase.weaponData;
                        obj10 = this.auras;
                    }
                    else
                    {
                        if (this.auras.ContainsKey(weaponBase.weaponData.eWeapon))
                        {
                            return;
                        }
                        if (weaponBase.weaponData == null)
                        {
                            obj8 = weaponBase.weaponData;
                        }
                        else
                        {
                            GameObject gameObject1 = weaponBase.weaponData.attack;
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
                            if (gameObject2 != null)
                            {
                                Transform transform1 = gameObject2.transform;
                                MyPlayer myPlayer2 = MyPlayer.Instance;
                                if (myPlayer2 != null)
                                {
                                    if (transform1 != null)
                                    {
                                        global::WebPort.Raw.SetParent(transform1, myPlayer2.feet);
                                        Transform transform2 = gameObject2.transform;
                                        Vector3 vector31 = Vector3.zero;
                                        Vector3 vector32 = Vector3.up * 0.01f + vector31;
                                        float real1 = Vector3.up.y * 0.01f + Vector3.zero.y;
                                        float real2 = Vector3.up.z * 0.01f + Vector3.zero.z;
                                        if (transform2 == null)
                                        {
                                            float real3 = Vector3.zero.y;
                                            float real4 = Vector3.zero.x;
                                        }
                                        else
                                        {
                                            object obj25;
                                            float real7 = (Vector3.up * 0.01f).x + vector31.x;
                                            Vector3 vector33 = Vector3.up * 0.01f + vector31;
                                            transform2.localPosition = new Vector3 { x = real7, y = real1, z = real2 };
                                            ConstantAttack constantAttack1 = gameObject2.GetComponent<ConstantAttack>();
                                            if (weaponBase.weaponData == null)
                                            {
                                                obj25 = weaponBase.weaponData;
                                            }
                                            else if (this.auras == null)
                                            {
                                                obj10 = this.auras;
                                                obj25 = weaponBase.weaponData;
                                            }
                                            else
                                            {
                                                this.auras.Add(weaponBase.weaponData.eWeapon, constantAttack1);
                                                if (constantAttack1 != null)
                                                {
                                                    constantAttack1.Set(weaponBase);
                                                    if (weaponBase.weaponData == null)
                                                    {
                                                        obj8 = weaponBase.weaponData;
                                                    }
                                                    else
                                                    {
                                                        if (weaponBase.weaponData.eWeapon != EWeapon.Aegis)
                                                        {
                                                            obj9 = weaponBase.weaponData;
                                                            return;
                                                        }
                                                        AegisAttack aegisAttack1 = gameObject2.GetComponent<AegisAttack>();
                                                        this.aegisAttack = aegisAttack1;
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x332E20 VA: 0x180332E20
    public void OnWeaponRemoved(WeaponBase weaponBase)
    {
        if (weaponBase != null)
        {
            object obj3;
            object obj4;
            if (weaponBase.weaponData == null)
            {
                obj3 = weaponBase.weaponData;
            }
            else if (this.auras == null)
            {
                obj4 = this.auras;
                obj3 = weaponBase.weaponData;
            }
            else
            {
                if (!(this.auras.ContainsKey(weaponBase.weaponData.eWeapon)))
                {
                    return;
                }
                if (weaponBase.weaponData == null)
                {
                    obj3 = weaponBase.weaponData;
                }
                else if (this.auras == null)
                {
                    obj4 = this.auras;
                    obj3 = weaponBase.weaponData;
                }
                else
                {
                    var obj5 = this.auras[weaponBase.weaponData.eWeapon];
                    if (obj5 != null)
                    {
                        GameObject gameObject1 = obj5.gameObject;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        UnityEngine.Object.Destroy(gameObject1);
                        if (weaponBase.weaponData == null)
                        {
                            obj3 = weaponBase.weaponData;
                        }
                        else if (this.auras == null)
                        {
                            obj4 = this.auras;
                            obj3 = weaponBase.weaponData;
                        }
                        else
                        {
                            bool flag2 = this.auras.Remove(weaponBase.weaponData.eWeapon);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x332F40 VA: 0x180332F40
    public void OnWeaponToggle(WeaponBase weaponBase)
    {
        if (weaponBase != null)
        {
            object obj3;
            object obj4;
            if (weaponBase.__field_enabled)
            {
                this.OnWeaponAdded(weaponBase); return;
            }
            else if (weaponBase.weaponData == null)
            {
                obj3 = weaponBase.weaponData;
            }
            else if (this.auras == null)
            {
                obj4 = this.auras;
                obj3 = weaponBase.weaponData;
            }
            else
            {
                if (!(this.auras.ContainsKey(weaponBase.weaponData.eWeapon)))
                {
                    return;
                }
                if (weaponBase.weaponData == null)
                {
                    obj3 = weaponBase.weaponData;
                }
                else if (this.auras == null)
                {
                    obj4 = this.auras;
                    obj3 = weaponBase.weaponData;
                }
                else
                {
                    var obj5 = this.auras[weaponBase.weaponData.eWeapon];
                    if (obj5 != null)
                    {
                        GameObject gameObject1 = obj5.gameObject;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        UnityEngine.Object.Destroy(gameObject1);
                        if (weaponBase.weaponData == null)
                        {
                            obj3 = weaponBase.weaponData;
                        }
                        else if (this.auras == null)
                        {
                            obj4 = this.auras;
                            obj3 = weaponBase.weaponData;
                        }
                        else
                        {
                            bool flag2 = this.auras.Remove(weaponBase.weaponData.eWeapon);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3332E0 VA: 0x1803332E0
    public void Update()
    {
        foreach (ConstantAttack constantAttack in this.auras.Values)
        {
            if (constantAttack.IsManualRotation()) continue;
            Vector3 up = MyPlayer.Instance.playerRenderer.transform.up;
            constantAttack.transform.up = up;
            constantAttack.transform.Rotate(up, MyTime.time * 20f * constantAttack.GetAuraRotationSpeed(), Space.World);
        }
    }
    // RVA: 0x3335C0 VA: 0x1803335C0
    public AuraAttacks() : base()
    {
        Dictionary<EWeapon, ConstantAttack> dictionary21 = new Dictionary<EWeapon, ConstantAttack>();
        this.auras = dictionary21;
        {} return;
    }
}
