using System.Linq;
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
        Action<ItemData> action11 = ChestOpening.A_ChestFinished;
        Action<ItemData> action12 = new Action<ItemData>(this.OpeningFinished);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<ItemData> action13 = delegate1 as Action<ItemData>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ChestOpening.A_ChestFinished = action13;
            Action<ItemData> action14 = delegate1 as Action<ItemData>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChestOpening.A_ChestFinished = null;
        }
    }
    // RVA: 0x54C2D0 VA: 0x18054C2D0
    public void OnDestroy()
    {
        Action<ItemData> action11 = ChestOpening.A_ChestFinished;
        Action<ItemData> action12 = new Action<ItemData>(this.OpeningFinished);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<ItemData> action13 = delegate1 as Action<ItemData>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ChestOpening.A_ChestFinished = action13;
            Action<ItemData> action14 = delegate1 as Action<ItemData>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChestOpening.A_ChestFinished = null;
        }
    }
    // RVA: 0x54C5A0 VA: 0x18054C5A0 Slot: 4
    public override void Open(EEncounter encounterType)
    {
        unsafe
        {
            object obj3;
            if (this.chestOpening == null)
            {
                obj3 = this.chestOpening;
            }
            else
            {
                GameObject gameObject1 = this.chestOpening.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(true);
                    GameObject gameObject2 = this.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true);
                        EChest eChest1 = ChestUtility.EncounterToChestType(encounterType);
                        this.chestType = eChest1;
                        if (this.chestOpening == null)
                        {
                            obj3 = this.chestOpening;
                        }
                        else
                        {
                            this.chestOpening.SetChest(eChest1);
                            if (this.b_take == null)
                            {
                                obj3 = this.b_take;
                            }
                            else
                            {
                                GameObject gameObject3 = this.b_take.gameObject;
                                if (gameObject3 != null)
                                {
                                    gameObject3.SetActive(false);
                                    if (this.b_leave == null)
                                    {
                                        obj3 = this.b_leave;
                                    }
                                    else
                                    {
                                        GameObject gameObject4 = this.b_leave.gameObject;
                                        if (gameObject4 != null)
                                        {
                                            gameObject4.SetActive(false);
                                            if (this.b_open == null)
                                            {
                                                obj3 = this.b_open;
                                            }
                                            else
                                            {
                                                GameObject gameObject5 = this.b_open.gameObject;
                                                if (gameObject5 != null)
                                                {
                                                    gameObject5.SetActive(false);
                                                    if (this.b_banish == null)
                                                    {
                                                        obj3 = this.b_banish;
                                                    }
                                                    else
                                                    {
                                                        GameObject gameObject6 = this.b_banish.gameObject;
                                                        if (gameObject6 != null)
                                                        {
                                                            gameObject6.SetActive(false);
                                                            if (this.t_itemName == null)
                                                            {
                                                                obj3 = this.t_itemName;
                                                            }
                                                            else
                                                            {
                                                                this.t_itemName.CrossFadeAlpha(0f, 0f, true);
                                                                if (this.t_itemDesc == null)
                                                                {
                                                                    obj3 = this.t_itemDesc;
                                                                }
                                                                else
                                                                {
                                                                    this.t_itemDesc.CrossFadeAlpha(0f, 0f, true);
                                                                    if (this.t_itemRarity == null)
                                                                    {
                                                                        obj3 = this.t_itemRarity;
                                                                    }
                                                                    else
                                                                    {
                                                                        this.t_itemRarity.CrossFadeAlpha(0f, 0f, true);
                                                                        ControllerShaker.Shake(0, 0.4f, 0.35f);
                                                                        this.Invoke("ShowOpenButton", 0.35f);
                                                                        if (ChestWindowUi.A_Open == null)
                                                                        {
                                                                            Action action1 = ChestWindowUi.A_Open;
                                                                        }
                                                                        else
                                                                        {
                                                                            ChestWindowUi.A_Open.Invoke();
                                                                        }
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
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x54CA40 VA: 0x18054CA40
    public void ShowOpenButton()
    {
        if (this.b_open == null)
        {
            MyButton myButton1 = this.b_open;
        }
        else
        {
            GameObject gameObject1 = this.b_open.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54C230 VA: 0x18054C230 Slot: 5
    public override void OnClose()
    {
        unsafe
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            MyInputManager.RefreshHorizontalNavigationForChests(false);
            if (ChestWindowUi.A_Close == null)
            {
                return;
            }
            ChestWindowUi.A_Close.Invoke();
            return;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void ChooseOffer(int index)
    {
    }
    // RVA: 0x54C7D0 VA: 0x18054C7D0
    public void OpeningFinished(ItemData unused)
    {
        object obj7;
        if (this.b_take == null)
        {
            obj7 = this.b_take;
        }
        else
        {
            GameObject gameObject1 = this.b_take.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                if (this.b_banish == null)
                {
                    obj7 = this.b_banish;
                }
                else
                {
                    GameObject gameObject2 = this.b_banish.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true);
                        if (this.levelupScreen != null)
                        {
                            MyButtonOffersUtility myButtonOffersUtility1 = this.b_banish;
                            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                            MyPlayer myPlayer1 = MyPlayer.Instance;
                            if (myPlayer1 != null)
                            {
                                object obj12;
                                if (myPlayer1.inventory == null)
                                {
                                    obj12 = myPlayer1.inventory;
                                }
                                else if (this.levelupScreen == null)
                                {
                                    obj12 = myPlayer1.inventory;
                                }
                                else
                                {
                                    int num1 = myPlayer1.inventory.banishes;
                                    LevelupScreen obj14;
                                    if (1 != 0)
                                    {
                                        PlayerInventory playerInventory1 = myPlayer1.inventory;
                                        obj14 = this.levelupScreen;
                                    }
                                    else
                                    {
                                        LevelupScreen levelupScreen1 = this.levelupScreen;
                                        obj14 = levelupScreen1;
                                    }
                                    MyPlayer myPlayer2 = MyPlayer.Instance;
                                    if (myPlayer2 != null)
                                    {
                                        if (myPlayer2.inventory == null)
                                        {
                                            var obj17 = myPlayer2.inventory;
                                        }
                                        else
                                        {
                                            int num2 = myPlayer2.inventory.banishesUsed;
                                            int num3 = obj14.GetShopToolPrice(num2);
                                            if (myButtonOffersUtility1 != null)
                                            {
                                                myButtonOffersUtility1.SetAmount(num1, num3);
                                                MyButton myButton1 = this.b_take;
                                                if (myButton1 != null)
                                                {
                                                    MyButton myButton2 = (((Component)myButton1)).GetComponent<MyButton>();
                                                    RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                                                    ButtonManager.ForceHoverButton(myButton2);
                                                    ControllerShaker.StopShakes();
                                                    ControllerShaker.Shake(0, 0.7f, 0.25f);
                                                    ChestWindowUi._AnimateText_d__21 obj20 = (global::ChestWindowUi._AnimateText_d__21)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChestWindowUi._AnimateText_d__21));
                                                    obj20.__1__state = 0;
                                                    obj20.__4__this = this;
                                                    ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj20)); return;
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
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            ItemData itemData1;
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
            }
            else if (this.itemData == null)
            {
                obj2 = myPlayer1.inventory;
                itemData1 = this.itemData;
            }
            else
            {
                ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    obj2 = myPlayer1.inventory;
                    itemData1 = this.itemData;
                }
                else
                {
                    itemInventory1.AddItem(this.itemData.eItem);
                    if (UiManager.Instance == null)
                    {
                        var obj5 = UiManager.Instance;
                    }
                    else
                    {
                        EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                        if (encounterWindows1 != null)
                        {
                            encounterWindows1.RewardFinished(); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54BFF0 VA: 0x18054BFF0
    public void DiscardButton()
    {
        object obj9;
        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
        if (EffectManager.Instance == null)
        {
            obj9 = EffectManager.Instance;
        }
        else
        {
            GameObject gameObject1 = EffectManager.Instance.chestDiscard;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        float real1 = vector31.y;
                        float real2 = vector31.x;
                        float real3 = vector31.z;
                    }
                    else
                    {
                        float real4 = vector31.y;
                        float real5 = vector31.x;
                        float real6 = vector31.z;
                        Transform transform2 = myPlayer2.transform;
                        if (transform2 != null)
                        {
                            vector31 = transform2.up;
                            float real7 = vector31.y;
                            float real8 = vector31.x;
                            float real9 = vector31.z;
                            float real10 = vector31.x * 1.5f + real5;
                            float real11 = vector31.y * 1.5f + real4;
                            float real12 = vector31.z * 1.5f + real6;
                            Quaternion quaternion1 = Quaternion.identity;
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real10, y = real11, z = real12 }, quaternion1);
                            if (UiManager.Instance == null)
                            {
                                obj9 = UiManager.Instance;
                            }
                            else
                            {
                                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                                if (encounterWindows1 != null)
                                {
                                    encounterWindows1.RewardFinished(); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54BCA0 VA: 0x18054BCA0
    public void BanishButton()
    {
        object obj6;
        object obj9;
        if (this.levelupScreen != null)
        {
            goto L_18054bfea;
        }
        L_18054bfe9:
        throw new NullReferenceException();
        L_18054bfea:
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
        if (myPlayer1.inventory.banishes <= 0)
        {
            var obj7 = myPlayer1.inventory;
        }
        else
        {
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.inventory == null)
            {
                throw new NullReferenceException();
            }
            if (this.levelupScreen == null)
            {
                throw new NullReferenceException();
            }
            LevelupScreen levelupScreen1 = this.levelupScreen;
            float real1 = myPlayer2.inventory.__field_gold;
            int num1 = this.levelupScreen.GetBanishesUsed();
            int num2 = levelupScreen1.GetShopToolPrice(num1);
            if (((float)(num2) > real1) == true)
            {
                float real2 = (float)(num2);
            }
            else
            {
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 == null)
                {
                    throw new NullReferenceException();
                }
                if (this.levelupScreen == null)
                {
                    throw new NullReferenceException();
                }
                LevelupScreen levelupScreen2 = this.levelupScreen;
                PlayerInventory playerInventory1 = myPlayer3.inventory;
                int num3 = this.levelupScreen.GetBanishesUsed();
                int num4 = levelupScreen2.GetShopToolPrice(num3);
                if (playerInventory1 == null)
                {
                    throw new NullReferenceException();
                }
                playerInventory1.ChangeGold(-num4);
                ItemData itemData1 = this.itemData;
                RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
                RunUnlockables.BanishItem(itemData1);
                if (this.levelupScreen == null)
                {
                    throw new NullReferenceException();
                }
                this.levelupScreen.DecrementBanishes();
                if (UiManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                if (encounterWindows1 == null)
                {
                    throw new NullReferenceException();
                }
                encounterWindows1.RewardFinished();
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                EffectManager.Instance.BanishItem(this.itemData);
                return;
            }
        }
        if (AlwaysUi.Instance == null)
        {
            throw new NullReferenceException();
        }
        UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
        string text1 = LocalizationUtility.GetLocalizedString("PopupText", "NO_BANISHES");
        if (this.b_banish == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.b_banish.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        if (uiTextPopup1 == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = Color.white;
        float real12 = 1.0f;
        float real6 = vector31.z;
        float real7 = vector31.z;
        float real8 = vector31.y;
        float real9 = vector31.x;
        float real10 = vector31.x;
        float real11 = vector31.y;
        uiTextPopup1.SetText(text1, new Vector3 { x = real9, y = real8, z = real7 }, color1, real12);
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
            ChestWindowUi chestWindowUi1;
            int num2;
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                this.__1__state = -1;
                if (this.__4__this == null)
                {
                    chestWindowUi1 = this.__4__this;
                }
                else
                {
                    ItemData itemData1 = (this.__4__this).itemData;
                    if (itemData1 == null)
                    {
                        chestWindowUi1 = this.__4__this;
                    }
                    else
                    {
                        ChestWindowUi chestWindowUi2 = this.__4__this;
                        TextMeshProUGUI textMeshProUgui1 = chestWindowUi2.t_itemName;
                        string text1 = itemData1.GetName();
                        if (textMeshProUgui1 != null)
                        {
                            object obj10;
                            textMeshProUgui1.text = text1;
                            if (chestWindowUi2.itemData == null)
                            {
                                obj10 = chestWindowUi2.itemData;
                            }
                            else
                            {
                                TextMeshProUGUI textMeshProUgui2 = chestWindowUi2.t_itemDesc;
                                string text2 = chestWindowUi2.itemData.GetDescription();
                                if (textMeshProUgui2 != null)
                                {
                                    textMeshProUgui2.text = text2;
                                    if (chestWindowUi2.itemData == null)
                                    {
                                        obj10 = chestWindowUi2.itemData;
                                    }
                                    else
                                    {
                                        TextMeshProUGUI textMeshProUgui3 = chestWindowUi2.t_itemRarity;
                                        string text3 = LocalizationUtility.GetRarity(chestWindowUi2.itemData.rarity);
                                        if (textMeshProUgui3 != null)
                                        {
                                            textMeshProUgui3.text = text3;
                                            if (chestWindowUi2.itemData == null)
                                            {
                                                var obj15 = chestWindowUi2.itemData;
                                            }
                                            else
                                            {
                                                EItemRarity eItemRarity1 = chestWindowUi2.itemData.rarity;
                                                TextMeshProUGUI textMeshProUgui4 = chestWindowUi2.t_itemRarity;
                                                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                                Color color1 = MyColorUtility.GetItemRarityColor(eItemRarity1);
                                                if (textMeshProUgui4 == null)
                                                {
                                                    float real1 = color1.a;
                                                    float real2 = color1.b;
                                                    float real3 = color1.g;
                                                    float real4 = color1.r;
                                                }
                                                else
                                                {
                                                    float real5 = color1.r;
                                                    float real6 = color1.g;
                                                    float real7 = color1.b;
                                                    float real8 = color1.a;
                                                    float real9 = color1.r;
                                                    float real10 = color1.g;
                                                    float real11 = color1.b;
                                                    float real12 = color1.a;
                                                    textMeshProUgui4.color = new Color { r = real5, g = real6, b = real7, a = real8 };
                                                    IEnumerator enumerator1 = chestWindowUi2.AnimateSingleTextObject(chestWindowUi2.t_itemRarity, 0.35f);
                                                    Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(chestWindowUi2)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator1)));
                                                    IEnumerator enumerator2 = chestWindowUi2.AnimateSingleTextObject(chestWindowUi2.t_itemName, 0.35f);
                                                    Coroutine coroutine2 = (Coroutine)(((MonoBehaviour)(object)(chestWindowUi2)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator2)));
                                                    WaitForSeconds waitForSeconds1 = new WaitForSeconds(0.25f);
                                                    this.__2__current = waitForSeconds1;
                                                    this.__1__state = 1;
                                                    return true;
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
            else if (num1 == 1)
            {
                this.__1__state = -1;
                if (this.__4__this == null)
                {
                    chestWindowUi1 = this.__4__this;
                }
                else
                {
                    ChestWindowUi chestWindowUi3 = this.__4__this;
                    IEnumerator enumerator3 = chestWindowUi3.AnimateSingleTextObject(chestWindowUi3.t_itemDesc, 0.35f);
                    Coroutine coroutine3 = (Coroutine)(((MonoBehaviour)(object)(chestWindowUi3)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator3)));
                    this.__2__current = coroutine3;
                    this.__1__state = 2;
                    num2 = 1;
                    return unchecked((byte)(num2)) != 0;
                }
            }
            else
            {
                if (num1 != 2)
                {
                    num2 = 0;
                    ChestWindowUi chestWindowUi4 = this.__4__this;
                    return unchecked((byte)(num2)) != 0;
                }
                this.__1__state = -1;
                return false;
            }
            throw new NullReferenceException();
        }
        // RVA: 0x55DCE0 VA: 0x18055DCE0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
