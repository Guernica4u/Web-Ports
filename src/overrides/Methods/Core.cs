using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;

// Hand-ported: members that compiled but threw "raw native address" when reached (work/report/unresolved-native.txt).
public partial class DataManager
{
    public void Load()
    {
        DataManager.Instance = this;
        foreach (var s in this.unsortedShopItems) this.__field_shopItems.Add(s.eShopItem, s);
        foreach (var w in this.unsortedWeapons) if (w.isEnabled) { w.Init(); this.weapons.Add(w.eWeapon, w); }
        foreach (var c in this.unsortedCharacterData) if (c.isEnabled) { this.characterData.Add(c.eCharacter, c); c.Init(); }
        foreach (var m in this.maps.ToList()) if (!m.isEnabled) this.maps.Remove(m);
        foreach (var t in this.unsortedTomes) if (t.isEnabled) this.tomeData.Add(t.eTome, t);
        foreach (var e in this.unsortedEnemies) this.enemyData.Add(e.enemyName, e);
        foreach (var e in this.unsortedEncounters) this.encounterData.Add(e.encounterType, e);
        foreach (var a in this.unsortedAchievements) if (a.isEnabled) this.achievementsData.Add(a.internalName, a);
        foreach (var i in this.unsortedItems) if (i.isEnabled) { this.itemData.Add(i.eItem, i); i.GetDummyItem(); }
        foreach (var u in this.unsortedUnlockables)
        {
            MyAchievement req = u.GetUnlockRequirement();
            if (req != null && req.isEnabled) req.SetUnlockable(u);
        }
        foreach (var s in this.unsortedSkins)
        {
            if (!this.skinData.ContainsKey(s.character)) this.skinData.Add(s.character, new List<SkinData>());
            this.skinData[s.character].Add(s);
        }
        foreach (var h in this.unsortedHats) if (h.isEnabled) this.hatData.Add(h.eHat, h);
        DataManager.A_DataLoaded?.Invoke();
    }
}

public partial class PPController
{
    public void Start()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12 && this.ao != null)
        {
            this.ao.active = false;
            this.ao.enabled.Override(false);
        }
        SaveManager sm = SaveManager.__field_Instance;
        if (sm == null || sm.config == null) return;
        this.SetBloom(sm.config.cfVideoSettings.bloom);
        this.SetMotionBlur(sm.config.cfVideoSettings.motion_blur);
        this.SetAO(sm.config.cfVideoSettings.ambient_occlusion);
    }

    public void SetMotionBlur(int on) { this.motionBlur.enabled.value = on == 1; }
    public void SetAO(int on) { this.ao.enabled.value = on == 1; }

    public void OnSettingUpdated(string name, object oldValue, object newValue)
    {
        if (name == "bloom") this.SetBloom((int)newValue);
        else if (name == "motion_blur") this.SetMotionBlur((int)newValue);
        else if (name == "ambient_occlusion") this.SetAO((int)newValue);
    }
}

