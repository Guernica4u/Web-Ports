using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;

// Hand-ported namespaced helpers used by the menus (recovered bodies + disassembly).
namespace Assets.Scripts.UI
{
    public static partial class UiUtility
    {
        public static void RebuildUi(Transform root)
        {
            // innermost first; the element type is lost in the binary, its two virtual calls match a layout group
            LayoutGroup[] groups = root.GetComponentsInChildren<LayoutGroup>();
            for (int i = groups.Length - 1; i >= 0; i--) LayoutRebuilder.ForceRebuildLayoutImmediate(groups[i].transform as RectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(root.GetComponent<RectTransform>());
        }
    }
}

namespace Assets.Scripts.UI.DynamicWindows
{
    public partial class DWindowBase
    {
        public void LateUpdate()
        {
            if (this.rebuildAfterFrames < 0 || --this.rebuildAfterFrames != 0) return;
            UiUtility.RebuildUi(this.transform);
            ButtonManager.Refresh();
        }
    }
}

namespace Assets.Scripts.UI.Menu.Windows
{
    public partial class TabsExplicitNavigation
    {
        public void SetNavigation(Selectable parent, Selectable toButton, TabsExplicitNavigation.NavDirection direction)
        {
            Navigation from = parent.navigation, to = toButton.navigation;
            switch (direction)
            {
                case NavDirection.Up: from.selectOnUp = toButton; to.selectOnDown = parent; break;
                case NavDirection.Down: from.selectOnDown = toButton; to.selectOnUp = parent; break;
                case NavDirection.Left: from.selectOnLeft = toButton; break;
                case NavDirection.Right: from.selectOnRight = toButton; break;
            }
            parent.navigation = from;
            toButton.navigation = to;
        }
        public void Refresh()
        {
            var items = new List<Selectable>();
            foreach (Transform child in this.content)
            {
                Selectable s = child.gameObject.activeSelf ? child.GetComponent<Selectable>() : null;
                if (s != null) items.Add(s);
            }
            if (items.Count == 0) return;
            if (this.topButton != null) this.SetNavigation(this.topButton, items[0], NavDirection.Down);
            for (int i = 0; i < items.Count - 1; i++) this.SetNavigation(items[i], items[i + 1], NavDirection.Down);
            Selectable last = items[items.Count - 1];
            Navigation nav = last.navigation;
            nav.selectOnDown = null;
            last.navigation = nav;
            if (this.bottomButtons == null) return;
            foreach (Selectable b in this.bottomButtons) if (b.gameObject.activeInHierarchy) this.SetNavigation(last, b, NavDirection.Down);
        }
    }
}

namespace Assets.Scripts.UI.Mouse
{
    public partial class ToolTipsText
    {
        private void CloseActive()
        {
            if (this.currentlyActiveLinkedElement == -1) return;
            TMP_LinkInfo[] links = this.tmpTextBox.textInfo.linkInfo;
            if (A_CloseTooltip != null && this.currentlyActiveLinkedElement < links.Length) A_CloseTooltip(links[this.currentlyActiveLinkedElement].GetLinkID());
            this.currentlyActiveLinkedElement = -1;
        }
        public void OnDisable() { this.CloseActive(); }
        public void CheckForLinkAtMousePosition()
        {
            Vector3 mouse = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f);
            if ((this.lastPos - mouse).sqrMagnitude < 0.1f) return;
            if (!TMP_TextUtilities.IsIntersectingRectTransform(this.textBoxRectTransform, mouse, this.camera)) { this.CloseActive(); return; }
            int link = TMP_TextUtilities.FindIntersectingLink(this.tmpTextBox, mouse, this.camera);
            if (link != this.currentlyActiveLinkedElement) this.CloseActive();
            if (link == -1) return;
            TMP_LinkInfo info = this.tmpTextBox.textInfo.linkInfo[link];
            this.lastPos = mouse;
            this.currentlyActiveLinkedElement = link;
            if (A_OpenTooltip != null) A_OpenTooltip(info.GetLinkID(), this.GetLinkPosition(info, 10f));
        }
        public Vector3 GetLinkPosition(TMP_LinkInfo linkInfo, float verticalOffset = 10.0f)
        {
            // middle of the link's top edge
            TMP_TextInfo text = this.tmpTextBox.textInfo;
            TMP_CharacterInfo first = text.characterInfo[linkInfo.linkTextfirstCharacterIndex];
            TMP_CharacterInfo last = text.characterInfo[linkInfo.linkTextfirstCharacterIndex + linkInfo.linkTextLength - 1];
            Vector3 a = text.meshInfo[first.materialReferenceIndex].vertices[first.vertexIndex + 1];
            Vector3 b = text.meshInfo[last.materialReferenceIndex].vertices[last.vertexIndex + 2];
            Vector3 middle = (a + b) * 0.5f + Vector3.up * verticalOffset;
            return RectTransformUtility.WorldToScreenPoint(this.camera, this.textBoxRectTransform.TransformPoint(middle));
        }
    }
}

