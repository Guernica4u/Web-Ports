using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Saves___Serialization.Progression.Stats;

// Hand-ported progression / achievements / challenges members.
//
// Evidence for every body here: the shipped IL2CPP output kept in
// src/Megabonk/Library/Bee/artifacts/WebGL/il2cppOutput/cpp/Assembly-CSharp__*.cpp
// (the same ground truth the QA passes use), cross-checked with
// `python tools/disasm.py <Class> <method>` where the C++ went through a
// helper. The decompiler emitted `throw new NullReferenceException()` merge
// points for native null dereferences; the ports below keep those null-deref
// semantics by writing the straight-line C# that would throw at the same spot,
// instead of a throw that can fire on a normal path.
//
// Helper prefix for this file: Pg_.

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class MyStats
    {
        // disasm 0x408A70: dictionary miss allocates the entry with the real
        // MyStat ctor (name = statName, value = 0), then writes `value` directly
        // (no "stats should only increment" check - that is SetValueInternal).
        public static void SetValueForce(string statName, float value)
        {
            if (!SaveManager.__field_Instance.stats.stats.ContainsKey(statName))
                SaveManager.__field_Instance.stats.stats.Add(statName, new global::Assets.Scripts.Saves___Serialization.Progression.Stats.MyStat(statName, 0f));
            global::Assets.Scripts.Saves___Serialization.Progression.Stats.MyStat stat = SaveManager.__field_Instance.stats.stats[statName];
            stat.value = value;
            MyStats.hasUnsavedChanges = true;
            if (MyStats.A_StatUpdated == null) return;
            MyStats.A_StatUpdated(statName, SaveManager.__field_Instance.stats.stats[statName]);
        }

        // disasm 0x4082A0: missing key returns 0, otherwise the stored value.
        public static float GetStat(string statName)
        {
            if (!SaveManager.__field_Instance.stats.stats.ContainsKey(statName)) return 0f;
            return SaveManager.__field_Instance.stats.stats[statName].value;
        }

        // disasm 0x408410: plain ContainsKey on the stats dictionary.
        public static bool HasStat(string statName)
        {
            return SaveManager.__field_Instance.stats.stats.ContainsKey(statName);
        }

        // WebGL platform shim. Native 0x408F20 walks the save stats and pulls
        // any higher Steam value back with SetValueForce; the browser build has
        // no Steam client (the steam_api native library is not part of it), so
        // SteamUserStats.GetStat would only fail at runtime. The companion
        // MyAchievements.SyncToSteamAchievements is a no-op for the same reason.
        public static void SynToSteamStats()
        {
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
    public abstract partial class UnlockableBase
    {
        public virtual string GetName()
        {
            if (this.localizedName.IsEmpty) return "";
            Dictionary<string, string> keys = this.GetKeysName();
            if (keys != null && keys.Count > 0) return this.localizedName.GetLocalizedString(this.GetKeysName());
            return this.localizedName.GetLocalizedString();
        }

        public virtual string GetDescription()
        {
            if (this.localizedDescription.IsEmpty) return "";
            Dictionary<string, string> keys = this.GetKeysDesc();
            if (keys != null && keys.Count > 0) return this.localizedDescription.GetLocalizedString(this.GetKeysDesc());
            return this.localizedDescription.GetLocalizedString();
        }

        public Dictionary<string, string> GetKeysDesc()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            foreach (global::Assets.Scripts.Saves___Serialization.Progression.LocalizationKey localizationKey in this.serializedLocalizationKeys)
                keys.Add(localizationKey.key, localizationKey.localizedValue.GetLocalizedString());
            return keys;
        }

        public Dictionary<string, string> GetKeysName()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            foreach (global::Assets.Scripts.Saves___Serialization.Progression.LocalizationKey localizationKey in this.serializedLocalizationKeysName)
                keys.Add(localizationKey.key, localizationKey.localizedValue.GetLocalizedString());
            return keys;
        }

        public bool CanBuy()
        {
            SaveManager saveManager = SaveManager.__field_Instance;
            if (saveManager == null || saveManager.progression == null) throw new NullReferenceException();
            return saveManager.progression.silver >= this.GetPrice();
        }

        public virtual int CompareTo(UnlockableBase other)
        {
            int comparison = this.GetPrice().CompareTo(other.GetPrice());
            if (comparison != 0) return comparison;
            return this.sortingPriority.CompareTo(other.sortingPriority);
        }
    }

    public partial class MyAchievement
    {
        public Texture GetIcon()
        {
            if (this.__field_unlockable != null) return this.__field_unlockable.GetIcon();
            return this.icon;
        }

        public bool IsClaimed()
        {
            SaveManager saveManager = SaveManager.__field_Instance;
            if (saveManager == null || saveManager.progression == null || saveManager.progression.claimedAchievements == null) throw new NullReferenceException();
            return saveManager.progression.claimedAchievements.Contains(this.internalName);
        }

        // disasm 0x403BA0: "value" is only added when one of the three target
        // fields is set; NaN counts as a float value (ucomiss jp path).
        public Dictionary<string, string> GetKeys()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            if (this.targetValue != 0 || this.targetValueFloat != 0f || !string.IsNullOrEmpty(this.targetValueString))
            {
                string text;
                if (this.targetValueFloat != 0f) text = this.targetValueFloat.ToString();
                else if (!string.IsNullOrEmpty(this.targetValueString)) text = this.targetValueString;
                else text = this.targetValue.ToString("N0");
                keys.Add("value", text);
            }
            foreach (global::Assets.Scripts.Saves___Serialization.Progression.LocalizationKey localizationKey in this.serializedLocalizationKeys)
                keys.Add(localizationKey.key, localizationKey.localizedValue.GetLocalizedString());
            return keys;
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Unlocks
{
    public static partial class MyAchievements
    {
        // disasm 0x406AF0: ignore stats nobody tracks, otherwise queue them for
        // the throttled Update pass.
        public static void OnStatUpdated(string statName, MyStat stat)
        {
            if (!MyAchievements.statTrackers.ContainsKey(statName)) return;
            MyAchievements.queuedStatNames.Add(stat);
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Challenges
{
    public partial class ChallengesTracker
    {
        public static ChallengeData GetCurrentChallenge()
        {
            if (global::Assets.Scripts.Managers.MapController.runConfig == null) return null;
            return global::Assets.Scripts.Managers.MapController.runConfig.challenge;
        }

        public static void Tick()
        {
            if (ChallengesTracker.challengeModifiers == null) return;
            foreach (ChallengeModifier modifier in ChallengesTracker.challengeModifiers) modifier.Tick();
        }

        public static void CleanupChallengeModifiers()
        {
            if (ChallengesTracker.challengeModifiers != null)
            {
                foreach (ChallengeModifier modifier in ChallengesTracker.challengeModifiers) modifier.Cleanup();
                ChallengesTracker.challengeModifiers = null;
            }
            if (ChallengesTracker.winCondition != null)
            {
                ChallengesTracker.winCondition.Cleanup();
                ChallengesTracker.winCondition = null;
            }
        }

        public static void CompleteChallenge()
        {
            global::Assets.Scripts.Game.Other.RunConfig runConfig = global::Assets.Scripts.Managers.MapController.runConfig;
            if (runConfig == null) throw new NullReferenceException();
            if (runConfig.challenge == null) return;
            global::Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements.TryUnlock(runConfig.challenge.internalName);
            Action<ChallengeData> action = ChallengesTracker.A_ChallengeCompleted;
            if (action == null) return;
            action(global::Assets.Scripts.Managers.MapController.runConfig.challenge);
        }

        public static bool HasChallengeModifier(string internalName)
        {
            return ChallengesTracker.modifierNames.Contains(internalName);
        }
    }
}

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
    public partial class ChallengeModifierCryptEscape
    {
        // disasm 0x3BB1E0: timeLimit is the challenge's targetValue in seconds.
        public override void Init(ChallengeData challengeData)
        {
            this.challengeData = challengeData;
            this.timeLimit = (float)challengeData.targetValue;
        }

        // disasm 0x3BB220: only in crypt 0, and only once the crypt timer has
        // reached the limit, kill the player.
        public override void Tick()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.cryptIndex != 0) return;
            if (global::Assets.Scripts.Utility.MyTime.cryptTimer < this.timeLimit) return;
            global::Assets.Scripts.Actors.Player.MyPlayer.Instance.inventory.playerHealth.KillPlayer();
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
    public partial class AchievementTracker
    {
        public static void OnPotBroken()
        {
            if (global::Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements.IsAchievementDone("a_xpTome")) return;
            int potsBroken = global::Assets.Scripts.Saves___Serialization.Progression.Stats.RunStats.GetStat(global::Assets.Scripts.Saves___Serialization.Progression.Stats.EMyStat.potsBroken);
            global::Assets.Scripts.Saves___Serialization.Progression.Achievements.MyAchievement achievement = DataManager.Instance.GetAchievement("a_xpTome");
            if (potsBroken < achievement.targetValue) return;
            global::Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements.TryUnlock("a_xpTome");
        }
    }
}
