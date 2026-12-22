using System.Collections;
using System.Collections.Generic;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4977

using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class CinematicBars : MonoBehaviour
{
    public RectTransform topBar; // 0x20
    public RectTransform bottomBar; // 0x28
    public CanvasGroup canvasGroup; // 0x30
    [global::System.NonSerialized] public float barHeight; // 0x38
    [global::System.NonSerialized] public float moveTime; // 0x3c
    [global::System.NonSerialized] public float moveTimer; // 0x40
    [global::System.NonSerialized] public bool isShowing; // 0x44
    // RVA: 0x52F6B0 VA: 0x18052F6B0
    public void Awake()
    {
        if (this.topBar == null)
        {
            throw new NullReferenceException();
        }
        Rect rect1 = this.topBar.rect;
        this.barHeight = rect1.height + 1.0f;
    }
    // RVA: 0x52F760 VA: 0x18052F760
    public void InstaShow()
    {
        this.isShowing = true;
        this.moveTimer = 1f;
        this.topBar.gameObject.SetActive(true);
        this.bottomBar.gameObject.SetActive(true);
        this.topBar.anchoredPosition = Vector2.zero;
        this.bottomBar.anchoredPosition = Vector2.zero;
    }
    // RVA: 0x52F840 VA: 0x18052F840
    public void Show()
    {
        if (this.isShowing)
        {
            return;
        }
        this.isShowing = true;
        this.moveTimer = 0f;
        this.topBar.anchoredPosition = new Vector2(0f, this.barHeight);
        this.bottomBar.anchoredPosition = new Vector2(0f, -this.barHeight);
        this.topBar.gameObject.SetActive(true);
        this.bottomBar.gameObject.SetActive(true);
    }
    // RVA: 0x52F6F0 VA: 0x18052F6F0
    public void Hide()
    {
        if (!this.isShowing)
        {
            return;
        }
        this.isShowing = false;
        this.moveTimer = 0f;
        this.topBar.anchoredPosition = Vector2.zero;
        this.bottomBar.anchoredPosition = Vector2.zero;
    }
    // RVA: 0x52F810 VA: 0x18052F810
    public bool IsShowing()
    {
        if (this.topBar == null)
        {
            RectTransform rectTransform1 = this.topBar;
        }
        else
        {
            GameObject gameObject1 = this.topBar.gameObject;
            if (gameObject1 != null)
            {
                return gameObject1.activeSelf; /* tail */
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x52F910 VA: 0x18052F910
    public void Update()
    {
        if (this.moveTimer > 1f)
        {
            return;
        }
        this.moveTimer += Mathf.Clamp01(Time.deltaTime / this.moveTime);
        float num = Mathf.Clamp01(this.moveTimer);
        float num2 = this.isShowing ? UnityEngine.UIElements.Experimental.Easing.OutCirc(num) : UnityEngine.UIElements.Experimental.Easing.InOutCubic(num);
        if (this.isShowing)
        {
            this.topBar.anchoredPosition = new Vector2(0f, this.barHeight - num2 * this.barHeight);
            this.bottomBar.anchoredPosition = new Vector2(0f, num2 * this.barHeight + -this.barHeight);
            this.canvasGroup.alpha = num2;
            return;
        }
        this.topBar.anchoredPosition = new Vector2(0f, num2 * this.barHeight);
        this.bottomBar.anchoredPosition = new Vector2(0f, -this.barHeight * num2);
        this.canvasGroup.alpha = 1f - num2;
        if (num2 >= 1f)
        {
            this.topBar.gameObject.SetActive(false);
            this.bottomBar.gameObject.SetActive(false);
        }
    }
    // RVA: 0x52FB00 VA: 0x18052FB00
    public CinematicBars() : base()
    {
        this.moveTime = 1.0f;
        {} return;
    }
}
