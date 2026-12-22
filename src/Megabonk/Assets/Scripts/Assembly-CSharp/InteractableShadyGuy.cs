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
        List<ItemData> list13;
        List<ItemData> list11 = InventoryUtility.GetRandomItemsShadyGuy(this.rarity);
        this.items = list11;
        if (this.items != null)
        {
            goto L_1804cd359;
        }
        List<ItemData> list12 = this.items;
        L_1804cd352:
        throw new NullReferenceException();
        L_1804cd359:
        int num1 = global::WebPort.Raw.L(this.items)._size;
        float[] floatArray1 = new float[num1];
        this.pricesMultipliers = floatArray1;
        if (this.items == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        float real1 = 1.5f;
        float real2 = 0.5f;
        while (!(num2 >= global::WebPort.Raw.L(this.items)._size))
        {
            float[] floatArray2 = this.pricesMultipliers;
            float real3 = UnityEngine.Random.Range(real2, real1);
            if (floatArray2 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num2)) >= unchecked((uint)(floatArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            floatArray2[unchecked((long)(int)(num2))] = real3;
            if (this.items == null)
            {
                throw new NullReferenceException();
            }
            num2 += 1;
        }
        this.UpdatePrices(); return;
        L_1804cd358:
        throw new IndexOutOfRangeException();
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
        Action action1 = UpgradePicker.A_ShadyGuyDone;
        Action action2 = new Action(this.OnShadyGuyDone);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            UpgradePicker.A_ShadyGuyDone = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UpgradePicker.A_ShadyGuyDone = null;
        }
    }
    // RVA: 0x4CD400 VA: 0x1804CD400 Slot: 4
    public override bool Interact()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
        InteractableShadyGuy.currentlyInteracting = this;
        this.UpdatePrices();
        if (UiManager.Instance == null)
        {
            var obj1 = UiManager.Instance;
        }
        else
        {
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 != null)
            {
                encounterWindows1.AddEncounter(EEncounter.ShadyGuy);
                return false;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CD3B0 VA: 0x1804CD3B0 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_INTERACT"); /* tail */
    }
    // RVA: 0x4CD5F0 VA: 0x1804CD5F0
    public void OnShadyGuyDone()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
            InteractableShadyGuy interactableShadyGuy1 = InteractableShadyGuy.currentlyInteracting;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(interactableShadyGuy1 == this))
            {
                return;
            }
            if (AudioManager.Instance != null)
            {
                goto L_1804cd7b5;
            }
            var obj6 = AudioManager.Instance;
            L_1804cd7ae:
            throw new NullReferenceException();
            L_1804cd7b5:
            RandomSfx randomSfx1 = AudioManager.Instance.purchaseSfx;
            if (randomSfx1 == null)
            {
                throw new NullReferenceException();
            }
            randomSfx1.Play(0f, 1.0f);
            this.done = true;
            this.Invoke("Disappear", 1.0f);
            if (this.hideAfterPurchase == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            GameObject[] gameObjectArray2 = this.hideAfterPurchase;
            while (!(num1 >= gameObjectArray2.Length))
            {
                if (unchecked((uint)(num1)) >= unchecked((uint)(gameObjectArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                long num2 = unchecked((long)(int)(num1));
                GameObject gameObject1 = gameObjectArray2[num2];
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(false);
                num1 += 1;
            }
            InteractableShadyGuy.currentlyInteracting = null;
            Action<InteractableShadyGuy> action11 = InteractableShadyGuy.A_ShadyGuyDone;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this);
            return;
            L_1804cd7b4:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x4CCFE0 VA: 0x1804CCFE0
    public void Disappear()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            Transform transform1 = gameObject1.transform;
            if (transform1 != null)
            {
                Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                if (transform2 != null)
                {
                    object obj9;
                    GameObject gameObject2 = transform2.gameObject;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.Destroy(gameObject2);
                    if (this.smokeFx == null)
                    {
                        obj9 = this.smokeFx;
                    }
                    else
                    {
                        Transform transform3 = this.smokeFx.transform;
                        if (transform3 != null)
                        {
                            global::WebPort.Raw.SetParent(transform3, null);
                            GameObject gameObject3 = this.smokeFx;
                            if (gameObject3 != null)
                            {
                                AudioSource audioSource1 = gameObject3.GetComponent<AudioSource>();
                                if (audioSource1 != null)
                                {
                                    audioSource1.enabled = true;
                                    if (this.smokeFx == null)
                                    {
                                        obj9 = this.smokeFx;
                                    }
                                    else
                                    {
                                        this.smokeFx.SetActive(true);
                                        GameObject gameObject4 = this.smokeFx;
                                        if (gameObject4 != null)
                                        {
                                            DestroyObject destroyObject1 = gameObject4.AddComponent<DestroyObject>();
                                            if (destroyObject1 != null)
                                            {
                                                destroyObject1.time = 2.0f;
                                                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                                                EffectManager effectManager1 = EffectManager.Instance;
                                                string text1 = LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_LEAVE");
                                                if (this.hideAfterPurchase == null)
                                                {
                                                    obj9 = this.hideAfterPurchase;
                                                }
                                                else
                                                {
                                                    if (unchecked((uint)(this.hideAfterPurchase.Length)) <= 1)
                                                    {
                                                        throw new IndexOutOfRangeException();
                                                    }
                                                    GameObject gameObject5 = this.hideAfterPurchase[0x1];
                                                    if (gameObject5 != null)
                                                    {
                                                        Transform transform4 = gameObject5.transform;
                                                        if (transform4 != null)
                                                        {
                                                            Vector3 vector31 = transform4.position;
                                                            if (effectManager1 == null)
                                                            {
                                                                float real1 = vector31.z;
                                                                float real2 = vector31.y;
                                                                float real3 = vector31.x;
                                                            }
                                                            else
                                                            {
                                                                Color color1 = Color.white;
                                                                float real4 = vector31.z;
                                                                float real5 = vector31.x;
                                                                float real6 = vector31.y;
                                                                float real7 = vector31.z;
                                                                float real8 = vector31.x;
                                                                float real9 = vector31.y;
                                                                effectManager1.PopupText(text1, color1, new Vector3 { x = real5, y = real6, z = real7 }, 22);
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
        throw new NullReferenceException();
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