public partial class SlowmoPP
{
    public void Awake()
    {
        this.cg = this.volume.profile.GetSetting<ColorGrading>();
        this.lens = this.volume.profile.GetSetting<LensDistortion>();
        this.cg.colorFilter.value = Color.white;
        this.cg.postExposure.value = 0f;
        this.cg.saturation.value = 0f;
        this.lens.intensity.value = 0f;
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12) this.isCgEnabled = false;
        PlayerStatusEffects.A_StatusEffectAdded += this.OnStatusEffectAdded;
        PlayerStatusEffects.A_StatusEffectRemoved += this.OnStatusEffectRemoved;
        MyTime.A_TimeScaleChange += this.RefreshTimeFreeze;
    }

    private void FromCurrent()
    {
        this.fromColor = this.cg.colorFilter.value;
        this.fromExposure = this.cg.postExposure.value;
        this.fromSaturation = this.cg.saturation.value;
        this.fromLens = this.lens.intensity.value;
        this.timer = 0f;
    }

    public void StartTimeFreeze()
    {
        if (this.isCgEnabled) { this.cg.enabled.value = true; this.cg.active = true; }
        this.lens.enabled.value = true;
        this.lens.active = true;
        this.dExposure = 0.6f;
        this.dSaturation = -35f;
        this.desiredColor = new Color(0.5f, 1f, 1f, 1f);
        this.dLens = 20f;
        this.FromCurrent();
        this.isSlowmo = true;
        this.isDone = false;
    }

    public void EndTimeFreeze()
    {
        this.dExposure = 0f;
        this.dSaturation = 0f;
        this.desiredColor = Color.white;
        this.dLens = 0f;
        this.FromCurrent();
        this.isDone = true;
    }

    public void RefreshTimeFreeze()
    {
        bool was = this.isTimeFreeze;
        this.isTimeFreeze = MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze) || MyTime.__field_timeScale < 1f;
        if (was == this.isTimeFreeze) return;
        if (this.isTimeFreeze) this.StartTimeFreeze(); else this.EndTimeFreeze();
    }

    public void Update()
    {
        if (this.timer >= 1f) return;
        this.timer = Mathf.Min(1f, this.timer + MyTime.deltaTime / this.transitionTime);
        float e = UnityEngine.UIElements.Experimental.Easing.OutCirc(this.timer);
        this.cg.postExposure.value = Mathf.Lerp(this.fromExposure, this.dExposure, e);
        this.cg.saturation.value = Mathf.Lerp(this.fromSaturation, this.dSaturation, e);
        this.cg.colorFilter.value = Color.Lerp(this.fromColor, this.desiredColor, e);
        this.lens.intensity.value = Mathf.Lerp(this.fromLens, this.dLens, e);
        if (this.timer < 1f || !this.isDone) return;
        this.cg.enabled.value = false;
        this.lens.enabled.value = false;
        this.cg.active = false;
        this.lens.active = false;
        this.isSlowmo = false;
    }
}

public partial class DeathPP
{
    public void OnPlayerDied()
    {
        this.dead = true;
        if (!this.isEnabled) return;
        this.cg.enabled.value = true;
        this.cg.active = true;
        this.cg.postExposure.value = 2f;
    }

    public void Update()
    {
        if (!this.dead) return;
        float slow = Time.deltaTime * 0.5f;
        this.cg.postExposure.value = Mathf.Lerp(this.cg.postExposure.value, 0f, Time.deltaTime * 8f);
        this.cg.contrast.value = Mathf.Lerp(this.cg.contrast.value, this.deadContrast, slow);
        this.cg.saturation.value = Mathf.Lerp(this.cg.saturation.value, this.deadSaturation, slow);
        this.vignette.intensity.value = Mathf.Lerp(this.vignette.intensity.value, this.deadVignetteIntensity, slow);
        this.vignette.smoothness.value = Mathf.Lerp(this.vignette.smoothness.value, this.deadVignetteSmoothness, slow);
    }
}

public partial class QuickQuestsWindow
{
    public void TryInit()
    {
        if (this.quests != null) return;
        this.quests = new List<MyAchievement>();
        this.quests.AddRange(this.GetAllAchievements().Take(this.numMaxQuests));
    }

    public void Refresh()
    {
        if (DataManager.Instance == null) return;
        this.TryInit();
        this.quests.RemoveAll(q => q.IsCompleted());
        if (this.quests.Count < this.numMaxQuests) this.quests.AddRange(this.GetAllAchievements().Take(this.numMaxQuests - this.quests.Count));
        foreach (QuickQuestContainer c in this.containers) c.gameObject.SetActive(false);
        for (int i = 0; i < this.quests.Count; i++)
        {
            this.containers[i].gameObject.SetActive(true);
            this.containers[i].SetQuest(this.quests[i]);
        }
        this.allQuestsCompletedText.SetActive(this.quests.Count <= 0 && MyAchievements.AreAllQuestsCompleted());
        UiUtility.RebuildUi(this.transform);
    }
}

public partial class ShopItemData
{
    public override int CompareTo(UnlockableBase other)
    {
        if (other is ShopItemData o)
        {
            int c = this.sortingOrder.CompareTo(o.sortingOrder);
            if (c != 0) return c;
        }
        return this.GetPrice().CompareTo(other.GetPrice());
    }
}

public partial class CharacterDisplay
{
    public void OnMapSelectionEnabled()
    {
        if (!this.usingNonOwnedSkin) return;
        foreach (SkinData s in DataManager.Instance.GetSkins(this.currentCharacter.eCharacter))
            if ((int)s.skinType == 0) this.playerRenderer.SetSkin(s);
    }
}

