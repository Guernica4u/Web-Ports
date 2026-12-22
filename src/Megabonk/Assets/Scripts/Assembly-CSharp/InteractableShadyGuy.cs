using System.Collections;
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
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4771

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableShadyGuy : BaseInteractable
{
    public Material matRare; // 0x58
    public Material matEpic; // 0x60
    public Material matLegendary; // 0x68
    public SkinnedMeshRenderer meshRenderer; // 0x70
    public GameObject smokeFx; // 0x78
    public RandomSfx purchaseSfx; // 0x80
    public GameObject[] hideAfterPurchase; // 0x88
    public EItemRarity rarity; // 0x90
    public List<ItemData> items; // 0x98
    public List<int> prices; // 0xa0
    public static InteractableShadyGuy currentlyInteracting; // static @0x0
    [global::System.NonSerialized] public float[] pricesMultipliers; // 0xa8
    public static Action<InteractableShadyGuy> A_ShadyGuyDone; // static @0x8
    [global::System.NonSerialized] public bool done; // 0xb0
    public static string debugName; // static @0x10
    // RVA: 0x4CD7C0 VA: 0x1804CD7C0
    public void Start()
    {
        base.Start();
        this.rarity = MsRarity.GetShadyGuyRarity(0f, null);
        switch (this.rarity)
        {
            case MsItemRarity.Rare:
                this.meshRenderer.material = this.matRare;
                break;
            case MsItemRarity.Epic:
                this.meshRenderer.material = this.matEpic;
                break;
            case MsItemRarity.Legendary:
                this.meshRenderer.material = this.matLegendary;
                break;
        }
        this.Invoke("FindItems", 1f);
        UpgradePicker.A_ShadyGuyDone += this.OnShadyGuyDone;
    }
    // RVA: 0x4CD230 VA: 0x1804CD230
    public void FindItems()
    {
        this.items = InventoryUtility.GetRandomItemsShadyGuy(this.rarity);
        this.pricesMultipliers = new float[this.items.Count];
        for (int i = 0; i < this.items.Count; i++)
        {
            this.pricesMultipliers[i] = UnityEngine.Random.Range(0.5f, 1.5f);
        }
        this.UpdatePrices();
    }
    // RVA: 0x4CD980 VA: 0x1804CD980
    public void UpdatePrices()
    {
        this.prices = new List<int>();
        for (int i = 0; i < this.items.Count; i++)
        {
            ItemData itemData = this.items[i];
            int num = MsMoney.GetItemPriceShadyGuy(itemData.rarity);
            float num2 = (float)num * this.pricesMultipliers[i];
            this.prices.Add((int)Math.Round((double)num2));
        }
    }
    // RVA: 0x4CD4C0 VA: 0x1804CD4C0
    public void OnDestroy()
    {
        base.OnDestroy();
        UpgradePicker.A_ShadyGuyDone -= this.OnShadyGuyDone;
    }
    // RVA: 0x4CD400 VA: 0x1804CD400 Slot: 4
    public override bool Interact()
    {
        InteractableShadyGuy.currentlyInteracting = this;
        this.UpdatePrices();
        // Original dereferences UiManager.Instance.encounterWindows (NRE if unbound).
        UiManager.Instance.encounterWindows.AddEncounter(EEncounter.ShadyGuy);
        return false;
    }
    // RVA: 0x4CD3B0 VA: 0x1804CD3B0 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_INTERACT"); /* tail */
    }
    // RVA: 0x4CD5F0 VA: 0x1804CD5F0
    public void OnShadyGuyDone()
    {
        if (InteractableShadyGuy.currentlyInteracting != this) return;
        AudioManager.Instance.purchaseSfx.Play(0f, 1f);
        this.done = true;
        this.Invoke("Disappear", 1f);
        foreach (GameObject gameObject in this.hideAfterPurchase)
        {
            gameObject.SetActive(false);
        }
        InteractableShadyGuy.currentlyInteracting = null;
        Action<InteractableShadyGuy> action = InteractableShadyGuy.A_ShadyGuyDone;
        if (action != null) action(this);
    }
    // RVA: 0x4CCFE0 VA: 0x1804CCFE0
    public void Disappear()
    {
        UnityEngine.Object.Destroy(this.transform.parent.gameObject);
        this.smokeFx.transform.SetParent(null);
        this.smokeFx.GetComponent<AudioSource>().enabled = true;
        this.smokeFx.SetActive(true);
        DestroyObject destroyObject = this.smokeFx.AddComponent<DestroyObject>();
        destroyObject.time = 2f;
        EffectManager.Instance.PopupText(
            LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_LEAVE"),
            Color.white,
            this.hideAfterPurchase[1].transform.position,
            22);
    }
    // RVA: 0x4CCFD0 VA: 0x1804CCFD0 Slot: 7
    public override bool CanInteract()
    {
        return !this.done;
    }
    // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 8
    public override bool ShowInDebug()
    {
        return true;
    }
    // RVA: 0x4CD360 VA: 0x1804CD360 Slot: 9
    public override string GetDebugName()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
        return InteractableShadyGuy.debugName;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableShadyGuy() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CDC50 VA: 0x1804CDC50
    static InteractableShadyGuy()
    {
        InteractableShadyGuy.debugName = "Shady Guy";
    }
}
