// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4780

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractableBananarang : BaseInteractable
{
    public GameObject fx; // 0x58
    [global::System.NonSerialized] public bool done; // 0x60
    // RVA: 0x4C4ED0 VA: 0x1804C4ED0 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag1 = MyAchievements.TryUnlock("a_bananarang");
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            PlayerInventory playerInventory1;
            object obj5;
            if (myPlayer1.inventory == null)
            {
                playerInventory1 = myPlayer1.inventory;
            }
            else if (DataManager.Instance == null)
            {
                obj5 = DataManager.Instance;
                playerInventory1 = myPlayer1.inventory;
            }
            else
            {
                WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
                WeaponData weaponData1 = DataManager.Instance.GetWeapon(EWeapon.Bananarang);
                if (weaponInventory1 != null)
                {
                    weaponInventory1.AddWeapon(weaponData1, null);
                    if (this.fx == null)
                    {
                        obj5 = this.fx;
                    }
                    else
                    {
                        Transform transform1 = this.fx.transform;
                        if (transform1 != null)
                        {
                            global::WebPort.Raw.SetParent(transform1, null);
                            if (this.fx == null)
                            {
                                obj5 = this.fx;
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
    // RVA: 0x4C4E80 VA: 0x1804C4E80 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "BANANARANG"); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableBananarang() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
