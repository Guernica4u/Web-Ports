using System.Collections;
using TMPro;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4959

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class ItemsHud : MonoBehaviour
{
    public GameObject prefab; // 0x20
    [global::System.NonSerialized] public Dictionary<EItem, ItemsHudElementPrefab> itemToPrefab; // 0x28
    // RVA: 0x53A4A0 VA: 0x18053A4A0
    public unsafe void Start()
    {
        if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
        {
            foreach (EItem item in MyPlayer.Instance.inventory.itemInventory.items.Keys)
            {
                this.OnItemAdded(item);
            }
        }
        ItemInventory.A_ItemAdded += this.OnItemAdded;
        ItemInventory.A_ItemRemoved += this.OnItemRemoved;
    }
    // RVA: 0x539E40 VA: 0x180539E40
    public void OnDestroy()
    {
        Action<EItem> action11 = ItemInventory.A_ItemAdded;
        Action<EItem> action12 = new Action<EItem>(this.OnItemAdded);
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
        Action<EItem, bool> action22 = new Action<EItem, bool>(this.OnItemRemoved);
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
    // RVA: 0x53A060 VA: 0x18053A060
    public void OnItemAdded(EItem item)
    {
        object obj19;
        if (this.itemToPrefab != null)
        {
            goto L_18053a2af;
        }
        var obj7 = this.itemToPrefab;
        L_18053a2ae:
        throw new NullReferenceException();
        L_18053a2af:
        if (!(this.itemToPrefab.ContainsKey(item)))
        {
            if (this.prefab == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.prefab;
            Transform transform1 = this.prefab.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform2);
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            ItemsHudElementPrefab itemsHudElementPrefab1 = gameObject2.GetComponent<ItemsHudElementPrefab>();
            if (itemsHudElementPrefab1 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject3 = itemsHudElementPrefab1.gameObject;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            gameObject3.SetActive(true);
            if (this.itemToPrefab == null)
            {
                throw new NullReferenceException();
            }
            this.itemToPrefab.Add(item, itemsHudElementPrefab1);
            if (DataManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            ItemData itemData1 = DataManager.Instance.GetItem(item);
            if (itemData1 == null)
            {
                throw new NullReferenceException();
            }
            RawImage rawImage1 = itemsHudElementPrefab1.icon;
            Texture texture1 = itemData1.GetIcon();
            if (rawImage1 == null)
            {
                throw new NullReferenceException();
            }
            rawImage1.texture = texture1;
        }
        if (this.itemToPrefab == null)
        {
            throw new NullReferenceException();
        }
        var obj17 = this.itemToPrefab[item];
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer1.inventory == null)
        {
            throw new NullReferenceException();
        }
        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
        if (itemInventory1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = itemInventory1.GetAmount(item);
        if (obj17 == null)
        {
            throw new NullReferenceException();
        }
        obj17.SetAmount(num1); return;
    }
    // RVA: 0x53A2C0 VA: 0x18053A2C0
    public void OnItemRemoved(EItem item, bool showEffect)
    {
        object obj5;
        if (this.itemToPrefab == null)
        {
            obj5 = this.itemToPrefab;
        }
        else
        {
            if (!(this.itemToPrefab.ContainsKey(item)))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj7;
                if (myPlayer1.inventory == null)
                {
                    obj7 = myPlayer1.inventory;
                }
                else
                {
                    ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                    if (itemInventory1 == null)
                    {
                        obj7 = myPlayer1.inventory;
                    }
                    else
                    {
                        int num1 = itemInventory1.GetAmount(item);
                        if (this.itemToPrefab == null)
                        {
                            obj5 = this.itemToPrefab;
                        }
                        else
                        {
                            object obj9 = null;
                            if (num1 > 0)
                            {
                                var obj10 = this.itemToPrefab[item];
                                MyPlayer myPlayer2 = MyPlayer.Instance;
                                if (myPlayer2 != null)
                                {
                                    if (myPlayer2.inventory == null)
                                    {
                                        obj7 = myPlayer2.inventory;
                                    }
                                    else
                                    {
                                        ItemInventory itemInventory2 = myPlayer2.inventory.itemInventory;
                                        if (itemInventory2 == null)
                                        {
                                            obj7 = myPlayer2.inventory;
                                        }
                                        else
                                        {
                                            int num2 = itemInventory2.GetAmount(item);
                                            if (obj10 != null)
                                            {
                                                obj10.SetAmount(num2); return;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                var obj13 = this.itemToPrefab[item];
                                if (this.itemToPrefab == null)
                                {
                                    obj5 = this.itemToPrefab;
                                }
                                else
                                {
                                    bool flag2 = this.itemToPrefab.Remove(item);
                                    if (obj13 != null)
                                    {
                                        GameObject gameObject1 = obj13.gameObject;
                                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                        UnityEngine.Object.Destroy(gameObject1);
                                        return;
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
    // RVA: 0x53A870 VA: 0x18053A870
    public ItemsHud() : base()
    {
        Dictionary<EItem, ItemsHudElementPrefab> dictionary21 = new Dictionary<EItem, ItemsHudElementPrefab>();
        this.itemToPrefab = dictionary21;
        {} return;
    }
}
