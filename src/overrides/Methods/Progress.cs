using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;

// Hand-ported from the recovered bodies (same order of operations).
namespace Assets.Scripts.Saves___Serialization.Progression
{
    public partial class MenuMeta
    {
        public int GetHighestCompletedTier(EMap map)
        {
            this.VerifyMap(map);
            int best = -1;
            foreach (int tier in this.mapsProgress[map].completedTiers) if (tier > best) best = tier;
            return best;
        }
        public bool IsTierCompleted(EMap map, int tier)
        {
            this.VerifyMap(map);
            return this.mapsProgress[map].completedTiers.Contains(tier);
        }
        public void SetTierCompletion(EMap map, int tier)
        {
            this.VerifyMap(map);
            if (!this.mapsProgress[map].completedTiers.Contains(tier)) this.mapsProgress[map].CompleteTier(tier);
        }
    }
}
namespace Assets.Scripts.Saves___Serialization.SaveFiles
{
    public partial class ProgressionSaveFile
    {
        public ProgressionSaveFile() : base()
        {
            this.shopItems = new Dictionary<EShopItem, int>();
            this.characterProgression = new Dictionary<ECharacter, CharacterProgression>();
            this.achievements = new HashSet<string>();
            this.claimedAchievements = new HashSet<string>();
            this.purchases = new HashSet<string>();
            this.inactivated = new HashSet<string>();
            this.menuMeta = new MenuMeta();
            this.newUnlockables = new HashSet<string>();
            this.newShopItems = new HashSet<string>();
            this.newMaps = new HashSet<string>();
        }
        public void CompleteAchievement(MyAchievement achievement)
        {
            UnlockableBase unlockable = achievement.__field_unlockable;
            if (unlockable != null)
            {
                if (unlockable is ShopItemData) this.newShopItems.Add(unlockable.GetInternalName());
                else if (unlockable is MapData) this.newMaps.Add(unlockable.GetInternalName());
                else if (unlockable is CharacterData || unlockable is WeaponData || unlockable is TomeData || unlockable is ItemData || unlockable is HatData) this.newUnlockables.Add(unlockable.GetInternalName());
            }
            this.hasNewQuestDone = true;
            this.achievements.Add(achievement.internalName);
        }
        public CharacterProgression GetCharacterProgression(ECharacter character)
        {
            if (!this.characterProgression.ContainsKey(character)) this.characterProgression.Add(character, new CharacterProgression());
            return this.characterProgression[character];
        }
        public bool HasShopItem(EShopItem eShopItem) { return this.shopItems[eShopItem] > 0; }
        public bool PurchaseShopItem(ShopItemData shopItemData)
        {
            if (!shopItemData.CanBuy()) return false;
            int price = shopItemData.GetPrice();
            this.silver -= price;
            ProgressionSaveFile.A_SilverChanged?.Invoke(-price);
            this.shopItems[shopItemData.eShopItem] = this.shopItems[shopItemData.eShopItem] + 1;
            return true;
        }
        public bool RefundShopItem(ShopItemData shopItemData)
        {
            if (!shopItemData.CanRefund()) return false;
            this.AddSilver(shopItemData.GetRefundPrice());
            this.shopItems[shopItemData.eShopItem] = this.shopItems[shopItemData.eShopItem] - 1;
            return true;
        }
        public bool PurchaseUnlockable(UnlockableBase unlockable)
        {
            if (SaveManager.__field_Instance.progression.silver < unlockable.GetPrice()) return false;
            if (this.purchases.Contains(unlockable.GetInternalName())) return false;
            this.RemoveSilver(unlockable.GetPrice());
            this.purchases.Add(unlockable.GetInternalName());
            ProgressionSaveFile.A_UnlockablePurchased?.Invoke(unlockable);
            return true;
        }
    }
}
namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs
{
    public partial class Preferences
    {
        public void Init()
        {
            foreach (ECharacter c in Enum.GetValues(typeof(ECharacter))) if (!this.characterSkins.ContainsKey(c)) this.characterSkins.Add(c, 0);
            foreach (ECharacter c in Enum.GetValues(typeof(ECharacter))) if (!this.characterHats.ContainsKey(c)) this.characterHats.Add(c, (EHat)0);
        }
        public EHat GetCharacterHat(ECharacter character)
        {
            if (!this.characterHats.ContainsKey(character)) this.characterHats.Add(character, (EHat)0);
            return this.characterHats[character];
        }
    }
}
namespace Assets.Scripts.Saves___Serialization.Progression.Unlocks
{
    public static partial class MyAchievements
    {
        public static bool IsPurchased(UnlockableBase unlockable)
        {
            if (unlockable == null) return false;
            return unlockable.GetPrice() <= 0 || SaveManager.__field_Instance.progression.purchases.Contains(unlockable.GetInternalName());
        }
        public static bool IsActivated(UnlockableBase unlockable)
        {
            if (unlockable == null || !unlockable.isEnabled) return false;
            if (!unlockable.canAlwaysToggle && (unlockable.GetPrice() <= 0 || unlockable.GetUnlockRequirement() == null)) return true;
            return !SaveManager.__field_Instance.progression.inactivated.Contains(unlockable.GetInternalName());
        }
        public static bool CanToggleActivation(UnlockableBase unlockable)
        {
            if (unlockable == null || SaveManager.__field_Instance.progression.shopItems[(EShopItem)8] <= 0) return false;
            if (unlockable.canAlwaysToggle) return true;
            if (unlockable.GetPrice() <= 0 || unlockable.GetUnlockRequirement() == null) return false;
            return !(unlockable is CharacterData || unlockable is HatData);
        }
        public static void SyncToSteamAchievements() { }   // no Steam in the browser
        public static void TryStartStatTracking()
        {
            if (DataManager.Instance == null || !SaveManager.loaded || MyAchievements.startedTracking) return;
            MyAchievements.startedTracking = true;
            foreach (MyAchievement ach in DataManager.Instance.unsortedAchievements)
            {
                if (MyAchievements.IsUnlocked(ach) || string.IsNullOrEmpty(ach.statName)) continue;
                if (MyStats.GetStat(ach.statName) >= (float)ach.targetValue) { MyAchievements.TryUnlock(ach.internalName); continue; }
                if (SaveManager.__field_Instance.progression.achievements.Contains(ach.internalName)) continue;
                if (!MyAchievements.statTrackers.ContainsKey(ach.statName)) MyAchievements.statTrackers.Add(ach.statName, new List<MyAchievement>());
                MyAchievements.statTrackers[ach.statName].Add(ach);
            }
        }
        public static void Update()
        {
            if (MyAchievements.queuedStatNames.Count <= 0 || Time.time <= MyAchievements.nextStatTrackersCheck) return;
            MyAchievements.nextStatTrackersCheck = Time.time + MyAchievements.statTrackersCooldown;
            List<MyStat> queued = MyAchievements.queuedStatNames.ToList();
            MyAchievements.queuedStatNames.Clear();
            foreach (MyStat stat in queued)
            {
                var done = new List<MyAchievement>();
                foreach (MyAchievement ach in MyAchievements.statTrackers[stat.name])
                    if (stat.value >= (float)ach.targetValue) { MyAchievements.TryUnlock(ach.internalName); done.Add(ach); }
                foreach (MyAchievement ach in done) MyAchievements.statTrackers[stat.name].Remove(ach);
                if (MyAchievements.statTrackers[stat.name].Count == 0) MyAchievements.statTrackers.Remove(stat.name);
            }
        }
    }
}
