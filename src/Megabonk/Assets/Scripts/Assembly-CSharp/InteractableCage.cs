// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4782

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableCage : BaseInteractable
{
    public GameObject fx; // 0x58
    [global::System.NonSerialized] public bool done; // 0x60
    public AudioSource audioSource; // 0x68
    public GameObject monke; // 0x70
    public LocalizedString localizedString; // 0x78
    public MeshRenderer meshRenderer; // 0x80
    public BoxCollider collider; // 0x88
    // RVA: 0x4C60F0 VA: 0x1804C60F0 Slot: 4
    public override bool Interact()
    {
        object obj1;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.fx == null)
        {
            obj1 = this.fx;
        }
        else
        {
            Transform transform1 = this.fx.transform;
            if (transform1 != null)
            {
                global::WebPort.Raw.SetParent(transform1, null);
                if (this.fx == null)
                {
                    obj1 = this.fx;
                }
                else
                {
                    this.fx.SetActive(true);
                    if (this.collider == null)
                    {
                        obj1 = this.collider;
                    }
                    else
                    {
                        this.collider.enabled = false;
                        if (this.meshRenderer == null)
                        {
                            obj1 = this.meshRenderer;
                        }
                        else
                        {
                            this.meshRenderer.enabled = false;
                            if (this.audioSource == null)
                            {
                                obj1 = this.audioSource;
                            }
                            else
                            {
                                this.audioSource.Stop();
                                if (this.audioSource == null)
                                {
                                    obj1 = this.audioSource;
                                }
                                else
                                {
                                    this.audioSource.enabled = false;
                                    if (this.monke == null)
                                    {
                                        obj1 = this.monke;
                                    }
                                    else
                                    {
                                        this.monke.SetActive(true);
                                        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                                        bool flag1 = MyAchievements.TryUnlock("a_monke");
                                        return true;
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
    // RVA: 0x4C6040 VA: 0x1804C6040 Slot: 7
    public override bool CanInteract()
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
                else
                {
                    int num1 = itemInventory1.GetAmount(EItem.CageKey);
                    return num1 > 0;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C60D0 VA: 0x1804C60D0 Slot: 5
    public override string GetInteractString()
    {
        if (this.localizedString == null)
        {
            throw new NullReferenceException();
        }
        return this.localizedString.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C6040 VA: 0x1804C6040
    public bool HasKey()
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
                else
                {
                    int num1 = itemInventory1.GetAmount(EItem.CageKey);
                    return num1 > 0;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableCage() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
