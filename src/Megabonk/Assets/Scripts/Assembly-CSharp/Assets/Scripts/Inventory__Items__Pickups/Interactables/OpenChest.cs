using System.Collections;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.Localization;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5692

using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{

    public partial class OpenChest : MonoBehaviour
    {
        public EChest chestType; // 0x20
        [global::System.NonSerialized] public float delay; // 0x24
        [global::System.NonSerialized] public float readyForPickupTime; // 0x28
        [global::System.NonSerialized] public bool pickedup; // 0x2c
        public static Action A_Open; // static @0x0
        // RVA: 0x46B720 VA: 0x18046B720
        public void Awake()
        {
            this.readyForPickupTime = MyTime.time + this.delay;
        }
        // RVA: 0x46B7F0 VA: 0x18046B7F0
        public void OnTriggerStay(Collider other)
        {
            if (this.pickedup) return;
            if (MyTime.time <= this.readyForPickupTime) return;
            if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;
            if (SaveManager.__field_Instance.config.cfGameSettings.skip_chest_animation == 1)
            {
                ChestUtility.OpenChestNoAnimation(this.chestType);
            }
            else
            {
                UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(this.chestType));
            }
            this.gameObject.SetActive(false);
            if (OpenChest.A_Open != null)
            {
                OpenChest.A_Open();
            }
        }
        // RVA: 0x46B780 VA: 0x18046B780
        public bool CanPickup()
        {
            if (this.pickedup) return false;
            return MyTime.time > this.readyForPickupTime;
        }
        // RVA: 0x46B9F0 VA: 0x18046B9F0
        public OpenChest() : base()
        {
            this.delay = 0.6f;
            {} return;
        }
    }
}
