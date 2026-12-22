using System.Collections;
using System.Linq;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Managers;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.HUD;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5688

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Device;
using Utility;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Chests
{

    public partial class InteractableChest : BaseInteractable
    {
        public EChest chestType; // 0x58
        [global::System.NonSerialized] public float rotation; // 0x5c
        public Transform icon; // 0x60
        public static Action A_ChestBought; // static @0x0
        public static Action A_ChestOpened; // static @0x8
        [global::System.NonSerialized] public bool opening; // 0x68
        [global::System.NonSerialized] public bool isHoveringAndCantAfford; // 0x69
        public bool isInCrypt; // 0x6a
        public bool isShownInDebug; // 0x6b
        public static string debugName; // static @0x10
        public static string debugNameCrypt; // static @0x18
        // RVA: 0x4529D0 VA: 0x1804529D0
        public void Awake()
        {
            ChestWindowUi.A_Close += this.OnChestWindowClose;
        }
        // RVA: 0x4537D0 VA: 0x1804537D0
        public void OnDestroy()
        {
            base.OnDestroy();
            ChestWindowUi.A_Close -= this.OnChestWindowClose;
        }
        // RVA: 0x453AB0 VA: 0x180453AB0
        public void Start()
        {
            base.Start();
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                this.gameObject.SetActive(false);
            }
            if (this.chestType == EChest.FreeCrypt) return;
            this.transform.Rotate(new Vector3(0f, 0f, (float)UnityEngine.Random.Range(0, 360)), Space.Self);
            this.transform.Rotate(new Vector3(
                UnityEngine.Random.Range(-this.rotation, this.rotation),
                UnityEngine.Random.Range(-this.rotation, this.rotation),
                UnityEngine.Random.Range(-this.rotation, this.rotation)), Space.Self);
            this.icon.rotation = Quaternion.LookRotation(Vector3.up);
        }
        // RVA: 0x452FB0 VA: 0x180452FB0 Slot: 4
        public override bool Interact()
        {
            if (!this.CanAfford())
            {
                AlwaysUi.Instance.UiTextPopup.SetText(
                    LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"),
                    new Vector3(UnityEngine.Device.Screen.width * 0.55f, UnityEngine.Device.Screen.height * 0.55f, 0f),
                    MyColorUtility.interactDisabledOutlineColor, 0.75f);
                return false;
            }
            this.opening = true;
            if (SaveManager.__field_Instance.config.cfGameSettings.skip_chest_animation == 1)
            {
                ChestUtility.OpenChestNoAnimation(this.chestType);
                this.OnChestWindowClose();
            }
            else
            {
                UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(this.chestType));
            }
            if (this.chestType != EChest.Free && this.chestType != EChest.FreeCrypt)
            {
                if (InteractableChest.A_ChestBought != null)
                {
                    InteractableChest.A_ChestBought();
                }
            }
            if (InteractableChest.A_ChestOpened != null)
            {
                InteractableChest.A_ChestOpened();
            }
            return true;
        }
        // RVA: 0x453990 VA: 0x180453990
        public void OpenChestImplementation()
        {
            if (SaveManager.__field_Instance.config.cfGameSettings.skip_chest_animation == 1)
            {
                ChestUtility.OpenChestNoAnimation(this.chestType);
                this.OnChestWindowClose();
                return;
            }
            UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(this.chestType));
        }
        // RVA: 0x4532B0 VA: 0x1804532B0
        public void OnChestWindowClose()
        {
            if (!this.opening) return;
            bool freeOpen = false;
            ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;
            if (itemInventory.items.ContainsKey(EItem.Key))
            {
                ItemKey itemKey = (ItemKey)itemInventory.items[EItem.Key];
                if (itemKey.currentChance > MyRandom.random.NextDouble())
                {
                    UnityEngine.Object.Instantiate(EffectManager.Instance.wuiFreeChest,
                        this.transform.position + Vector3.up * 1.5f, Quaternion.identity);
                    freeOpen = true;
                }
            }
            if (!freeOpen)
            {
                int price = (this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt) ? 0 : MoneyUtility.GetChestPrice();
                MyPlayer.Instance.inventory.ChangeGold(-price);
            }
            if (this.chestType != EChest.Free && this.chestType != EChest.FreeCrypt && !freeOpen)
            {
                MoneyUtility.chestsPurchased++;
                Action a = MoneyUtility.A_ChestPriceIncreased;
                if (a != null) a();
            }
            UnityEngine.Object.Destroy(this.gameObject);
        }
        // RVA: 0x452E20 VA: 0x180452E20 Slot: 5
        public override string GetInteractString()
        {
            bool canAfford = this.CanAfford();
            int price = this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt
                ? 0 : MoneyUtility.GetChestPrice();
            if (canAfford)
            {
                return string.Format("{0}<sprite name=gold></color>", price);
            }
            return string.Format("<color=red>{0}<sprite name=gold></color>", price);
        }
        // RVA: 0x452C40 VA: 0x180452C40
        public void FixedUpdate()
        {
            if (this.detectInteractables == null) return;
            if (!this.CanAfford())
            {
                this.isHoveringAndCantAfford = true;
            }
            if (this.isHoveringAndCantAfford && this.CanAfford())
            {
                this.isHoveringAndCantAfford = false;
                this.RefreshInteractable();
            }
        }
        // RVA: 0x452CE0 VA: 0x180452CE0 Slot: 6
        public override Color GetColor()
        {
            return this.CanAfford() ? MyColorUtility.interactOutlineColor : MyColorUtility.interactDisabledOutlineColor;
        }
        // RVA: 0x452F50 VA: 0x180452F50
        public int GetPrice()
        {
            if (this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt)
            {
                return 0;
            }
            return MoneyUtility.GetChestPrice();
        }
        // RVA: 0x452B00 VA: 0x180452B00
        public bool CanAfford()
        {
            int price = this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt
                ? 0 : MoneyUtility.GetChestPrice();
            return MyPlayer.Instance.inventory.__field_gold >= (float)price;
        }
        // RVA: 0x453AA0 VA: 0x180453AA0 Slot: 8
        public override bool ShowInDebug()
        {
            return this.isShownInDebug;
        }
        // RVA: 0x452D90 VA: 0x180452D90 Slot: 9
        public override string GetDebugName()
        {
            return this.isInCrypt ? InteractableChest.debugNameCrypt : InteractableChest.debugName;
        }
        // RVA: 0x453900 VA: 0x180453900
        public void OnDisable()
        {
            if (this.ShowInDebug() && !this.opening)
            {
                if (BaseInteractable.A_DebugDisable != null)
                {
                    BaseInteractable.A_DebugDisable(this.GetDebugName());
                }
            }
        }
        // RVA: 0x452BD0 VA: 0x180452BD0 Slot: 7
        public override bool CanInteract()
        {
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                return false;
            }
            return base.CanInteract();
        }
        // RVA: 0x453D80 VA: 0x180453D80
        public InteractableChest() : base()
        {
            this.rotation = 10.0f;
            this.isShownInDebug = true;
        }
        // RVA: 0x453CD0 VA: 0x180453CD0
        static InteractableChest()
        {
            InteractableChest.debugName = "Chests";
            InteractableChest.debugNameCrypt = "Crypt Chests";
        }
    }
}
