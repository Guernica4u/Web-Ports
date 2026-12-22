using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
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
            Action action1 = ChestWindowUi.A_Close;
            Action action2 = new Action(this.OnChestWindowClose);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                ChestWindowUi.A_Close = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChestWindowUi.A_Close = null;
            }
        }
        // RVA: 0x4537D0 VA: 0x1804537D0
        public void OnDestroy()
        {
            base.OnDestroy();
            Action action1 = ChestWindowUi.A_Close;
            Action action2 = new Action(this.OnChestWindowClose);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                ChestWindowUi.A_Close = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChestWindowUi.A_Close = null;
            }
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
            unsafe
            {
                int num5;
                if (this.CanAfford())
                {
                    goto L_1804532a5;
                }
                if (AlwaysUi.Instance != null)
                {
                    goto L_1804532a7;
                }
                var obj7 = AlwaysUi.Instance;
                L_1804532a4:
                throw new NullReferenceException();
                L_1804532a7:
                UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
                string text1 = LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD");
                int num1 = UnityEngine.Device.Screen.width;
                int num2 = UnityEngine.Device.Screen.height;
                float real1 = (float)(num1) * 0.55f;
                float real2 = (float)(num2) * 0.55f;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                if (uiTextPopup1 == null)
                {
                    throw new NullReferenceException();
                }
                Color color1 = MyColorUtility.interactDisabledOutlineColor;
                float real4 = (float)(num2) * 0.55f;
                float real7 = 0.75f;
                uiTextPopup1.SetText(text1, new Vector3 { x = (float)(num1) * 0.55f, y = (float)(num2) * 0.55f, z = 0.0f }, color1, real7);
                float real5 = (float)(num2) * 0.55f;
                float real6 = (float)(num1) * 0.55f;
                num5 = 0;
                return unchecked((byte)(num5)) != 0;
                goto L_1804532a6;
                L_1804532a5:
                this.opening = true;
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.config == null)
                {
                    throw new NullReferenceException();
                }
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.config.cfGameSettings.skip_chest_animation == 1)
                {
                    ChestUtility.OpenChestNoAnimation(this.chestType);
                    this.OnChestWindowClose();
                }
                else
                {
                    if (UiManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                    EEncounter eEncounter1 = ChestUtility.ChestTypeToEncounter(this.chestType);
                    if (encounterWindows1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    encounterWindows1.AddEncounter(eEncounter1);
                }
                if (this.chestType != EChest.Free)
                {
                    if (this.chestType != EChest.FreeCrypt)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
                        Action action1 = InteractableChest.A_ChestBought;
                        if (action1 != null)
                        {
                            action1.Invoke();
                        }
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
                Action action2 = InteractableChest.A_ChestOpened;
                if (action2 != null)
                {
                    action2.Invoke();
                }
                num5 = 1;
                return unchecked((byte)(num5)) != 0;
                L_1804532a6: ;
            }
        }
        // RVA: 0x453990 VA: 0x180453990
        public void OpenChestImplementation()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj4;
                if (saveManager1.config == null)
                {
                    obj4 = saveManager1.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                    if (cfGameSettings1 != null)
                    {
                        if (saveManager1.config.cfGameSettings.skip_chest_animation == 1)
                        {
                            ChestUtility.OpenChestNoAnimation(this.chestType);
                            this.OnChestWindowClose(); return;
                        }
                        else if (UiManager.Instance == null)
                        {
                            obj4 = UiManager.Instance;
                        }
                        else
                        {
                            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                            EEncounter eEncounter1 = ChestUtility.ChestTypeToEncounter(this.chestType);
                            if (encounterWindows1 != null)
                            {
                                encounterWindows1.AddEncounter(eEncounter1); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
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
            bool flag1 = this.CanAfford();
            if (flag1)
            {
                int num1;
                if (this.chestType == EChest.Free)
                {
                    num1 = 0;
                }
                else if (this.chestType == EChest.FreeCrypt)
                {
                    num1 = 0;
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
                    int num2 = MoneyUtility.GetChestPrice();
                    num1 = num2;
                }
                object obj1 = (object)(num1);
                string text1 = string.Format("{0}<sprite name=gold></color>", obj1);
                return text1;
            }
            if (true == flag1)
            {

            }
            int num4;
            if (this.chestType == EChest.Free)
            {
                num4 = 0;
            }
            else if (this.chestType == EChest.FreeCrypt)
            {
                num4 = 0;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
                int num5 = MoneyUtility.GetChestPrice();
                num4 = num5;
            }
            object obj3 = (object)(num4);
            string text2 = string.Format("<color=red>{0}<sprite name=gold></color>", obj3);
            return text2;
        }
        // RVA: 0x452C40 VA: 0x180452C40
        public void FixedUpdate()
        {
            DetectInteractables detectInteractables1 = this.detectInteractables;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(detectInteractables1 == null))
            {
                if (!(this.CanAfford()))
                {
                    this.isHoveringAndCantAfford = true;
                }
                if (this.isHoveringAndCantAfford)
                {
                    if (this.CanAfford())
                    {
                        this.isHoveringAndCantAfford = false;
                        this.RefreshInteractable();
                    }
                }
            }
        }
        // RVA: 0x452CE0 VA: 0x180452CE0 Slot: 6
        public override Color GetColor()
        {
            Color __ret = default;
            if (this.CanAfford())
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                __ret = MyColorUtility.interactOutlineColor;
                return __ret;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            __ret = MyColorUtility.interactDisabledOutlineColor;
            return __ret;
        }
        // RVA: 0x452F50 VA: 0x180452F50
        public int GetPrice()
        {
            if (this.chestType == EChest.Free)
            {
                return 0;
            }
            if (this.chestType == EChest.FreeCrypt)
            {
                return 0;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            return MoneyUtility.GetChestPrice(); /* tail */
        }
        // RVA: 0x452B00 VA: 0x180452B00
        public bool CanAfford()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj2 = myPlayer1.inventory;
                }
                else
                {
                    int num1;
                    float real1;
                    if (this.chestType == EChest.Free)
                    {
                        num1 = 0;
                        real1 = myPlayer1.inventory.__field_gold;
                    }
                    else if (this.chestType == EChest.FreeCrypt)
                    {
                        num1 = 0;
                        real1 = myPlayer1.inventory.__field_gold;
                    }
                    else
                    {
                        float real2 = myPlayer1.inventory.__field_gold;
                        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
                        int num2 = MoneyUtility.GetChestPrice();
                        num1 = num2;
                        real1 = real2;
                    }
                    return (real1 >= (float)(num1)) == true;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x453AA0 VA: 0x180453AA0 Slot: 8
        public override bool ShowInDebug()
        {
            return this.isShownInDebug;
        }
        // RVA: 0x452D90 VA: 0x180452D90 Slot: 9
        public override string GetDebugName()
        {
            if (this.isInCrypt)
            {
                RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
                return InteractableChest.debugNameCrypt;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            return InteractableChest.debugName;
        }
        // RVA: 0x453900 VA: 0x180453900
        public void OnDisable()
        {
            unsafe
            {
                if (this.ShowInDebug())
                {
                    if (!(this.opening))
                    {
                        Action<string> action11 = BaseInteractable.A_DebugDisable;
                        if (action11 != null)
                        {
                            Action<string> action12 = BaseInteractable.A_DebugDisable;
                            string text1 = this.GetDebugName();
                            action12.Invoke(text1);
                        }
                    }
                }
                return;
            }
        }
        // RVA: 0x452BD0 VA: 0x180452BD0 Slot: 7
        public override bool CanInteract()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                return false;
            }
            return base.CanInteract(); /* tail */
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