public partial class TransitionUI
{
    public void StartLoadingMap(string mapName)
    {
        SaveManager sm = SaveManager.__field_Instance;
        if (mapName != this.sceneMainMenuName && GameManager.Instance != null && MapController.index == 0 && sm != null && sm.config.cfGameSettings.super_quick_resets == 1)
        {
            LoadingScreen.LoadInstant();
            return;
        }
        this.StartCoroutine(this.DoTransition(() => UnityEngine.SceneManagement.SceneManager.LoadScene(mapName), this.transitionTime, 0.5f));
        TransitionUI.A_MapTransitionStart?.Invoke();
    }
}

public partial class EnumSetting
{
    public override void ShowValue()
    {
        int v = this._settingValue is int i ? i : 0;
        if (this.options.Length == 0 || v < 0 || v >= this.options.Length)
        {
            Debug.LogError(string.Format("Setting {0} has invalid value. Value: {1}, options length: {2}", this._settingName, v, this.options.Length));
            return;
        }
        var sb = new System.Text.StringBuilder(ConfigSettingsUtility.GetSettingEnumLocalized(this.options[v]) + "\n<size=45%>");
        for (int k = 0; k < this.options.Length; k++)
        {
            sb.Append(k == v ? "<sprite name=\"CircleFilled\">" : "<sprite name=\"CircleHollow\">");
            if (k != this.options.Length - 1) sb.Append("  ");
        }
        this.valueText.text = sb.ToString();
    }
}

public partial class SliderSetting
{
    public override void ShowValue()
    {
        if (!(this._settingValue is float v)) return;
        this.valueText.SetTextWithoutNotify(string.Format(this.useWholeNumbers ? "{0:N0}" : "{0:F2}", v));
        this.slider.SetValueWithoutNotify(v);
    }
}

public partial class SteamLeaderboardsManagerNew
{
    static SteamLeaderboardsManagerNew()
    {
        leaderboardKillsAllTime = new Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew("kills", false, 200, 150, true);
        leaderboardKillsWeekly = new Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew("kills_weekly", false, 200, 150, true);
        leaderboardBannedPlayers = new Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew("banned_players", true, 1000, 1000, false);
        leaderboardNames = new() { leaderboardKillsAllTime, leaderboardKillsWeekly };
        lbNameToLeaderboard = new();
        cheaters = new();
        leaderboardFindResults = new();
        leaderboardScoresDownloadedResults = new();
        leaderboardScoresDownloadedLocalResults = new();
        leaderboardScoreUploadResults = new();
        uploadQueue = new();
        isLeaderboardUploadInProgress = false;
        uploadTimeoutSeconds = 10f;
    }
}

public partial class PlayerInput
{
    public void MovementInput()
    {
        this.moveHorizontal = MyInputManager.GetAxis(MyInputManager.MoveHorizontal);
        this.moveVertical = MyInputManager.GetAxis(MyInputManager.MoveVertical);
        if (ChallengesTracker.HasChallengeModifier("inverted_controls")) { this.moveHorizontal *= -1f; this.moveVertical *= -1f; }
        if (MyInputManager.GetButtonDown(MyInputManager.Jump) || (MyInputManager.GetButtonDown(MyInputManager.JumpBhop) && MyPlayer.Instance.playerMovement.CanJump(true)))
        {
            this.jumping = true;
            this.currentJumpBufferTick = 0;
        }
        this.holdingJump = MyInputManager.GetButton(MyInputManager.Jump);
        var cfg = SaveManager.__field_Instance.config.cfControlSettings;
        if (cfg.hold_crouch == 1) this.sliding = MyInputManager.GetButton(MyInputManager.Slide);
        else if (MyInputManager.GetButtonDown(MyInputManager.Slide)) this.sliding = !this.sliding;
        if (MyInputManager.GetButtonDown(MyInputManager.Interact)) this.interacting = true;
        if (!MyPlayer.Instance.inventory.weaponInventory.hasAimableWeapon) this.aiming = false;
        else if (cfg.hold_aim == 1) this.aiming = MyInputManager.GetButton(MyInputManager.Aim);
        else if (MyInputManager.GetButtonDown(MyInputManager.Aim)) this.aiming = !this.aiming;
        this.holdingWallrun = !this.hasWallrunActionBound || MyInputManager.GetButton(MyInputManager.Wallrun);
    }
}

