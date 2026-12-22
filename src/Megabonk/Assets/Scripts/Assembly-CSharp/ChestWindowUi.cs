using System.Linq;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Utility;
using UnityEngine.Localization;
using UnityEngine.UI;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5012

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ChestWindowUi : BaseEncounterWindow
{
    public TextMeshProUGUI t_itemName; // 0x20
    public TextMeshProUGUI t_itemDesc; // 0x28
    public TextMeshProUGUI t_itemRarity; // 0x30
    public ChestOpening chestOpening; // 0x38
    public LevelupScreen levelupScreen; // 0x40
    public MyButtonOffersUtility b_banish; // 0x48
    public MyButton b_open; // 0x50
    public MyButton b_leave; // 0x58
    public MyButton b_take; // 0x60
    public ItemData itemData; // 0x68
    public Window window; // 0x70
    public static Action A_Open; // static @0x0
    public static Action A_Close; // static @0x8
    [global::System.NonSerialized] public EChest chestType; // 0x78
    // RVA: 0x54BB70 VA: 0x18054BB70
    public void Awake()
    {
        ChestOpening.A_ChestFinished += this.OpeningFinished;
    }
    // RVA: 0x54C2D0 VA: 0x18054C2D0
    public void OnDestroy()
    {
        ChestOpening.A_ChestFinished -= this.OpeningFinished;
    }
    // RVA: 0x54C5A0 VA: 0x18054C5A0 Slot: 4
    public override void Open(EEncounter encounterType)
    {
        this.chestOpening.gameObject.SetActive(true);
        this.gameObject.SetActive(true);
        this.chestType = ChestUtility.EncounterToChestType(encounterType);
        this.chestOpening.SetChest(this.chestType);
        this.b_take.gameObject.SetActive(false);
        this.b_leave.gameObject.SetActive(false);
        this.b_open.gameObject.SetActive(false);
        this.b_banish.gameObject.SetActive(false);
        this.t_itemName.CrossFadeAlpha(0f, 0f, true);
        this.t_itemDesc.CrossFadeAlpha(0f, 0f, true);
        this.t_itemRarity.CrossFadeAlpha(0f, 0f, true);
        ControllerShaker.Shake(0, 0.4f, 0.35f);
        this.Invoke("ShowOpenButton", 0.35f);
        if (ChestWindowUi.A_Open != null)
        {
            ChestWindowUi.A_Open();
        }
    }
    // RVA: 0x54CA40 VA: 0x18054CA40
    public void ShowOpenButton()
    {
        this.b_open.gameObject.SetActive(true);
    }
    // RVA: 0x54C230 VA: 0x18054C230 Slot: 5
    public override void OnClose()
    {
        this.gameObject.SetActive(false);
        MyInputManager.RefreshHorizontalNavigationForChests(false);
        if (ChestWindowUi.A_Close != null)
        {
            ChestWindowUi.A_Close();
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void ChooseOffer(int index)
    {
    }
    // RVA: 0x54C7D0 VA: 0x18054C7D0
    public void OpeningFinished(ItemData unused)
    {
        this.b_take.gameObject.SetActive(true);
        this.b_banish.gameObject.SetActive(true);
        if (this.levelupScreen != null)
        {
            this.b_banish.SetAmount(MyPlayer.Instance.inventory.banishes,
                this.levelupScreen.GetShopToolPrice(MyPlayer.Instance.inventory.banishesUsed));
            ButtonManager.ForceHoverButton(this.b_take.GetComponent<MyButton>());
            ControllerShaker.StopShakes();
            ControllerShaker.Shake(0, 0.7f, 0.25f);
            this.StartCoroutine(this.AnimateText());
        }
    }
    // RVA: 0x54BB00 VA: 0x18054BB00
    public IEnumerator AnimateText()
    {
        ChestWindowUi._AnimateText_d__21 obj3 = (global::ChestWindowUi._AnimateText_d__21)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChestWindowUi._AnimateText_d__21));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x54BA80 VA: 0x18054BA80
    public IEnumerator AnimateSingleTextObject(TextMeshProUGUI text, float fadeTime)
    {
        ChestWindowUi._AnimateSingleTextObject_d__22 obj5 = (global::ChestWindowUi._AnimateSingleTextObject_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChestWindowUi._AnimateSingleTextObject_d__22));
        obj5.__1__state = 0;
        obj5.text = text;
        obj5.fadeTime = fadeTime;
        return obj5;
    }
    // RVA: 0x54C400 VA: 0x18054C400
    public void OpenButton()
    {
        try
        {
            this.itemData = ItemUtility.GetRandomChestItem(this.chestType, PlayerStats.GetStat(EStat.Luck));
        }
        catch (Exception ex)
        {
            Debug.LogError(ex.Message);
            this.itemData = DataManager.Instance.unsortedItems[0];
        }
        this.chestOpening.OpenChest(this.itemData);
        this.b_open.gameObject.SetActive(false);
        ButtonManager.SetNull();
        SelectionArrow.Instance.Hide();
        MyInputManager.RefreshHorizontalNavigationForChests(true);
    }
    // RVA: 0x54CA70 VA: 0x18054CA70
    public void TakeButton()
    {
        MyPlayer.Instance.inventory.itemInventory.AddItem(this.itemData.eItem);
        UiManager.Instance.encounterWindows.RewardFinished();
    }
    // RVA: 0x54BFF0 VA: 0x18054BFF0
    public void DiscardButton()
    {
        UnityEngine.Object.Instantiate(EffectManager.Instance.chestDiscard,
            MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f,
            Quaternion.identity);
        UiManager.Instance.encounterWindows.RewardFinished();
    }
    // RVA: 0x54BCA0 VA: 0x18054BCA0
    public void BanishButton()
    {
        if (MyPlayer.Instance.inventory.banishes > 0)
        {
            int price = this.levelupScreen.GetShopToolPrice(this.levelupScreen.GetBanishesUsed());
            if ((float)price <= MyPlayer.Instance.inventory.__field_gold)
            {
                MyPlayer.Instance.inventory.ChangeGold(-price);
                RunUnlockables.BanishItem(this.itemData);
                this.levelupScreen.DecrementBanishes();
                UiManager.Instance.encounterWindows.RewardFinished();
                EffectManager.Instance.BanishItem(this.itemData);
                return;
            }
        }
        AlwaysUi.Instance.UiTextPopup.SetText(
            LocalizationUtility.GetLocalizedString("PopupText", "NO_BANISHES"),
            this.b_banish.transform.position, Color.white, 1f);
    }
    // RVA: 0x352DB0 VA: 0x180352DB0
    public ChestWindowUi() : base()
    {
    }

    // iterator state machine for AnimateSingleTextObject (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateSingleTextObject_d__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public TextMeshProUGUI text; // 0x20
        public float fadeTime; // 0x28
        public float _timer_5__2; // 0x2c
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _AnimateSingleTextObject_d__22(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x55D6E0 VA: 0x18055D6E0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                this.text.CrossFadeAlpha(1f, this.fadeTime, true);
                this._timer_5__2 = 0f;
            }
            else if (state == 2)
            {
                this.__1__state = -1;
            }
            else
            {
                return false;
            }

            if (this.fadeTime > this._timer_5__2)
            {
                this._timer_5__2 += Time.deltaTime;
                float t = Mathf.Clamp01(this._timer_5__2 / this.fadeTime);
                this.text.transform.localScale = Vector3.Lerp(Vector3.one * 1.25f, Vector3.one, Mathf.Clamp01(Easing.InCirc(t)));
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
            this.text.transform.localScale = Vector3.one;
            return false;
        }
        // RVA: 0x55DA00 VA: 0x18055DA00 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for AnimateText (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateText_d__21 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ChestWindowUi __4__this; // 0x20
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _AnimateText_d__21(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x55DA40 VA: 0x18055DA40 Slot: 6
        bool IEnumerator.MoveNext()
        {
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    this.__4__this.t_itemName.text = this.__4__this.itemData.GetName();
                    this.__4__this.t_itemDesc.text = this.__4__this.itemData.GetDescription();
                    this.__4__this.t_itemRarity.text = LocalizationUtility.GetRarity(this.__4__this.itemData.rarity);
                    this.__4__this.t_itemRarity.color = MyColorUtility.GetItemRarityColor(this.__4__this.itemData.rarity);
                    this.__4__this.StartCoroutine(this.__4__this.AnimateSingleTextObject(this.__4__this.t_itemRarity, 0.35f));
                    this.__4__this.StartCoroutine(this.__4__this.AnimateSingleTextObject(this.__4__this.t_itemName, 0.35f));
                    this.__2__current = new WaitForSeconds(0.25f);
                    this.__1__state = 1;
                    return true;
                case 1:
                    this.__1__state = -1;
                    this.__2__current = this.__4__this.StartCoroutine(this.__4__this.AnimateSingleTextObject(this.__4__this.t_itemDesc, 0.35f));
                    this.__1__state = 2;
                    return true;
                default:
                    this.__1__state = -1;
                    return false;
            }
        }
        // RVA: 0x55DCE0 VA: 0x18055DCE0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
