using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Utility;

// Hand-ported: run progression (weapon stats, offers, random items), timers and small display helpers.
public partial class DataManager
{
    public SkinData GetSkin(ECharacter character, int savedIndex)
    {
        List<SkinData> l = this.skinData[character];
        return l[savedIndex < 0 || savedIndex >= l.Count ? 0 : savedIndex];
    }
}

public partial class QuickQuestsWindow
{
    public int GetTie(MyAchievement a)
    {
        if (this.randomTieBreaker == null) this.randomTieBreaker = new Dictionary<MyAchievement, int>();
        if (this.randomTieBreaker.TryGetValue(a, out int v)) return v;
        v = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        this.randomTieBreaker[a] = v;
        return v;
    }
}

public partial class ShopItemData
{
    public int GetMaxLevel()
    {
        string a = this.eShopItem == EShopItem.Weapons ? "a_weaponSlots" : this.eShopItem == EShopItem.Tomes ? "a_tomeSlots" : null;
        if (a == null) return this.maxLevel;
        return (MyAchievements.IsUnlockedInternalNameAch(a) ? 1 : 0) + (MyAchievements.IsUnlockedInternalNameAch(a + "2") ? 1 : 0);
    }

    public bool IsMaxLevel() => SaveManager.__field_Instance.progression.shopItems[this.eShopItem] >= this.GetMaxLevel();
}

public partial class CharacterDisplay
{
    public void OnCharacterSelected(CharacterData characterData)
    {
        if (characterData == null || this.currentCharacter == characterData) return;
        CharacterData c = characterData.isEnabled ? characterData : null;
        this.currentCharacter = c;
        if (c == null) return;
        this.playerRenderer.SetCharacter(c, null, Vector3.zero);
        this.playerRenderer.SetIdle();
        this.playerRenderer.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        if (!MyAchievements.IsUnlocked(c, out string _)) this.playerRenderer.SetMaterial(this.lockedMaterial);
    }
}

public partial class StatsUi
{
    public static string FormatStat(EStat stat, float value)
    {
        switch ((int)stat)
        {
            case 4: case 5: case 15: case 17: case 18: case 27: case 30: case 38: return string.Format("{0:N0}%", value * 100f);
            case 9: case 10: case 11: case 12: case 23: case 24: case 31: case 39: case 40: case 41: case 49: return string.Format("{0:N1}x", value);
            case 19: return string.Format("{0:N1}x", value + value);
            case 25: return string.Format("{0:N2}x", value);
            case 32: return string.Format("{0:N1}x", Mathf.Min(value, 10f));
            default: return string.Format("{0:N0}", value);
        }
    }
}

public partial class GameTimer
{
    public void UpdateTimer(float time, TextMeshProUGUI textMesh, bool useClock, ref int lastMinutes, ref int lastSeconds, bool useSpeedrunModifier)
    {
        if (useSpeedrunModifier)
        {
            float forced = this.GetForcedTime();
            if (forced >= 0f) time = Mathf.Min(time, forced);
        }
        int m = Mathf.FloorToInt(time / 60f), s = Mathf.FloorToInt(time % 60f);
        if (lastMinutes == m && lastSeconds == s) return;
        lastMinutes = m;
        lastSeconds = s;
        textMesh.text = string.Format(useClock ? "<size=110%><sprite name=clock></size> {0}:{1:00}" : "{0}:{1:00}", m, s);
    }