public partial class GameManager
{
    public float GetStageTimeMax()
    {
        if (this.nextGetStageTime > MyTime.time) return this.lastFoundStageTime;
        this.nextGetStageTime = MyTime.time + this.getMaxStageTimeInterval;
        if (EnemyManager.Instance == null) return MapController.__field_currentStage.stageTimeline.GetStageTime();
        float t = EnemyManager.Instance.summonerController.GetStageTimeMax();
        if (ChallengesTracker.HasChallengeModifier("speedrun"))
            foreach (var m in ChallengesTracker.challengeModifiers)
                if (m is ChallengeModifierSpeedrun s) t = Mathf.Min(t, s.__field_timeLeftOnStage);
        this.lastFoundStageTime = t;
        return t;
    }
}

public partial class GameTimer
{
    public float GetForcedTime()
    {
        if (!ChallengesTracker.HasChallengeModifier("speedrun")) return -1f;
        foreach (var m in ChallengesTracker.challengeModifiers)
            if (m is ChallengeModifierSpeedrun s) return Mathf.Max(0f, s.timeLimitMinutes * 60f - MyTime.runTimer);
        return -1f;
    }
}

public partial class ResetRunUi
{
    public void Update()
    {
        bool blocked = MyPlayer.Instance == null || PlayerInput.IsConsoleOpen() || UiManager.Instance.encounterWindows.HasEncounter()
            || (MyTime.paused && !MyPlayer.Instance.IsDead()) || TransitionUI.Instance.isTransitioning;
        if (blocked) { if (this.holding) this.StopProgress(); return; }
        if (this.restarting) return;
        if (this.holding) this.UpdateBar();
        SaveManager sm = SaveManager.__field_Instance;
        if (sm == null || sm.config == null || sm.config.cfGameSettings.quick_reset == 0) return;
        if (MyInputManager.GetButtonDown(MyInputManager.QuickReset))
        {
            this.content.gameObject.SetActive(true);
            this.startedHoldingTime = Time.time;
            this.holding = true;
            this.UpdateBar();
            this.text.gameObject.SetActive(true);
            this.text.CrossFadeAlpha(0f, 0f, true);
            this.text.CrossFadeAlpha(1f, 0.15f, true);
        }
        if (!MyInputManager.GetButton(MyInputManager.QuickReset) && this.holding) this.StopProgress();
    }
}

public partial class GoldFilterUI
{
    public void Update()
    {
        if (this.timeLeft <= 0f) return;
        this.timeLeft = Mathf.Max(0f, this.timeLeft - MyTime.deltaTime);
        this.canvas.alpha = this.timeLeft > 1f ? Mathf.Lerp(this.canvas.alpha, 1f, MyTime.deltaTime * 5f) : this.timeLeft;
        Color c = this.goldenUi.color;
        c.a = Mathf.PingPong(MyTime.time * 0.25f, 0.1f) + 0.15f;
        this.goldenUi.color = c;
        // fmod(time * 0.1, 1)
        float e = UnityEngine.UIElements.Experimental.Easing.InOutQuad((MyTime.time * 0.1f) % 1f);
        this.lines1.Rotate(Vector3.forward, MyTime.deltaTime * 20f);
        this.lines2.Rotate(Vector3.forward, MyTime.deltaTime * -20f);
        this.lines1.localScale = Mathf.Lerp(this.lines1.localScale.x, Mathf.PingPong(MyTime.time, 0.5f) + 2f, e) * Vector3.one;
    }
}

