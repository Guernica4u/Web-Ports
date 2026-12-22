// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4716

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ToxicBarrelEffect : MonoBehaviour
{
    public EffectPlayer effectPlayer; // 0x20
    // RVA: 0x49F6B0 VA: 0x18049F6B0
    public void Awake()
    {
        Action<float> action11 = ItemToxicBarrel.A_OnUse;
        Action<float> action12 = new Action<float>(this.OnUse);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<float> action13 = delegate1 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ItemToxicBarrel.A_OnUse = action13;
            Action<float> action14 = delegate1 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemToxicBarrel.A_OnUse = null;
        }
        Action<ItemBase> action15 = ItemBase.A_ItemAdded;
        Action<ItemBase> action16 = new Action<ItemBase>(this.Refresh);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<ItemBase> action17 = delegate2 as Action<ItemBase>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            ItemBase.A_ItemAdded = action17;
            Action<ItemBase> action18 = delegate2 as Action<ItemBase>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemBase.A_ItemAdded = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action19 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action110 = new Action<PlayerInventory>(this.OnInventory);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action111 = delegate3 as Action<PlayerInventory>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action111;
            Action<PlayerInventory> action112 = delegate3 as Action<PlayerInventory>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x49F9E0 VA: 0x18049F9E0
    public void OnDestroy()
    {
        Action<float> action11 = ItemToxicBarrel.A_OnUse;
        Action<float> action12 = new Action<float>(this.OnUse);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<float> action13 = delegate1 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ItemToxicBarrel.A_OnUse = action13;
            Action<float> action14 = delegate1 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemToxicBarrel.A_OnUse = null;
        }
        Action<ItemBase> action15 = ItemBase.A_ItemAdded;
        Action<ItemBase> action16 = new Action<ItemBase>(this.Refresh);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<ItemBase> action17 = delegate2 as Action<ItemBase>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            ItemBase.A_ItemAdded = action17;
            Action<ItemBase> action18 = delegate2 as Action<ItemBase>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemBase.A_ItemAdded = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action19 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action110 = new Action<PlayerInventory>(this.OnInventory);
        Delegate delegate3 = Delegate.Remove(action19, action110);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action111 = delegate3 as Action<PlayerInventory>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action111;
            Action<PlayerInventory> action112 = delegate3 as Action<PlayerInventory>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x49FD10 VA: 0x18049FD10
    public void Start()
    {
        this.Refresh(null); return;
    }
    // RVA: 0x49FD10 VA: 0x18049FD10
    public void OnInventory(PlayerInventory inv)
    {
        this.Refresh(null); return;
    }
    // RVA: 0x49FD20 VA: 0x18049FD20
    public void Refresh(ItemBase obj)
    {
        object obj2;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            return;
        }
        if (myPlayer1.inventory == null)
        {
            obj2 = myPlayer1.inventory;
            return;
        }
        if (myPlayer1.inventory.itemInventory == null)
        {
            obj2 = myPlayer1.inventory;
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            object obj6;
            if (myPlayer2.inventory == null)
            {
                obj6 = myPlayer2.inventory;
            }
            else
            {
                ItemInventory itemInventory1 = myPlayer2.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    obj6 = myPlayer2.inventory;
                }
                else
                {
                    int num1 = itemInventory1.GetAmount(EItem.ToxicBarrel);
                    if (this.effectPlayer == null)
                    {
                        var obj8 = this.effectPlayer;
                    }
                    else
                    {
                        GameObject gameObject1 = this.effectPlayer.gameObject;
                        if (gameObject1 != null)
                        {
                            gameObject1.SetActive((num1 > 0));
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x498A20 VA: 0x180498A20
    public void OnUse(float radius)
    {
        object obj5;
        if (this.effectPlayer == null)
        {
            obj5 = this.effectPlayer;
        }
        else
        {
            Transform transform1 = this.effectPlayer.transform;
            float real1 = (radius * Vector3.one).x;
            float real2 = radius * Vector3.one.y;
            float real3 = radius * Vector3.one.z;
            if (transform1 != null)
            {
                float real7 = radius * Vector3.one.z;
                transform1.localScale = new Vector3 { x = real1, y = real2, z = real3 };
                if (this.effectPlayer == null)
                {
                    obj5 = this.effectPlayer;
                }
                else
                {
                    this.effectPlayer.Play(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ToxicBarrelEffect() : base()
    {
        {} return;
    }
}
