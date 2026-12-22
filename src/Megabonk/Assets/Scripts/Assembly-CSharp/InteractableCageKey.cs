// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4783

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractableCageKey : BaseInteractable
{
    public GameObject fx; // 0x58
    [global::System.NonSerialized] public bool done; // 0x60
    public EItem eItem; // 0x64
    // RVA: 0x4C5F30 VA: 0x1804C5F30 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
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
                else
                {
                    object obj4;
                    itemInventory1.AddItem(this.eItem);
                    if (this.fx == null)
                    {
                        obj4 = this.fx;
                    }
                    else
                    {
                        Transform transform1 = this.fx.transform;
                        if (transform1 != null)
                        {
                            global::WebPort.Raw.SetParent(transform1, null);
                            if (this.fx == null)
                            {
                                obj4 = this.fx;
                            }
                            else
                            {
                                this.fx.SetActive(true);
                                GameObject gameObject1 = this.gameObject;
                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                UnityEngine.Object.Destroy(gameObject1);
                                return true;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C5EC0 VA: 0x1804C5EC0 Slot: 5
    public override string GetInteractString()
    {
        if (DataManager.Instance == null)
        {
            DataManager dataManager1 = DataManager.Instance;
        }
        else
        {
            ItemData itemData1 = DataManager.Instance.GetItem(this.eItem);
            if (itemData1 != null)
            {
                string text1 = itemData1.GetName();
                return text1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableCageKey() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