public partial class StatsUi
{
    public StatsUi() : base()
    {
        this.spacers = new int[] { 7, 13, 19, 23 };
        this.statsToShow = new List<EStat>();
        foreach (int s in new[] { 0, 1, 47, 2, 4, 5, 17, 3, 12, 18, 19, 15, 16, 45, 9, 11, 10, 23, 24, 25, 46, 26, 30, 38, 29, 32, 31, 49, 39, 40, 41 }) this.statsToShow.Add((EStat)s);
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression
{
    public partial class MenuMeta
    {
        public int GetLastSelectedTier(EMap map) { this.VerifyMap(map); return this.mapsProgress[map].lastSelectTier; }
        public void SetTier(EMap map, int tier) { this.VerifyMap(map); this.mapsProgress[map].lastSelectTier = tier; }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
    public partial class MyAchievement
    {
        public bool IsVisible()
        {
            if (!this.isEnabled) return false;
            if (this.isHidden && !MyAchievements.IsUnlocked(this)) return false;
            string req;
            if (this.achievementType == EAchievementType.Skins && this.__field_unlockable is SkinData skin
                && !MyAchievements.IsUnlocked(DataManager.Instance.GetCharacterData(skin.character), out req)) return false;
            if (this.achievementType == EAchievementType.Challenges && this is ChallengeData ch)
            {
                if (!MyAchievements.IsUnlocked(DataManager.Instance.GetMap(ch.map), out req)) return false;
                if (!SaveManager.__field_Instance.progression.menuMeta.GetMapProgress(ch.map).completedTiers.Contains(ch.tier)) return false;
            }
            return true;
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class MyStats
    {
        public static void SetValueInternal(string statName, MyStat stat, float value)
        {
            if (stat.value > value) throw new Exception(string.Format("Stats should only increment: tried to set '{0}' to {1}, but current is {2}", statName, value, stat.value));
            stat.value = value;
            MyStats.hasUnsavedChanges = true;
            MyStats.A_StatUpdated?.Invoke(statName, stat);
        }
    }

    public static partial class TrackStats
    {
        public static void OnAchievementUnlocked(MyAchievement ach)
        {
            RunStats.achievements.Add(ach);
            MyStats.SetValueForce(EMyStat.questsCompleted.ToString(), SaveManager.__field_Instance.progression.achievements.Count);
            if (!(ach is ChallengeData)) return;
            MyAchievements.GetAchievementTypeProgress(EAchievementType.Challenges, out int done, out _, out _);
            MyStats.SetValueForce(EMyStat.challengesCompleted.ToString(), done);
        }
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyColorUtility
    {
        public static Color GetItemRarityColor(EItemRarity rarity)
        {
            switch ((int)rarity)
            {
                case 0: return MyColorUtility.commonColor;
                case 1: return MyColorUtility.uncommonColor;
                case 2: return MyColorUtility.rareColor;
                case 3: return MyColorUtility.legendaryColor;
                case 4: return new Color(1f, 0f, 0f, 1f);
                case 5: return new Color(1f, 1f, 1f, 1f);
                default: return new Color(0.5f, 0.5f, 0.5f, 1f);
            }
        }

        public static Color GetHealthBarColor(EHpBarColor color)
        {
            switch (color)
            {
                case EHpBarColor.White: return Color.white;
                case EHpBarColor.Yellow: return new Color(1f, 0.92156863f, 0.015686275f, 1f);
                case EHpBarColor.Blue: return new Color(0f, 0f, 1f, 1f);
                case EHpBarColor.Magenta: return new Color(1f, 0f, 1f, 1f);
                default: return new Color(1f, 0f, 0f, 1f);
            }
        }
    }
}

namespace Assets.Scripts.Actors.Player
{
    public partial class MyPlayer
    {
        public void StartPlayer(ECharacter character, Vector3 direction)
        {
            CharacterData data = DataManager.Instance.GetCharacterData(character);
            this.inventory = MapController.GetPlayerInventory(data);
            this.CalculateBaseDamage();
            this.playerRenderer.SetCharacter(data, this.inventory, direction);
            this.gameObject.SetActive(true);
            this.spawnDir = direction;
            this.RefreshSize(data, direction, 1f);
            this.hasStarted = true;
            MyPlayer.A_PlayerInventoryInitialized?.Invoke(this.inventory);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class InventoryUtility
    {
        private static ItemBase PlayerItem(EItem item)
        {
            MyPlayer p = MyPlayer.Instance;
            return p == null || p.inventory == null ? null : p.inventory.itemInventory.GetItem(item);
        }
        public static int GetNumExtraWeaponLevels() => PlayerItem(EItem.Pot) is ItemPotSteel pot ? pot.weaponLevels : 0;
        public static int GetNumExtraTomeLevels() => PlayerItem(EItem.WizardsHat) is ItemWizardsHat hat ? hat.tomeLevels : 0;
        public static int GetWeaponMaxLevel() => 40 + GetNumExtraWeaponLevels();
        public static int GetTomeMaxLevel() => 99 + GetNumExtraTomeLevels();
    }

    public partial class Rarity
    {
        public static EItemRarity GetItemRarity(float luck)
        {
            var rarities = new List<EItemRarity>();
            var weights = new List<float>();
            float[] w = { 70f, 15f, 6f, 1.5f };
            for (int i = 0; i < 4; i++)
                if (RunUnlockables.availableItems[(EItemRarity)i].Count > 0) { rarities.Add((EItemRarity)i); weights.Add(w[i]); }
            if (weights.Count == 0) return EItemRarity.Common;
            float[] arr = weights.ToArray();
            Rarity.CalculateRarityWeights(arr, luck);
            float r = UnityEngine.Random.Range(0f, 1f), acc = 0f;
            for (int i = 0; i < arr.Length; i++) { acc += arr[i]; if (acc >= r) return rarities[i]; }
            return EItemRarity.Common;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
    public partial class EncounterUtility
    {
        static EncounterUtility()
        {
            upgradableStatsShrines = Stats(0, 1, 2, 3, 4, 5, 9, 10, 11, 12, 15, 16, 17, 18, 19, 23, 24, 25, 26, 29, 30, 31, 32, 39, 40, 41, 38, 46);
            upgradableStatsChaosAndGamble = Stats(0, 1, 2, 3, 4, 5, 9, 10, 11, 12, 15, 16, 17, 18, 19, 23, 24, 25);
            upgradableStatsBalanceShrine = Stats(0, 1, 2, 3, 4, 5, 9, 10, 11, 12, 15, 17, 18, 19, 23, 24, 25, 26, 27, 29, 30, 31, 32, 40, 41);
        }

        private static List<EStat> Stats(params int[] ids) => ids.Select(i => (EStat)i).ToList();

        private static List<EStat> Pick(List<EStat> from, int amount)
        {
            var left = new List<EStat>(from);
            var res = new List<EStat>();
            for (int i = 0; i < amount; i++)
            {
                int k = MyRandom.random.Next(0, left.Count);
                res.Add(left[k]);
                left.RemoveAt(k);
            }
            return res;
        }

        public static List<EStat> GetRandomStats(int amount) => Pick(EncounterUtility.upgradableStatsShrines, amount);
        public static List<EStat> GetRandomStatsChaosAndGamble(int amount) => Pick(EncounterUtility.upgradableStatsChaosAndGamble, amount);
        public static List<EStat> GetRandomStatsBalanceShrine(int amount) => Pick(EncounterUtility.upgradableStatsBalanceShrine, amount);
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class StatInventory
    {
        public void ChangeStat(StatModifier stat, bool permanent, float timeout, bool addToShrineLog)
        {
            if (permanent)
            {
                if (!this.permanentChanges.ContainsKey(stat.stat)) this.permanentChanges.Add(stat.stat, new List<StatModifier>());
                this.permanentChanges[stat.stat].Add(stat);
                if (addToShrineLog && UiManager.Instance != null) UiManager.Instance.shrineLogs.AddLog(stat, true);
            }
            else
            {
                if (!this.temporaryChanges.ContainsKey(stat.stat)) this.temporaryChanges.Add(stat.stat, new List<TemporaryStat>());
                var t = (TemporaryStat)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(TemporaryStat));
                t.modifier = stat;
                t.expirationTime = MyTime.time + timeout;
                this.temporaryChanges[stat.stat].Add(t);
            }
            this.refreshStats.Add(stat.stat);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponBase
    {
        public void Upgrade(List<StatModifier> upgradeOffer)
        {
            this.level += 1;
            if (upgradeOffer == null || upgradeOffer.Count == 0) return;
            this.upgrades.Add(upgradeOffer);
            foreach (StatModifier m in upgradeOffer) this.UpdateStat(m.stat);
        }
    }
}

namespace Assets.Scripts.UI.InGame.Levelup
{
    public partial class EncounterWindows
    {
        public void AddEncounter(EEncounter rewardWindowType)
        {
            if (MyPlayer.Instance != null && MyPlayer.Instance.isTeleporting) { EncounterWindows.nextMapQueue.Add(rewardWindowType); return; }
            this.rewardQueue.Enqueue(rewardWindowType);
            if (!this.__field_encounterInProgress) this.PopReward();
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes
{
    public partial class CFOtherSettings
    {
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "SAVES") };
    }

    public partial class CFVisualsSettings
    {
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "VISUALS"), new SettingHeader(6, "ADVANCED") };
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
    public partial class CFVideoSettings
    {
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "SCREEN"), new SettingHeader(7, "GRAPHICS") };
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes
{
    public partial class CFAudioSettings
    {
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "AUDIO") };
    }
}
