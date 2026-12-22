using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4766

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableMicrowave : BaseInteractable
{
    public Material matCommon; // 0x58
    public Material matRare; // 0x60
    public Material matEpic; // 0x68
    public Material matLegendary; // 0x70
    public Renderer meshRenderer; // 0x78
    [global::System.NonSerialized] public EItemRarity __field_rarity; // 0x80
    [global::System.NonSerialized] public int __field_usesLeft; // 0x84
    public static InteractableMicrowave currentlyInteracting; // static @0x0
    [global::System.NonSerialized] public bool __field_isCooking; // 0x88
    public Animator animator; // 0x90
    public AudioSource sfxStart; // 0x98
    public AudioSource sfxFinish; // 0xa0
    public GameObject particles; // 0xa8
    public GameObject explosion; // 0xb0
    public RawImage itemIcon; // 0xb8
    public Transform microwaveCenterTransform; // 0xc0
    public GameObject exclamationMark; // 0xc8
    public GameObject progressBar; // 0xd0
    public GameObject minimapIcon; // 0xd8
    public GameObject cookingParticles; // 0xe0
    public RawImage progressBarProgress; // 0xe8
    public static Action<EItem> A_Used; // static @0x8
    public static Action A_Exploded; // static @0x10
    [global::System.NonSerialized] public float readyAtTime; // 0xf0
    [global::System.NonSerialized] public bool hasItem; // 0xf4
    [global::System.NonSerialized] public EItem newItem; // 0xf8
    public static string debugName; // static @0x18
    public EItemRarity rarity
    {
        // RVA: 0x4CC930 VA: 0x1804CC930
        get
        {
            return this.__field_rarity;
        }
        // RVA: 0x4CC950 VA: 0x1804CC950
        set
        {
            this.__field_rarity = value;
        }
    }
    public int usesLeft
    {
        // RVA: 0x495800 VA: 0x180495800
        get
        {
            return this.__field_usesLeft;
        }
        // RVA: 0x495860 VA: 0x180495860
        set
        {
            this.__field_usesLeft = value;
        }
    }
    public bool isCooking
    {
        // RVA: 0x3AE420 VA: 0x1803AE420
        get
        {
            return this.__field_isCooking;
        }
        // RVA: 0x4CC940 VA: 0x1804CC940
        set
        {
            this.__field_isCooking = value;
        }
    }
    // RVA: 0x4CC6A0 VA: 0x1804CC6A0
    public void Start()
    {
        base.Start();
        float[] floatArray1 = new float[4] { 0.75f, 0.15f, 0.075f, 0.025f };
        EItemRarity eItemRarity1 = Rarity.GetShadyGuyRarity(0f, floatArray1);
        this.__field_rarity = eItemRarity1;
        if (unchecked((int)(eItemRarity1)) != 0)
        {
            goto L_1804cc7b9;
        }
        if (this.meshRenderer != null)
        {
            goto L_1804cc7bb;
        }
        Renderer renderer1 = this.meshRenderer;
        goto L_1804cc7bc;
        L_1804cc7bb:
        Renderer renderer2 = this.meshRenderer;
        Material material1 = this.matCommon;
        L_1804cc76e:
        ((Renderer)(object)(renderer2)).material = (Material)(object)(material1);
        L_1804cc776:
        EItemRarity eItemRarity2 = this.__field_rarity;
        if (unchecked((int)(eItemRarity2)) != 0)
        {
            goto L_1804cc7bd;
        }
        L_1804cc7b8:
        this.__field_usesLeft = 3;
        return;
        L_1804cc7bd:
        int num1 = unchecked((int)(eItemRarity2)) - 1;
        if (num1 != 0)
        {
            if (num1 != 1)
            {
                if (num1 != 2)
                {
                    goto L_1804cc7b8;
                }
                this.__field_usesLeft = num1 - 1;
                return;
            }
        }
        this.__field_usesLeft = 2;
        return;
        L_1804cc7bc:
        throw new NullReferenceException();
        L_1804cc7b9:
        int num2 = unchecked((int)(eItemRarity1)) - 1;
        if (num2 != 0)
        {
            if (num2 != 1)
            {
                if (num2 != 2)
                {
                    goto L_1804cc776;
                }
                if (this.meshRenderer == null)
                {
                    renderer1 = this.meshRenderer;
                }
                else
                {
                    renderer2 = this.meshRenderer;
                    material1 = this.matLegendary;
                    goto L_1804cc76e;
                }
            }
            else if (this.meshRenderer == null)
            {
                renderer1 = this.meshRenderer;
            }
            else
            {
                renderer2 = this.meshRenderer;
                material1 = this.matEpic;
                goto L_1804cc76e;
            }
        }
        else if (this.meshRenderer == null)
        {
            renderer1 = this.meshRenderer;
        }
        else
        {
            renderer2 = this.meshRenderer;
            material1 = this.matRare;
            goto L_1804cc76e;
        }
        L_1804cc7ba:
        throw new NullReferenceException();
    }
    // RVA: 0x4CC180 VA: 0x1804CC180 Slot: 4
    public override bool Interact()
    {
        object obj10;
        object obj12;
        int num1;
        if (this.__field_isCooking)
        {
            return false;
        }
        if (!(this.hasItem))
        {
            goto L_1804cc693;
        }
        this.hasItem = false;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.readyAtTime = MyTime.time + 0.5f;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            goto L_1804cc695;
        }
        L_1804cc692:
        throw new NullReferenceException();
        L_1804cc695:
        if (myPlayer1.inventory == null)
        {
            throw new NullReferenceException();
        }
        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
        if (itemInventory1 == null)
        {
            throw new NullReferenceException();
        }
        itemInventory1.AddItem(this.newItem);
        if (this.animator == null)
        {
            throw new NullReferenceException();
        }
        this.animator.Play("Idle");
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        this.particles.SetActive(false);
        if (!(this.__field_usesLeft > 0))
        {
            this.Invoke("Explode", 0.5f);
        }
        num1 = 1;
        return unchecked((byte)(num1)) != 0;
        goto L_1804cc694;
        L_1804cc693:
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory == null)
        {
            throw new NullReferenceException();
        }
        float real1 = myPlayer2.inventory.__field_gold;
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        int num2 = MoneyUtility.GetChestPrice();
        int num3 = Mathf.RoundToInt((float)(num2) * 0.34f);
        if (((float)(num3) > real1) != true)
        {
            goto L_1804cc697;
        }
        if (AlwaysUi.Instance != null)
        {
            goto L_1804cc699;
        }
        obj10 = AlwaysUi.Instance;
        float real2 = (float)(num3);
        throw new NullReferenceException();
        L_1804cc699:
        UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
        string text1 = LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD");
        UiTextPopup uiTextPopup2 = uiTextPopup1;
        string text2 = text1;
        L_1804cc4c7:
        int num4 = Screen.width;
        int num5 = Screen.height;
        float real3 = (float)(num4) * 0.55f;
        float real4 = (float)(num5) * 0.55f;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        if (uiTextPopup2 == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = MyColorUtility.interactDisabledOutlineColor;
        float real9 = 0.75f;
        uiTextPopup2.SetText(text2, new Vector3 { x = (float)(num4) * 0.55f, y = (float)(num5) * 0.55f, z = 0.0f }, color1, real9);
        float real7 = (float)(num5) * 0.55f;
        float real8 = (float)(num4) * 0.55f;
        goto L_1804cc698;
        L_1804cc697:
        MyPlayer myPlayer3 = MyPlayer.Instance;
        if (myPlayer3 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.inventory == null)
        {
            throw new NullReferenceException();
        }
        ItemInventory itemInventory2 = myPlayer3.inventory.itemInventory;
        if (itemInventory2 == null)
        {
            throw new NullReferenceException();
        }
        int num8 = itemInventory2.GetUniqueItemsInRarity(this.__field_rarity);
        if (num8 <= 1)
        {
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            string text3 = LocalizationUtility.GetRarity(this.__field_rarity);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("rarity", text3);
            string text4 = LocalizationUtility.GetLocalizedString("PopupText", "MICROWAVE_NEED_RARITY", dictionary21);
            if (AlwaysUi.Instance == null)
            {
                throw new NullReferenceException();
            }
            uiTextPopup2 = AlwaysUi.Instance.UiTextPopup;
            text2 = text4;
            goto L_1804cc4c7;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
        InteractableMicrowave.currentlyInteracting = this;
        if (UiManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
        if (encounterWindows1 == null)
        {
            throw new NullReferenceException();
        }
        encounterWindows1.AddEncounter(EEncounter.Microwave);
        L_1804cc698:
        num1 = 0;
        return unchecked((byte)(num1)) != 0;
        L_1804cc694: ;
    }
    // RVA: 0x4CC7E0 VA: 0x1804CC7E0
    public void UseMicrowave(EItem eItemToCreate)
    {
        unsafe
        {
            InteractableMicrowave._CookItem_d__36 obj5 = (global::InteractableMicrowave._CookItem_d__36)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractableMicrowave._CookItem_d__36));
            obj5.__1__state = 0;
            obj5.__4__this = this;
            obj5.itemToCreate = eItemToCreate;
            Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj5)));
            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
            Action<EItem> action11 = InteractableMicrowave.A_Used;
            if (action11 != null)
            {
                action11.Invoke(eItemToCreate);
            }
            return;
        }
    }
    // RVA: 0x4CBD30 VA: 0x1804CBD30
    public IEnumerator CookItem(EItem itemToCreate)
    {
        InteractableMicrowave._CookItem_d__36 obj5 = (global::InteractableMicrowave._CookItem_d__36)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractableMicrowave._CookItem_d__36));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        obj5.itemToCreate = itemToCreate;
        return obj5;
    }
    // RVA: 0x4CBEA0 VA: 0x1804CBEA0
    public float GetCookTime()
    {
        return (float)this.__field_rarity * 2f + 4f;
    }
    // RVA: 0x4CBDB0 VA: 0x1804CBDB0
    public void Explode()
    {
        unsafe
        {
            object obj1;
            if (this.exclamationMark == null)
            {
                obj1 = this.exclamationMark;
            }
            else
            {
                this.exclamationMark.SetActive(false);
                if (this.explosion == null)
                {
                    obj1 = this.explosion;
                }
                else
                {
                    this.explosion.SetActive(true);
                    if (this.animator == null)
                    {
                        obj1 = this.animator;
                    }
                    else
                    {
                        this.animator.Play("Explode");
                        if (this.minimapIcon == null)
                        {
                            obj1 = this.minimapIcon;
                        }
                        else
                        {
                            this.minimapIcon.SetActive(false);
                            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
                            Action action1 = InteractableMicrowave.A_Exploded;
                            if (action1 == null)
                            {
                                return;
                            }
                            action1.Invoke();
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4CBCA0 VA: 0x1804CBCA0 Slot: 7
    public override bool CanInteract()
    {
        if (this.hasItem)
        {
            return true;
        }
        if (this.__field_usesLeft <= 0)
        {
            return false;
        }
        if (this.__field_isCooking)
        {
            return false;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        return (MyTime.time > this.readyAtTime) == true;
    }
    // RVA: 0x4CBF10 VA: 0x1804CBF10 Slot: 5
    public override string GetInteractString()
    {
        if (this.hasItem)
        {
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            Type type1 = typeof(EItem);
            EItem eItem1 = this.newItem;
            string text1 = (EItem.Key).ToString();
            string text2 = EnumUtility.EnumToReadable(text1);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("item", text2);
            string text3 = LocalizationUtility.GetLocalizedString("Game_Interactables", "MICROWAVE_TAKE", dictionary21);
            return text3;
        }
        string text4 = LocalizationUtility.GetLocalizedString("Game_Interactables", "MICROWAVE_USE");
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        int num2 = MoneyUtility.GetChestPrice();
        int num3 = Mathf.RoundToInt((float)(num2) * 0.34f);
        object obj10 = (object)(num3);
        string text5 = string.Format(" | <sprite name=gold>{0}", obj10);
        string text6 = string.Concat(text4, text5);
        return text6;
    }
    // RVA: 0x4CC0F0 VA: 0x1804CC0F0
    public int GetPrice()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
        int num1 = MoneyUtility.GetChestPrice();
        return Mathf.RoundToInt((float)(num1) * 0.34f); /* tail */
    }
    // RVA: 0x4CC150 VA: 0x1804CC150
    public int GetUses(EItemRarity itemRarity)
    {
        if (unchecked((int)(itemRarity)) == 0)
        {
            return 3;
        }
        int num1 = unchecked((int)(itemRarity)) - 1;
        if (num1 == 0)
        {
            return 2;
        }
        if (num1 == 1)
        {
            return 2;
        }
        if (num1 != 2)
        {
            return 3;
        }
        return num1 - 1;
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CBEC0 VA: 0x1804CBEC0 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
        return InteractableMicrowave.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableMicrowave() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CC8C0 VA: 0x1804CC8C0
    static InteractableMicrowave()
    {
        InteractableMicrowave.debugName = "Microwaves";
    }

    // iterator state machine for CookItem (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _CookItem_d__36 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public InteractableMicrowave __4__this; // 0x20
        public EItem itemToCreate; // 0x28
        public float _timer_5__2; // 0x2c
        public float _cookTime_5__3; // 0x30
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
        public _CookItem_d__36(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4D8540 VA: 0x1804D8540 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            InteractableMicrowave interactableMicrowave = this.__4__this;
            if (state == 0)
            {
                this.__1__state = -1;
                interactableMicrowave.__field_usesLeft--;
                List<MsItem> list = new List<MsItem>();
                foreach (MsItem eItem in MsPlayer.Instance.inventory.itemInventory.items.Keys)
                {
                    ItemData itemData = DataManager.Instance.GetItem(eItem);
                    if (itemData.rarity == interactableMicrowave.__field_rarity && eItem != this.itemToCreate)
                    {
                        list.Add(eItem);
                    }
                }
                MsItem chosen = list[UnityEngine.Random.Range(0, list.Count)];
                MsPlayer.Instance.inventory.itemInventory.RemoveItem(chosen, false);
                EffectManager.Instance.TakeItem(DataManager.Instance.GetItem(chosen), interactableMicrowave.microwaveCenterTransform, Vector3.zero, 0.85f, 0.15f, 1f);
                MsPlayer.Instance.inventory.ChangeGold(-Mathf.RoundToInt((float)MsMoney.GetChestPrice() * 0.34f));
                interactableMicrowave.__field_isCooking = true;
                interactableMicrowave.sfxStart.Play();
                interactableMicrowave.animator.Play("Start");
                interactableMicrowave.exclamationMark.SetActive(false);
                interactableMicrowave.cookingParticles.SetActive(true);
                interactableMicrowave.progressBar.SetActive(true);
                this._timer_5__2 = 0f;
                this._cookTime_5__3 = interactableMicrowave.GetCookTime();
            }
            else if (state != 1)
            {
                return false;
            }
            this.__1__state = -1;
            if (this._cookTime_5__3 > this._timer_5__2)
            {
                this._timer_5__2 += MsTime.deltaTime;
                interactableMicrowave.progressBarProgress.transform.localScale = new Vector3(this._timer_5__2 / this._cookTime_5__3, 1f, 1f);
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
            interactableMicrowave.__field_isCooking = false;
            interactableMicrowave.hasItem = true;
            interactableMicrowave.newItem = this.itemToCreate;
            interactableMicrowave.sfxFinish.Play();
            interactableMicrowave.sfxStart.Stop();
            interactableMicrowave.animator.Play("Finish");
            interactableMicrowave.itemIcon.texture = DataManager.Instance.GetItem(interactableMicrowave.newItem).icon;
            interactableMicrowave.particles.SetActive(true);
            interactableMicrowave.exclamationMark.SetActive(true);
            interactableMicrowave.cookingParticles.SetActive(false);
            interactableMicrowave.progressBar.SetActive(false);
            return false;
        }
        // RVA: 0x4D8D20 VA: 0x1804D8D20 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