    public void UpdateTimers()
    {
        this.UpdateTimer(MyTime.runTimer, this.t_timerRun, true, ref this.lastRunMinutes, ref this.lastRunSeconds, false);
        if (EnemyManager.Instance == null || !EnemyManager.Instance.enabledWaves) return;
        GameManager gm = GameManager.Instance;
        bool crypt = gm.__field_isCrypt;
        float t;
        if (crypt)
        {
            if (!gm.__field_isDungeonTimerStarted) { this.t_timerStage.text = string.Empty; return; }
            if (!this.isRed)
            {
                this.isRed = true;
                this.t_timerStage.color = Color.red;
                this.t_timerStage.fontSize = 50f;
            }
            t = Mathf.Clamp(gm.__field_dungeonTimeToComplete - MyTime.cryptTimer, 0f, gm.__field_dungeonTimeToComplete);
        }
        else
        {
            bool swarm = EnemyManager.Instance.IsFinalSwarm();
            if (swarm != this.isRed)
            {
                this.isRed = swarm;
                this.t_timerStage.color = swarm ? Color.red : Color.white;
            }
            if (swarm) t = MyTime.finalSwarmTimer;
            else { float max = gm.GetStageTimeMax(); t = Mathf.Clamp(max - MyTime.stageTimer, 0f, max); }
        }
        this.UpdateTimer(t, this.t_timerStage, crypt, ref this.lastStageMinutes, ref this.lastStageSeconds, true);
        if (!crypt && this.t_timerStage.fontSize > this.fontSizeDefault) this.t_timerStage.fontSize = this.fontSizeDefault;
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class TrackStats
    {
        public static void OnInteracted(BaseInteractable interactable, bool success)
        {
            if (interactable == null || !success) return;
            if (interactable is InteractablePot) { TrackStats.AddValue(EMyStat.potsBroken, 1); TrackStats.A_PotBroken?.Invoke(); }
            if (interactable is InteractableShrineMagnet) TrackStats.AddValue(EMyStat.shrineSucc, 1);
        }
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyColorUtility
    {
        public static Color GetRarityColorBackground(EItemRarity rarity) => Color.Lerp(GetItemRarityColor(rarity), Color.black, 0.8f);

        public static Color GetRarityColorBackground(ERarity rarity)
        {
            Color c;
            switch ((int)rarity)
            {
                case 0: c = newColor; break;
                case 2: c = uncommonColor; break;
                case 3: c = rareColor; break;
                case 4: c = epicColor; break;
                case 5: c = legendaryColor; break;
                default: c = commonColor; break;
            }
            return Color.Lerp(c, Color.black, 0.8f);
        }

        public static Color GetStatCategoryColor(EStatCategory statCategory) => statCategoryColors[statCategory];

        public static Color GetDamageEffectColor(EDamageEffect effect)
        {
            switch (effect)
            {
                case EDamageEffect.Bonk: return bonkColor;
                case EDamageEffect.Megacrit: return critMegaColor;
                case EDamageEffect.Poison: return poisonColor;
                case EDamageEffect.Fire: return fireColor;
                case EDamageEffect.Execute: return executeColor;
                case EDamageEffect.Cursed: return new Color(0.5f, 0.5f, 0.5f, 1f);
                case EDamageEffect.Echo: return echoColor;
                case EDamageEffect.Bloodmark: return bloodmarkColor;
                default: throw new Exception("Color not implemented for effect: " + effect);
            }
        }

        public static Color GetRankColor(int rank)
        {
            switch (rank / 40)
            {
                case 0: return rankTier1Color;
                case 1: return rankTier2Color;
                case 2: return rankTier3Color;
                case 3: return rankTier4Color;
                case 4: return rankTier5Color;
                default: return rankTier6Color;
            }
        }

        public static Color PickupToColor(EPickup ePickup)
        {
            Color c = Color.white;
            switch (ePickup)
            {
                case EPickup.Health: c = healthColor; break;
                case EPickup.Nuke: c = Color.black; break;
                case EPickup.Time: c = timeFreezeColor; break;
                case EPickup.Shield: c = shieldColor; break;
                case EPickup.Rage: c = rageColor; break;
                case EPickup.Haste: c = hasteColor; break;
                case EPickup.Stonks: c = stonksColor; break;
                case EPickup.Magnet: c = magnetColor; break;
            }
            return Color.Lerp(c, Color.white, 0.2f);
        }
    }
}

namespace Assets.Scripts.UI.InGame.Levelup
{
    public partial class EncounterWindows
    {
        public void OnPortalClosed()
        {
            if (!MapController.IsFirstStage())
                foreach (EEncounter e in EncounterWindows.nextMapQueue.ToList()) this.AddEncounter(e);
            EncounterWindows.nextMapQueue = new List<EEncounter>();
        }

        public void RewardFinished()
        {
            this.activeEncounterWindow.OnClose();
            this.activeEncounterWindow = null;
            this.__field_encounterInProgress = false;
            this.closedEncounterThisFrame = true;
            if (this.rewardQueue.Count > 0)
            {
                while (this.rewardQueue.Count > 1 && (int)this.rewardQueue.Peek() == 0 && this.IsPlayerMaxed()) this.rewardQueue.Dequeue();
                this.PopReward();
                return;
            }
            MyTime.Unpause();
            EncounterWindows.A_WindowClosed?.Invoke();
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class StatInventory
    {
        public void Tick()
        {
            if (this.temporaryChanges.Count > 0)
            {
                var empty = new List<EStat>();
                foreach (var kv in this.temporaryChanges)
                {
                    for (int i = kv.Value.Count - 1; i >= 0; i--)
                        if (MyTime.time >= kv.Value[i].expirationTime) { kv.Value.RemoveAt(i); this.refreshStats.Add(kv.Key); }
                    if (kv.Value.Count <= 0) empty.Add(kv.Key);
                }
                foreach (EStat s in empty) this.temporaryChanges.Remove(s);
            }
            if (this.refreshStats.Count <= 0) return;
            HashSet<EStat> changed = this.refreshStats;
            this.refreshStats = new HashSet<EStat>(); // swapped first so a listener may change stats
            foreach (EStat s in changed) StatInventory.A_StatsChanged?.Invoke(s);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponBase
    {
        public WeaponBase(WeaponData data) : base()
        {
            this.weaponStats = new Dictionary<EStat, float>();
            this.__field_enabled = true;
            this.level = 1;
            this.weaponData = data;
            this.upgrades = new List<List<StatModifier>>();
            if (data.eWeapon == EWeapon.BloodMagic) this.passive = new WeaponPassiveBloodMagic(this);
            else if (data.eWeapon == EWeapon.Dice) this.passive = new WeaponPassiveDice(this);
            this.passive?.Init();
            foreach (EStat s in data.baseStats.Keys.ToList()) this.UpdateStat(s);
        }

        public void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
        {
            if (modifier.modifyType == EStatModifyType.Flat) flatValues += modifier.GetModificationTotal(amount);
            else if (modifier.modifyType == EStatModifyType.Addition) additionValues += modifier.GetModificationTotal(amount);
            else if (modifier.modifyType == EStatModifyType.Multiplication) multiplicationValues *= modifier.GetModificationTotal(amount);
        }

        private float ComputeStat(EStat stat, StatModifier extra)
        {
            float flat = 0f, add = 0f, mul = 1f;
            foreach (List<StatModifier> u in this.upgrades)
                foreach (StatModifier m in u)
                    if (m.stat == stat) this.ApplyStatModifier(m, 1, ref flat, ref add, ref mul);
            if (this.passive != null && this.passive.statModifiers != null && this.passive.statModifiers.TryGetValue(stat, out StatModifiersContainer c))
                foreach (StatModifier m in c.GetModifiers()) this.ApplyStatModifier(m, 1, ref flat, ref add, ref mul);
            if (extra != null) this.ApplyStatModifier(extra, 1, ref flat, ref add, ref mul);
            return (this.weaponData.GetBaseStat(stat) + flat) * (add + 1f) * mul;
        }

        public void UpdateStat(EStat stat)
        {
            this.weaponStats[stat] = this.ComputeStat(stat, null);
            WeaponBase.A_WeaponStatUpdate?.Invoke(stat, this.weaponData.eWeapon);
        }

        public float GetTestUpdateStat(EStat stat, StatModifier testUpgrade) => this.ComputeStat(stat, testUpgrade);
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
    public partial class EncounterUtility
    {
        public static float GetRandomStatValue(EStat stat, out EStatModifyType type)
        {
            type = EStatModifyType.Flat;
            switch ((int)stat)
            {
                case 0: return 15f;
                case 1: return 20f;
                case 2: case 3: return 5f;
                case 4: case 5: case 18: case 30: return 0.05f;
                case 16: case 45: case 46: return 1f;
                case 17: return 0.06f;
                case 27: return 0.1f;
                case 38: return 0.08f;
            }
            float v;
            switch ((int)stat)
            {
                case 9: case 10: case 25: v = 0.08f; break;
                case 11: case 19: case 23: case 24: case 26: case 40: v = 0.1f; break;
                case 12: v = 0.12f; break;
                case 15: v = 0.06f; break;
                case 29: v = 0.2f; break;
                case 31: case 32: case 49: v = 0.075f; break;
                case 39: v = 0.15f; break;
                case 41: v = 0.05f; break;
                default: return 0f;
            }
            type = EStatModifyType.Addition;
            return v;
        }

        public static List<EncounterOffer> GetRandomStatOffers(int amount, bool forceLegendary = false, bool useShrineStats = true)
        {
            var offers = new List<EncounterOffer>();
            foreach (EStat s in useShrineStats ? GetRandomStats(amount) : GetRandomStatsChaosAndGamble(amount))
            {
                var o = new EncounterOffer();
                o.rarity = forceLegendary ? ERarity.Legendary : (ERarity)Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck));
                float v = GetRandomStatValue(s, out EStatModifyType t);
                var m = new StatModifier { stat = s, modifyType = t, modification = (float)Math.Round(v * Rarity.GetMultiplier(o.rarity), 3) };
                o.effects = new EffectStat[] { new EffectStat { effectType = EEncounterEffect.StatChange, statModifier = m } };
                offers.Add(o);
            }
            return offers;
        }

        public static List<EncounterOffer> GetBalanceShrineOffers(int amount)
        {
            List<EStat> stats = GetRandomStatsBalanceShrine(amount * 2);
            var offers = new List<EncounterOffer>();
            for (int i = 0; i < amount; i++)
            {
                var o = new EncounterOffer { rarity = ERarity.Rare };
                var fx = new EffectStat[2];
                for (int k = 0; k < 2; k++)
                    fx[k] = new EffectStat
                    {
                        effectType = EEncounterEffect.StatChangeBalanceShrine,
                        statModifier = new StatModifier { stat = stats[i * 2 + k], modifyType = EStatModifyType.Multiplication, modification = k == 1 ? 0.5f : 2f }
                    };
                o.effects = fx;
                offers.Add(o);
            }
            return offers;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class InventoryUtility
    {
        private static Dictionary<EItemRarity, List<ItemData>> CopyItems(Func<ItemData, bool> keep)
        {
            var d = new Dictionary<EItemRarity, List<ItemData>>();
            foreach (var kv in RunUnlockables.availableItems) d.Add(kv.Key, kv.Value.Where(keep).ToList());
            return d;
        }

        private static void Draw(List<ItemData> from, List<ItemData> to)
        {
            if (from.Count <= 0) return;
            int k = MyRandom.random.Next(0, from.Count);
            to.Add(from[k]);
            from.RemoveAt(k);
        }

        public static List<ItemData> GetRandomItemsMoai(int moaiLuckMode)
        {
            var items = CopyItems(i => true);
            var res = new List<ItemData>();
            int n = moaiLuckMode != 0 ? 3 : 2;
            for (int i = 0; i < n; i++)
            {
                float luck = PlayerStats.GetStat(EStat.Luck);
                EItemRarity r = Rarity.GetItemRarity(moaiLuckMode == 0 ? luck * 0.5f : moaiLuckMode == 2 ? luck * 1.5f : luck);
                Draw(items[moaiLuckMode == 3 ? (EItemRarity)3 : r], res);
            }
            return res;
        }

        public static List<ItemData> GetRandomItemsShadyGuy(EItemRarity itemRarity)
        {
            // item 79 is only offered once in 400
            var items = CopyItems(i => (int)i.eItem != 79 || UnityEngine.Random.Range(0f, 1f) <= 0.0025f);
            var res = new List<ItemData>();
            for (int i = 0; i < 3; i++)
            {
                EItemRarity r = Rarity.GetItemRarity(PlayerStats.GetStat(EStat.Luck) * 0.5f);
                Draw(items[r < itemRarity ? itemRarity : r], res);
            }
            return res;
        }

        public static List<IUpgradable> GetRandomUpgrades()
        {
            var all = new List<IUpgradable>();
            all.AddRange(UnlockUtility.GetAvailableWeapons());
            all.AddRange(UnlockUtility.GetAvailableTomes());
            var owned = new List<IUpgradable>();
            var fresh = new List<IUpgradable>();
            foreach (IUpgradable u in all)
            {
                int level = u.GetLevel();
                if (level >= u.GetMaxLevel()) continue;
                if (level > 0) owned.Add(u);
                else if (InventoryUtility.CanUnlockItem(u)) fresh.Add(u);
            }
            var res = new List<IUpgradable>();
            int n = Mathf.Min(3, owned.Count + fresh.Count);
            for (int i = 0; i < n; i++)
            {
                List<IUpgradable> from = fresh.Count <= 0 ? owned : owned.Count <= 0 ? fresh : MyRandom.random.NextDouble() < 1f / n ? owned : fresh;
                IUpgradable u = from[MyRandom.random.Next(0, from.Count)];
                from.Remove(u);
                res.Add(u);
            }
            return res;
        }
    }
}