namespace Assets.Scripts.UI.Debug
{
    public partial class DebugConsole
    {
        // developer console: not available in the browser build
        public void Awake()
        {
            // Chatbox and PlayerInput ask the instance whether the console is open
            if (Instance != null && Instance != this) { UnityEngine.Object.Destroy(this.gameObject); return; }
            Instance = this;
            this.consoleTransform.SetActive(false);
        }
        public void Update() { }
        public void HandleInput() { }
        public void DoAutoComplete() { }
        public void TryAutoComplete() { }
    }
    public partial class CommandImplementation { public static void Help() { } }
}

namespace Assets.Scripts.Audio.Music
{
    public partial class MusicTrack
    {
        public int CompareTo(MusicTrack other) => other == null ? 1 : this.category.CompareTo(other.category);
        public bool IsLoadedInMemory() => (this.intro == null || this.intro.loadState == AudioDataLoadState.Loaded) && (this.loop == null || this.loop.loadState == AudioDataLoadState.Loaded);
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression
{
    public static partial class LogUtility
    {
        public static bool HasAnyUnclaimedReward()
        {
            foreach (EEnemy e in Enum.GetValues(typeof(EEnemy)))
            {
                GetChallengeProgress(e, out float progress, out int claimed, out int kills, out int target);
                if (progress >= 1f && claimed < numMaxChallenges) return true;
            }
            return false;
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
    public static partial class AchievementTracker
    {
        private static bool Roll(string achievement) => MyAchievements.GetAchievementTargetValue(achievement) / 100f >= UnityEngine.Random.Range(0f, 1f);

        public static void OnInteracted(BaseInteractable interactable, bool success)
        {
            if (interactable == null || !success) return;
            if (interactable is InteractableTumbleWeed)
            {
                Vector3 pos = interactable.transform.position;
                if (!MyAchievements.IsAchievementDone("a_katana") && MapController.index == 0 && Roll("a_katana"))
                    EffectManager.Instance.TrySpawnKatanaQuest(RaycastUtility.RayToGround(pos, 9999f) + Vector3.up * 2f);
                if (!MyAchievements.IsAchievementDone("a_shotgun") && MapController.index == 1 && Roll("a_shotgun"))
                    EffectManager.Instance.TrySpawnShotgunQuest(RaycastUtility.RayToGround(pos, 9999f) + Vector3.up * 2f);
            }
            if (interactable is InteractableBoombox && !MyAchievements.IsAchievementDone("a_boombox"))
            {
                numBoomboxes++;
                if (numBoomboxes >= DataManager.Instance.GetAchievement("a_boombox").targetValue) MyAchievements.TryUnlock("a_boombox");
            }
        }
        public static void OnPurchased(UnlockableBase unlockable)
        {
            if (MyAchievements.IsAchievementDone("a_unlockEverything")) return;
            foreach (UnlockableBase u in DataManager.Instance.GetAllPurchasable()) if (u != null && u.isEnabled && !MyAchievements.IsPurchased(u)) return;
            MyAchievements.TryUnlock("a_unlockEverything");
        }
        public static void OnUnlock(MyAchievement achUnlocked)
        {
            if (MyAchievements.IsAchievementDone("a_allQuests")) return;
            foreach (MyAchievement a in DataManager.Instance.unsortedAchievements)
                if (!MyAchievements.IsAchievementDone(a.internalName) && a.internalName != "a_allQuests") return;
            MyAchievements.TryUnlock("a_allQuests");
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class TrackStats
    {
        public static void OnInteracted(BaseInteractable interactable, bool success)
        {
            if (interactable == null || !success) return;
            if (interactable is InteractablePot) { AddValue(EMyStat.potsBroken, 1); if (A_PotBroken != null) A_PotBroken(); }
            if (interactable is InteractableShrineMagnet) AddValue(EMyStat.shrineSucc, 1);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public static partial class StatUtility
    {
        public static string GetModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true, bool usePrefix = true)
        {
            string prefix = "", suffix = "";
            switch (modifyType)
            {
                case EStatModifyType.Addition: suffix = "%"; value *= 100f; break;
                case EStatModifyType.Multiplication: suffix = "x"; if (addOneToMultiplication) value += 1f; break;
                case EStatModifyType.Flat:
                    if (stat == EStat.Armor || stat == EStat.Evasion || stat == EStat.Lifesteal || stat == EStat.CritChance || stat == EStat.CritDamage
                        || stat == EStat.FallDamageReduction || stat == EStat.Luck || stat == EStat.Difficulty) { suffix = "%"; value *= 100f; }
                    else if (value >= 0f) prefix = "+";
                    break;
            }
            if (!usePrefix) prefix = "";
            float rounded = (float)Math.Round(value, 2, MidpointRounding.ToEven);
            if (suffix == "x") return prefix + global::Assets.Scripts.Utility.MyStringUtil.ShowOnlyDecimals(rounded) + suffix;
            bool whole = Math.Round(rounded, 1, MidpointRounding.ToEven) % 1.0 == 0.0;
            return string.Format(whole ? "{0}{1:N0}{2}" : "{0}{1:N1}{2}", prefix, rounded, suffix);
        }
        public static EStatCategory GetStatCategory(EStat eStat)
        {
            int s = (int)eStat;
            if (s <= 8) return EStatCategory.Defensive;
            if (s <= 12 || (s >= 15 && s <= 24) || s == 42 || s == 43 || s == 45) return EStatCategory.Offensive;
            if ((s >= 25 && s <= 28) || s == 46) return EStatCategory.Movement;
            if (s >= 29 && s <= 41) return EStatCategory.Utility;
            UnityEngine.Debug.LogError("Stat has not been categorized by idot developer: " + eStat);
            return EStatCategory.Null;
        }
        public static string GetUpgradeDescriptionTomeModifier(StatModifier modifier, TomeData tomeData, string color = "#ffffff")
        {
            float from = 0f, to = modifier.modification;
            bool first = true;
            if (tomeData != null && MyPlayer.Instance.inventory.tomeInventory.HasTome(tomeData.eTome))
            {
                from = MyPlayer.Instance.inventory.tomeInventory.tomeUpgrade[tomeData.eTome].modification;
                to += from;
                first = false;
            }
            return Tooltip.GetTooltipString(modifier.stat, "#ffe88a") + ": " + GetModificationString(modifier.modifyType, modifier.stat, from, first, false)
                + " <sprite name=arrow> <color=green>" + GetModificationString(modifier.modifyType, modifier.stat, to, first, false) + "</color>";
        }
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyColorUtility
    {
        public static Color GetStatCategoryColor(EStatCategory statCategory) => statCategoryColors[statCategory];
        public static Color GetRankColor(int rank)
        {
            switch (rank / 40)
            {
                case 1: return rankTier2Color;
                case 2: return rankTier3Color;
                case 3: return rankTier4Color;
                case 4: return rankTier5Color;
                default: return rank >= 200 ? rankTier6Color : rankTier1Color;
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
        public static Color GetRarityColorBackground(EItemRarity rarity)
        {
            Color c;
            switch (rarity)
            {
                case EItemRarity.Common: c = commonColor; break;
                case EItemRarity.Rare: c = uncommonColor; break;
                case EItemRarity.Epic: c = rareColor; break;
                case EItemRarity.Legendary: c = legendaryColor; break;
                case EItemRarity.Corrupted: c = Color.red; break;
                case EItemRarity.Quest: c = Color.white; break;
                default: c = new Color(0.5f, 0.5f, 0.5f, 1f); break;
            }
            return Color.Lerp(c, Color.black, 0.8f);
        }
        public static unsafe Color GetDamageEffectColor(EDamageEffect effect)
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
                default: throw new ArgumentException("Color not implemented for effect: " + effect);
            }
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Unlocks
{
    public static partial class MyAchievements
    {
        public static bool TryUnlock(string unlockName)
        {
            if (SaveManager.__field_Instance.progression.achievements.Contains(unlockName)) return false;
            MyAchievement achievement = DataManager.Instance.GetAchievement(unlockName);
            if (achievement == null) return false;
            SaveManager.__field_Instance.progression.CompleteAchievement(achievement);
            hasUnsavedChanges = true;
            if (A_TryUnlock != null) A_TryUnlock(unlockName);
            if (A_Unlocked != null) A_Unlocked(achievement);
            return true;
        }
        public static bool IsAvailable(UnlockableBase unlockable) => IsPurchased(unlockable) && IsActivated(unlockable) && IsUnlocked(unlockable, out string requirement);
    }
}

namespace Assets.Scripts.Menu.Shop.Rank
{
    public static partial class Ranks
    {
        public static void GetRankTextures(int rank, out Texture frame, out Texture rankIcon, out Color rankColor, out Color frameColor)
        {
            rank = Mathf.Clamp(rank, 0, 240);
            Texture[] icons = IconManager.Instance.rankIcons;
            rankIcon = icons[rank % icons.Length];
            frame = IconManager.Instance.rankFrameIcon;
            frameColor = global::Assets.Scripts.Utility.MyColorUtility.GetRankColor(rank);
            rankColor = Color.Lerp(frameColor, Color.white, 0.6f);
        }
    }
}
