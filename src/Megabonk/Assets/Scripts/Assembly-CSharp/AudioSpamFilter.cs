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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4647

using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class AudioSpamFilter : MonoBehaviour
{
    public AudioSource audioSource; // 0x20
    public RandomSfx randomSfx; // 0x28
    public static Dictionary<string, AudioSpamFilter.SpamFilterContainer> spamFilter; // static @0x0
    public float spamDelay; // 0x30
    [global::System.NonSerialized] public string id; // 0x38
    [global::System.NonSerialized] public bool isStringInit; // 0x40
    public float minVolumeMultiplier; // 0x44
    public float maxInterval; // 0x48
    public float overrideMinInterval; // 0x4c
    // RVA: 0x34CEC0 VA: 0x18034CEC0
    public void OnEnable()
    {
        if (!this.isStringInit)
        {
            this.isStringInit = true;
            this.id = this.gameObject.name;
        }
        if (!AudioSpamFilter.spamFilter.ContainsKey(this.id))
        {
            AudioSpamFilter.spamFilter.Add(this.id, new AudioSpamFilter.SpamFilterContainer());
        }
        float time = MsTime.time;
        if (AudioSpamFilter.spamFilter[this.id].unmuteTime > time)
        {
            this.audioSource.Stop();
            this.audioSource.enabled = false;
            return;
        }
        float lastPlayedTime = AudioSpamFilter.spamFilter[this.id].lastPlayedTime;
        AudioSpamFilter.spamFilter[this.id].lastPlayedTime = MsTime.time;
        AudioSpamFilter.spamFilter[this.id].unmuteTime = MsTime.time + this.spamDelay;
        this.audioSource.enabled = true;
        float minInterval = this.overrideMinInterval > 0f ? this.overrideMinInterval : this.spamDelay;
        float volumeMultiplier = AudioSpamFilter.FindVolumeMultiplier(minInterval, this.maxInterval, MsTime.time - lastPlayedTime, this.minVolumeMultiplier, false);
        this.randomSfx.Play(0f, volumeMultiplier);
    }
    // RVA: 0x34CC60 VA: 0x18034CC60
    public static float FindVolumeMultiplier(float minInterval, float maxInterval, float interval, float minVolumeMultiplierValue, bool log = false)
    {
        float real4;
        float real5;
        float real7;
        float real8;
        float real9;
        float real1 = interval;
        float real2 = maxInterval;
        float real3 = minInterval;
        float real6;
        if (true)
        {
            real4 = minInterval;
            real5 = maxInterval;
            real6 = interval;
        }
        else
        {

            real4 = minInterval;
            real5 = maxInterval;
            real6 = interval;
        }
        if (!log)
        {
            real7 = real4;
            real8 = real5;
            real9 = real6;
        }
        else
        {
            string[] textArray1 = new string[6];
            if (textArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(textArray1.Length)) <= 0)
            {
                throw new IndexOutOfRangeException();
            }
            textArray1[0x0] = "minInterval: ";
            string text1 = real3.ToString();
            if (unchecked((uint)(textArray1.Length)) <= 1)
            {
                throw new IndexOutOfRangeException();
            }
            textArray1[0x1] = text1;
            if (unchecked((uint)(textArray1.Length)) <= 2)
            {
                throw new IndexOutOfRangeException();
            }
            textArray1[0x2] = ", maxInterval: ";
            string text2 = real2.ToString();
            if (unchecked((uint)(textArray1.Length)) <= 3)
            {
                throw new IndexOutOfRangeException();
            }
            textArray1[0x3] = text2;
            if (unchecked((uint)(textArray1.Length)) <= 4)
            {
                throw new IndexOutOfRangeException();
            }
            textArray1[0x4] = ", interval: ";
            string text3 = real1.ToString();
            if (unchecked((uint)(textArray1.Length)) <= 5)
            {
                throw new IndexOutOfRangeException();
            }
            textArray1[0x5] = text3;
            string text4 = string.Concat(textArray1);
            object obj10 = null;
            real7 = minInterval;
            real8 = maxInterval;
            real9 = interval;
        }
        if ((real8 > real9) == true)
        {
            float real10 = (real9 - real7) / (real8 - real7);
            float real11 = real10;
            float real12;
            if (!log)
            {
                real12 = real10;
            }
            else
            {
                string text5 = real11.ToString();
                string text6 = string.Concat("lerpValue: ", text5);
                object obj13 = null;
                real12 = real10;
            }
            float real13 = Easing.OutCirc(real12);
            float real14 = (0f > real13) == true ? 0f : ((real13) > (1.0f)) == false ? real13 : 1.0f;
            return (1.0f - minVolumeMultiplierValue) * real14 + minVolumeMultiplierValue;
        }
        return 1.0f;
    }
    // RVA: 0x34D2D0 VA: 0x18034D2D0
    public void OnValidate()
    {
        AudioSource audioSource1 = (((Component)this)).GetComponent<AudioSource>();
        this.audioSource = audioSource1;
        RandomSfx randomSfx1 = (((Component)this)).GetComponent<RandomSfx>();
        this.randomSfx = randomSfx1;
    }
    // RVA: 0x34D3E0 VA: 0x18034D3E0
    public AudioSpamFilter() : base()
    {
        this.spamDelay = 0.06f;
        this.minVolumeMultiplier = 0.5f;
        this.maxInterval = 0.4f;
        {} return;
    }
    // RVA: 0x34D350 VA: 0x18034D350
    static AudioSpamFilter()
    {
        Dictionary<string, AudioSpamFilter.SpamFilterContainer> dictionary21 = new Dictionary<string, AudioSpamFilter.SpamFilterContainer>();
        AudioSpamFilter.spamFilter = dictionary21;
    }

    public partial class SpamFilterContainer
    {
        public bool isMuted; // 0x10
        public float unmuteTime; // 0x14
        public float lastPlayedTime; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public SpamFilterContainer() : base()
        {
        }
    }
}
