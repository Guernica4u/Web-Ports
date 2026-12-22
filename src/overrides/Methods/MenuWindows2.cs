using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;

// Hand-ported menu windows (recovered bodies; Navigation sides and lost floats read from the machine code).
// Coroutines are written as real iterators, so the recovered state machine classes are no longer used.

public partial class MainMenu
{
    public IEnumerator AnimateNewButtons(List<GameObject> objects)
    {
        ButtonManager.enabled = false;
        this.blockRaycastOverlay.SetActive(true);
        this.isAnimating = true;
        foreach (GameObject o in objects) { o.SetActive(true); o.transform.localScale = Vector3.zero; }
        UiUtility.RebuildUi(this.transform);
        yield return new WaitForSecondsRealtime(1f);
        foreach (GameObject o in objects)
        {
            o.SetActive(true);
            GameObject particles = UnityEngine.Object.Instantiate<GameObject>(this.newButtonParticles, this.newButtonParticles.transform.parent);
            particles.transform.position = o.transform.position;
            particles.SetActive(true);
            particles.AddComponent<DestroyObject>().time = 0.8f;
            AudioManager.Instance.PlayNewMenuButton();
            const float scaleTime = 0.25f;
            for (float timer = 0f; timer < scaleTime;)
            {
                timer += Time.deltaTime;
                o.transform.localScale = Vector3.one * Easing.InOutQuad(Mathf.Clamp01(timer / scaleTime));
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.6f);
        }
        ButtonManager.enabled = true;
        this.blockRaycastOverlay.SetActive(false);
        this.isAnimating = false;
        ButtonManager.ForceHoverButton(this.btnPlay);
    }
}

public partial class ItemPurchasedUI
{
    private void ShowPanel(Texture icon, string title)
    {
        this.content.SetActive(true);
        this.sfx.Play();
        this.ps.Play();
        this.background.CrossFadeAlpha(0f, 0f, true);
        this.background.CrossFadeAlpha(this.desiredAlpha, this.fadeInTime, false);
        this.itemDisplay.texture = icon;
        this.itemNameText.text = title ?? "";
        this.itemNameText.transform.localScale = Vector3.zero;
    }
    private void StartAnimation(string extra)
    {
        this.extraText.text = extra + " <size=130%><sprite name=\"Check\" color=#04ff00>";
        this.yRotation = 720f;
        this.animatorTime = 0f;
    }
    public IEnumerator ShowNewItem(UnlockableBase unlockable)
    {
        yield return new WaitForSeconds(0.1f);
        this.ShowPanel(unlockable.GetIcon(), unlockable.GetName());
        var args = new Dictionary<string, string> { { "item", unlockable.GetUnlockableTypeDisplayString() } };
        this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "ITEM_PURCHASED").GetLocalizedString(new object[] { args }));
    }
    public IEnumerator ShowNewItem(MyAchievement achievement)
    {
        yield return new WaitForSeconds(0.1f);
        this.ShowPanel(this.silverIcon, achievement.GetRewardString());
        this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "JUICE").GetLocalizedString());
    }
}

public partial class AchievementPopup
{
    public IEnumerator ShowAchievements()
    {
        this.content.gameObject.SetActive(true);
        this.isAnimating = true;
        while (this.queue.Count > 0)
        {
            MyAchievement a = this.queue.Dequeue();
            this.icon.texture = a.GetIcon();
            this.t_title.text = a.GetDisplayName();
            this.t_description.text = a.GetUnlockRequirement();
            this.sfx.Play(0f, 1f);
            for (float t = 0f; t < this.moveTime;)
            {
                t += Time.deltaTime;
                this.content.anchoredPosition = Vector2.up * (this.contentHeight * Mathf.Clamp01(1f - Easing.InOutQuad(t / this.moveTime)));
                yield return null;
            }
            yield return new WaitForSeconds(this.stayTime);
            for (float t = 0f; t < this.moveTime;)
            {
                t += Time.deltaTime;
                this.content.anchoredPosition = Vector2.up * (this.contentHeight * (1f - Mathf.Clamp01(1f - Easing.InOutQuad(t / this.moveTime))));
                yield return null;
            }
        }
        this.content.gameObject.SetActive(false);
        this.isAnimating = false;
    }
}

public partial class QuestsCompletedUi
{
    public IEnumerator AnimateQuests(List<MyAchievement> achievements)
    {
        yield return new WaitForSeconds(0.4f);
        int index = 0;
        foreach (MyAchievement a in achievements)
        {
            this.TestAddItem(a);
            this.source.pitch = (float)index / achievements.Count * 0.5f + 1f;
            this.source.Play();
            yield return new WaitForSeconds(this.delay);
            index++;
        }
    }
}

public partial class LanguageStartup
{
    public IEnumerator SetLanguageCoroutine()
    {
        yield return LocalizationSettings.InitializationOperation;
        SetSystemLanguage();
    }
}

public partial class ConfigWarning
{
    public IEnumerator ShowWarningCoroutine(string e, string filepath)
    {
        yield return null;
        LanguageStartup.SetSystemLanguage();
        this.overlay.SetActive(true);
        this.configFilePath = filepath;
        var args = new Dictionary<string, string> { { "error", "\n\n<color=red><size=85%>" + e + "\n" + filepath + "</size></color>" } };
        this.t_warning.text = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_MSG", args);
        this.textSizer.Refresh();
        this.textSizer.Recalculate();
        UiUtility.RebuildUi(this.transform);
    }
}

public partial class StatsUi
{
    // which format each stat uses, from Stat 4 (Armor) on: 0 "50%", 1 "5", 2 "1.5x", 3 doubled "2.0x", 4 "1.50x", 5 capped at 10
    private static readonly byte[] StatFormat = { 0, 0, 1, 1, 1, 2, 2, 2, 2, 1, 1, 0, 1, 0, 0, 3, 1, 1, 1, 2, 2, 4, 1, 0, 1, 1, 0, 2, 5, 1, 1, 1, 1, 1, 0, 2, 2, 2 };

    public static string FormatStat(EStat stat, float value)
    {
        int i = (int)stat - 4;
        int kind = i >= 0 && i < StatFormat.Length ? StatFormat[i] : stat == EStat.SilverIncreaseMultiplier ? 2 : 1;
        switch (kind)
        {
            case 0: return string.Format("{0:N0}%", value * 100f);
            case 2: return string.Format("{0:N1}x", value);
            case 3: return string.Format("{0:N1}x", value + value);
            case 4: return string.Format("{0:N2}x", value);
            case 5: return string.Format("{0:N1}x", Mathf.Min(value, 10f));
            default: return string.Format("{0:N0}", value);
        }
    }
    public IEnumerator DelayedRebuild()
    {
        yield return null;
        if (this.rootTransformToRefresh != null) UiUtility.RebuildUi(this.rootTransformToRefresh);
    }
}

public partial class StatEntry
{
    public void Set(EStat stat)
    {
        this.stat = stat;
        this.t_stat.text = EnumUtility.EnumToReadable(stat);
        this.t_value.text = StatsUi.FormatStat(stat, PlayerStats.GetStat(stat));
    }
}

public partial class MapMenu
{
    public void Start()
    {
        this.mapButtons = new List<MyButtonMap> { this.mapPrefabUi.GetComponent<MyButtonMap>() };
        List<MapData> maps = DataManager.Instance.maps.ToList();
        for (int i = 0; i < MyAchievements.fakeMaps; i++) maps.Add(null);
        for (int i = 0; i < maps.Count; i++)
        {
            if (i >= this.mapButtons.Count)
                this.mapButtons.Add(UnityEngine.Object.Instantiate<GameObject>(this.mapPrefabUi, this.mapGridParent).GetComponent<MyButtonMap>());
            this.mapButtons[i].SetMap(maps[i]);
        }
        MyButtonMap first = this.mapButtons[0];
        Button confirm = this.b_confirm.GetButton();
        Navigation nav = confirm.navigation;
        nav.selectOnUp = first.GetButton();
        confirm.navigation = nav;
        this.selectedMap = first.mapData;
        this.windowBackEscape.enabled = true;
        this.selectedButton = first;
        bool missing = first.mapData == null;
        this.b_confirm.state = missing ? MyButton.EButtonState.Inactive : MyButton.EButtonState.Active;
        this.b_confirm.RefreshState();
        if (missing) this.t_buttonDisabledText.text = "Unavailable\nin demo :(";
        MyButtonMap.A_Select += this.OnSelectMap;
        MyButtonMap.A_Confirm += this.OnConfirmMap;
        this.Invoke("RefreshArrow", 0.1f);
    }
}

public partial class MapEntry
{
    public void Set(MapData mapData)
    {
        this.__field_mapData = mapData;
        this.mapIcon.texture = mapData.mapIconBig;
        this.t_name.text = "??";
        MyAchievement requirement = mapData.GetUnlockRequirement();
        if (requirement != null && !requirement.IsCompleted())
        {
            this.t_description.text = "Unlock requirement:<size=85%>\n" + requirement.GetUnlockRequirement();
            this.locked.SetActive(true);
        }
        else
        {
            this.t_name.text = mapData.GetName();
            this.t_description.text = mapData.GetDescription();
            this.locked.SetActive(false);
            this.notificationIcon.SetActive(SaveManager.__field_Instance.progression.newMaps.Contains(mapData.GetInternalName()));
        }
        this.buttonScript.CanSelect(!this.locked.activeSelf);
    }
}

public partial class SelectionGroupToggleSingleButtonTier
{
    public void SetCompleted(bool completed, RunConfig runConfig)
    {
        this.runConfig = runConfig;
        this.completedIcon.SetActive(completed);
        MapProgress progress;
        this.alert.SetActive(SaveManager.__field_Instance.progression.menuMeta.mapsProgress.TryGetValue(runConfig.mapData.eMap, out progress)
            && progress.tierNotifications.Contains(this.transform.GetSiblingIndex()));
    }
}

public partial class LanguageWindow
{
    public void Refresh()
    {
        if (this.buttons == null)
            this.buttons = new List<SelectionGroupToggleSingleButton> { this.languageButtonPrefab.GetComponent<SelectionGroupToggleSingleButton>() };
        foreach (SelectionGroupToggleSingleButton b in this.buttons) b.gameObject.SetActive(false);
        List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
        for (int i = 0; i < locales.Count; i++)
        {
            if (i >= this.buttons.Count)
            {
                this.buttons.Add(UnityEngine.Object.Instantiate<GameObject>(this.languageButtonPrefab, this.languageButtonPrefab.transform.parent).GetComponent<SelectionGroupToggleSingleButton>());
                Button added = this.buttons[i].GetButton(), prev = this.buttons[i - 1].GetButton();
                Navigation nav = added.navigation;
                nav.selectOnUp = prev;
                nav.selectOnDown = null;
                added.navigation = nav;
                nav = prev.navigation;
                nav.selectOnDown = added;
                prev.navigation = nav;
            }
            this.buttons[i].gameObject.SetActive(true);
            this.buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = LocalizationUtility.GetLanguageName(locales[i]);
        }
    }
}

public partial class LocalizationPrewarmer
{
    public unsafe void PrewarmFontAsset(TMP_FontAsset fontAsset, Locale locale)
    {
        var chars = new HashSet<char>();
        foreach (string name in this.tableNamesToPreload)
        {
            StringTable table = LocalizationSettings.StringDatabase.GetTable(name, locale);
            if (table == null) continue;
            foreach (StringTableEntry entry in table.Values)
                if (entry != null && !string.IsNullOrEmpty(entry.Value))
                    foreach (char c in entry.Value) chars.Add(c);
        }
        fontAsset.TryAddCharacters(new string(chars.ToArray()), out string missing, false);
        MyLogger.LogInBuild(string.Format("[FontPrewarm] Prewarmed {0} characters for {1}", chars.Count, locale.Identifier.Code), null);
        this.SortFallbacks(fontAsset);
    }
}

public partial class QuestsWindowNew
{
    public void CreateTabs()
    {
        this.tabsEnums = new List<EAchievementType>();
        foreach (EAchievementType type in Enum.GetValues(typeof(EAchievementType)))
            if (DataManager.Instance.unsortedAchievements.Any(a => a.achievementType == type && a.isEnabled && a.IsVisible())) this.tabsEnums.Add(type);
        this.tabsEnums.Sort(this._CreateTabs_b__25_0);
        for (int i = 0; i < this.tabsEnums.Count; i++)
        {
            GameObject tab = i == 0 ? this.tabPrefab : UnityEngine.Object.Instantiate<GameObject>(this.tabPrefab, this.tabPrefab.transform.parent);
            MyButtonTabsQuest button = tab.GetComponent<MyButtonTabsQuest>();
            button.text.GetComponent<LocalizeStringEvent>().StringReference = this.GetTabLocalizedString(this.tabsEnums[i]);
            button.Set(this.tabsEnums[i]);
        }
        Transform tabs = this.tabNavigation.transform;
        for (int i = 0; i < this.tabsEnums.Count; i++)
        {
            Button button = tabs.GetChild(i).GetComponent<Button>();
            Navigation nav = button.navigation;
            if (i > 0) nav.selectOnLeft = tabs.GetChild(i - 1).GetComponent<Button>();
            nav.selectOnRight = i < this.tabsEnums.Count - 1 ? tabs.GetChild(i + 1).GetComponent<Button>() : this.backBtn;
            button.navigation = nav;
        }
    }
    public int _CreateTabs_b__25_0(EAchievementType a, EAchievementType b) => this.GetAchievementTypeIndex((int)a).CompareTo(this.GetAchievementTypeIndex((int)b));
    public int _Refresh_b__23_1(MyAchievement a, MyAchievement b)
    {
        bool claimA = a.IsUnlocked() && !a.IsClaimed(), claimB = b.IsUnlocked() && !b.IsClaimed();
        if (claimA != claimB) return claimA ? -1 : 1;
        if (this.toggleHideCompleted.toggleIcon.activeInHierarchy)
        {
            int c = a.IsClaimed().CompareTo(b.IsClaimed());
            if (c != 0) return c;
        }
        return a.CompareTo(b);
    }
}

public partial class QuickQuestsWindow
{
    public int GetTie(MyAchievement a)
    {
        int tie;
        if (!this.randomTieBreaker.TryGetValue(a, out tie)) this.randomTieBreaker[a] = tie = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        return tie;
    }
    public int _GetAllAchievements_b__11_1(MyAchievement a, MyAchievement b)
    {
        if (a == null || b == null) return 0;
        int c = b.GetProgress().CompareTo(a.GetProgress());
        if (c == 0) c = a.difficulty.CompareTo(b.difficulty);
        return c != 0 ? c : this.GetTie(a).CompareTo(this.GetTie(b));
    }
}

public partial class SelectionArrow
{
    public void OnButtonHover(MyButton btn)
    {
        if (btn == null) return;
        this.OnButtonHover(btn.GetComponent<RectTransform>());
        ScrollRect scroll = btn.GetComponentInParent<ScrollRect>();
        RectTransform area;
        if (scroll != null)
        {
            area = scroll.viewport != null ? scroll.viewport : scroll.transform as RectTransform;
            this.mask.position = area.position;
            this.mask.rotation = area.rotation;
        }
        else
        {
            this.mask.localPosition = Vector3.zero;
            area = this.defaultParent as RectTransform;
        }
        this.mask.sizeDelta = area.rect.size;
    }
    public void Update()
    {
        this.CheckVisibility();
        if (!this.renderer.enabled) return;
        this.UpdatePosition();
        if (this.nextUpdateTime > Time.time) return;
        this.nextUpdateTime = 1f / this.fps + Time.time;
        this.rectTransform.sizeDelta = this.newSize + Vector2.one * (Mathf.Sin(Time.time * 6f) * 5f + 1f);
    }
}

public partial class TextSizer
{
    public TextSizer() : base()
    {
        this.ResizeTextObject = true;
        this.MaxSize = new Vector2(1000f, float.PositiveInfinity);
        this.ControlAxes = TextSizer.Mode.Both;
        this._isTextNull = true;
    }
}

public partial class AlertUi
{
    public void OnNewWave(EWaveType waveType) { if (waveType == EWaveType.Swarm || waveType == EWaveType.FinalSwarm) this.SetAlert(waveType); }
}

public partial class AnimateUi
{
    public void Update()
    {
        if (this.nextUpdateTime > Time.time) return;
        this.nextUpdateTime = 1f / this.fps + Time.time;
        if (this.animateScale) this.transform.localScale = Vector3.one * (Mathf.Sin(Time.time * this.scaleSpeed) * this.scaleAmount + 1f);
        this.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(Time.time * this.rotationSpeed) * this.rotationAmount + this.defaultZRot);
    }
}

public partial class ScaleOnAwake
{
    public void Update()
    {
        if (this.t >= 1f) return;
        this.t += Time.deltaTime / this.scaleTime;
        this.transform.localScale = Vector3.Lerp(this.transform.localScale, this.defaultScale, Easing.InOutCirc(Mathf.Clamp01(this.t)));
    }
}

public partial class ScaleSquareToMaxScreenSize
{
    public void OnEnable()
    {
        if (this.rect == null) this.rect = this.GetComponent<RectTransform>();
        Vector2 reference = this.canvasScaler.referenceResolution;
        this.rect.sizeDelta = Vector2.one * ((float)Screen.width / Screen.height > 1f ? reference.x : reference.y);
    }
}

public partial class AutoScrollRect
{
    public void Update()
    {
        if (EventSystem.current == null) return;
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null || !selected.transform.IsChildOf(this.content) || selected == this.lastSelected) return;
        this.EnsureVisible(selected.GetComponent<RectTransform>(), 20f);
        this.lastSelected = selected;
    }
    public void EnsureVisible(RectTransform target, float padding = 20.0f)
    {
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.content);
        var view = new Vector3[4];
        var item = new Vector3[4];
        this.viewport.GetWorldCorners(view);
        target.GetWorldCorners(item);
        float viewTop = this.viewport.InverseTransformPoint(view[1]).y, viewBottom = this.viewport.InverseTransformPoint(view[0]).y;
        float top = this.viewport.InverseTransformPoint(item[1]).y, bottom = this.viewport.InverseTransformPoint(item[0]).y;
        float offset = top > viewTop - padding ? top - (viewTop - padding) : viewBottom + padding > bottom ? bottom - (viewBottom + padding) : 0f;
        this.content.anchoredPosition -= new Vector2(0f, offset);
        SelectionArrow.Instance.Refresh();
    }
}

public partial class TabGridNavigation
{
    public void Set(Button tabButton)
    {
        var buttons = new List<Button>();
        foreach (Transform child in this.buttonsParent.transform)
        {
            Button b = child.GetComponent<Button>();
            if (b != null && b.gameObject.activeSelf) buttons.Add(b);
        }
        if (buttons.Count == 0) return;
        GridLayoutGroup grid = this.buttonsParent.GetComponent<GridLayoutGroup>();
        int columns = grid != null && grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount ? grid.constraintCount : this.ComputeRowLengthByPosition(buttons);
        int rows = Mathf.CeilToInt((float)buttons.Count / columns);
        for (int i = 0; i < buttons.Count; i++)
        {
            int row = i / columns, column = i % columns;
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnUp = row == 0 ? tabButton : buttons[i - columns];
            if (i + columns < buttons.Count) nav.selectOnDown = buttons[i + columns];
            else if (row == rows - 2) nav.selectOnDown = buttons[buttons.Count - 1];
            if (column > 0) nav.selectOnLeft = buttons[i - 1];
            if (column < columns - 1 && i + 1 < buttons.Count) nav.selectOnRight = buttons[i + 1];
            buttons[i].navigation = nav;
        }
    }
}

public partial class TabVerticalNavigation
{
    public void Set(Button tabButton)
    {
        var buttons = new List<Button>();
        foreach (Transform child in this.buttonsParent.transform)
        {
            Button b = child.GetComponent<Button>();
            if (b != null && b.gameObject.activeSelf) buttons.Add(b);
        }
        for (int i = 0; i < buttons.Count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnUp = i == 0 ? tabButton : buttons[i - 1];
            if (i < buttons.Count - 1) nav.selectOnDown = buttons[i + 1];
            buttons[i].navigation = nav;
        }
    }
}

public partial class ChallengesUi
{
    public void OnChallengeHovered(SelectionGroupToggleSingleButtonChallenge btn)
    {
        this.hoverBtn = btn;
        ChallengeData c = btn.__field_challengeData;
        if (c == null) { this.SetEmpty(); return; }
        if (!c.CanShow()) { this.SetHidden(c); return; }
        this.t_completed.gameObject.SetActive(true);
        this.t_reward.gameObject.SetActive(true);
        this.t_leaderboards.gameObject.SetActive(true);
        this.t_name.text = c.GetDisplayName() ?? "";
        this.UpdateStatsText(c);
        this.t_description.text = c.localizedDescription.IsEmpty ? "" : c.GetUnlockRequirement() ?? "";
        this.t_winCondition.text = c.winCondition.GetDescription() ?? "";
        this.t_silver.text = "<sprite name=silver> <size=90%>" + c.GetSilverMultiplier() + "x " + LocalizationUtility.GetStatName(EStat.SilverIncreaseMultiplier);
        this.t_author.text = string.IsNullOrEmpty(c.suggestionAuthor) ? "" : Localized("SUGGESTION", new Dictionary<string, string> { { "name", c.suggestionAuthor } });
        this.t_reward.text = Localized("REWARD", new Dictionary<string, string> { { "reward_icon", "<size=115%><sprite name=silver></size>" }, { "value", "+1%" } });
        bool done = MyAchievements.IsUnlocked((MyAchievement)c);
        this.t_completed.text = done
            ? "<sprite name=\"check\" tint> <size=85%>" + LocalizationUtility.GetLocalizedString("Other", "COMPLETED", "Completed", false)
            : "<sprite name=x> <size=85%>" + LocalizationUtility.GetLocalizedString("Other", "NOT_COMPLETED", "Not completed", false);
        this.t_completed.color = done ? this.completedColor : this.notCompletedColor;
        this.t_reward.color = done ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
    }
    private static string Localized(string key, Dictionary<string, string> args) =>
        LocalizationUtility.GetLocalizedStringReference("ChallengesUi", key).GetLocalizedString(new object[] { args });

    public void SetHidden(ChallengeData challengeData)
    {
        this.SetEmpty();
        this.t_name.text = "??";
        ChallengeData before = challengeData.prerequisiteChallenge;
        if (before != null && !MyAchievements.IsUnlocked((MyAchievement)before))
            this.t_description.text = Localized("REQUIREMENT_PRE", new Dictionary<string, string> { { "prerequisite", before.GetDisplayName() ?? "" } });
        else
            this.t_description.text = Localized("REQUIREMENT", new Dictionary<string, string> {
                { "value", string.Format("{0}", MyStats.GetStat(EMyStat.challengesCompleted.ToString())) },
                { "target_value", string.Format("{0}", challengeData.requiresNumChallengesCompleted) } });
    }
    public void OnChallengeSelected(SelectionGroupToggleSingleButton btn)
    {
        var challenge = btn as SelectionGroupToggleSingleButtonChallenge;
        if (challenge == null) return;
        this.mapSelectionUi.SetChallenge(btn.__field_isSelected ? challenge.__field_challengeData : null);
        Button confirm = this.btn_confirm.GetButton();
        Navigation nav = confirm.navigation;
        nav.selectOnLeft = btn.GetButton();
        confirm.navigation = nav;
        this.startBtn = btn;
    }
    public void Refresh()
    {
        if (this.challengeButtons == null || this.challengeButtons.Count == 0)
            this.challengeButtons = new List<SelectionGroupToggleSingleButtonChallenge> { this.challengeButtonPrefab.GetComponent<SelectionGroupToggleSingleButtonChallenge>() };
        foreach (SelectionGroupToggleSingleButtonChallenge b in this.challengeButtons) b.gameObject.SetActive(false);
        RunConfig run = this.mapSelectionUi.runConfig;
        List<ChallengeData> list = run.stageData.challenges.Where(c => c.isEnabled).ToList();
        list.Sort((a, b) => a.sortingOrder.CompareTo(b.sortingOrder));
        for (int i = 0; i < list.Count; i++)
        {
            if (i >= this.challengeButtons.Count)
            {
                this.challengeButtons.Add(UnityEngine.Object.Instantiate<GameObject>(this.challengeButtonPrefab, this.challengeButtonPrefab.transform.parent).GetComponent<SelectionGroupToggleSingleButtonChallenge>());
                Button added = this.challengeButtons[i].GetButton(), prev = this.challengeButtons[i - 1].GetButton();
                Navigation nav = added.navigation;
                nav.selectOnUp = prev;
                added.navigation = nav;
                nav = prev.navigation;
                nav.selectOnDown = added;
                prev.navigation = nav;
            }
            this.challengeButtons[i].gameObject.SetActive(true);
            this.challengeButtons[i].Set(list[i]);
        }
        MapProgress progress;
        if (SaveManager.__field_Instance.progression.menuMeta.mapsProgress.TryGetValue(run.mapData.eMap, out progress)) progress.tierChallengeNotifications.Remove(run.mapTierIndex);
        if (list.Count > 0)
        {
            if (this.hoverBtn == null) this.startBtn = this.challengeButtons[0];
            this.UpdateStatsText(list[0]);
        }
        else
        {
            this.SetEmpty();
            this.startBtn = this.btn_confirm;
        }
        this.t_header.text = Localized("CHALLENGES_HEADER", new Dictionary<string, string> { { "tier", (run.mapTierIndex + 1).ToString() } });
    }
}

public partial class CharacterDisplay
{
    public void OnCharacterSelected(CharacterData characterData)
    {
        if (characterData == null || this.currentCharacter == characterData) return;
        CharacterData c = characterData.isEnabled ? characterData : null;
        this.currentCharacter = c;
        this.playerRenderer.SetCharacter(c, null, Vector3.zero);
        this.playerRenderer.SetIdle();
        this.playerRenderer.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        if (!MyAchievements.IsUnlocked(c, out string requirement)) this.playerRenderer.SetMaterial(this.lockedMaterial);
    }
}

public partial class HatSelectionPopupWindow
{
    public void Update()
    {
        base.Update();
        if (Input.GetKeyDown(KeyCode.Mouse0) && !RectTransformUtility.RectangleContainsScreenPoint(this.windowRect, Input.mousePosition, null)) this.gameObject.SetActive(false);
    }
    public void FindStartButton(HatData hatData)
    {
        MyButtonHat start = this.hatButtons[0];
        foreach (MyButtonHat b in this.hatButtons) if (b.hatData == hatData) { start = b; break; }
        this.startBtn = start;
        foreach (MyButtonHat b in this.hatButtons) b.SetSelected(b.hatData == hatData);
    }
}

public partial class LogsUi
{
    public void TryInit()
    {
        UiUtility.RebuildUi(this.transform);
        if (this.logEntries.Count == 0)
        {
            this.logEntries.Add(this.entryPrefab.GetComponent<MyButtonLog>());
            this.logEntries[0].StopHover();
        }
        this.entriesPerPage = Mathf.FloorToInt(this.content.rect.height / this.entryPrefab.rect.height);
        // guard: a collapsed layout would give a zero page size and an endless page count
        if (this.entriesPerPage < 1) this.entriesPerPage = 1;
        for (int i = 0; i < this.entriesPerPage - 1; i++)
            if (i >= this.logEntries.Count - 1) this.logEntries.Add(UnityEngine.Object.Instantiate<RectTransform>(this.entryPrefab, this.content).GetComponent<MyButtonLog>());
        this.enemies = Enum.GetValues(typeof(EEnemy)).Cast<EEnemy>().ToList();
        this.maxPages = Mathf.CeilToInt((float)this.enemies.Count / this.entriesPerPage);
        this.t_title.text = string.Format("Monster log [{0}/{1}]", LogUtility.GetNumUnlockedEntries(), LogUtility.GetNumMaxEntries());
    }
}

public partial class MusicSelectionUi
{
    public void Flip(int dir)
    {
        int next = index + dir;
        if (next < -1 || next >= Assets.Scripts.Audio.Music.MusicUtility.GetTracks().Count) return;
        index = next;
        this.UpdateTrack(true);
    }
}

public partial class RequirementsContainer
{
    public void Set(UnlockableBase unlockable)
    {
        foreach (RequirementPrefab r in this.reqContainers) r.gameObject.SetActive(false);
        int next = 0;
        MyAchievement achievement = unlockable.GetUnlockRequirement();
        if (achievement != null)
        {
            this.reqContainers[next].gameObject.SetActive(true);
            this.reqContainers[next++].Set(achievement);
        }
        UnlockableBase required = unlockable.GetUnlockableRequirement();
        if (required == null) return;
        this.reqContainers[next].gameObject.SetActive(true);
        this.reqContainers[next].Set(required);
    }
}

public partial class ShopContainer
{
    public void OnButtonSelect(ShopContainer shopBtn)
    {
        if (shopBtn != this || this.__field_data == null || SaveManager.__field_Instance == null) return;
        if (SaveManager.__field_Instance.progression.newShopItems.Remove(this.__field_data.GetInternalName())) this.alert.SetActive(false);
    }
}

public partial class ShopItemData
{
    public int GetMaxLevel()
    {
        string slot;
        if (this.eShopItem == EShopItem.Weapons) slot = "a_weaponSlots";
        else if (this.eShopItem == EShopItem.Tomes) slot = "a_tomeSlots";
        else return this.maxLevel;
        return (MyAchievements.IsUnlockedInternalNameAch(slot) ? 1 : 0) + (MyAchievements.IsUnlockedInternalNameAch(slot + "2") ? 1 : 0);
    }
    public bool IsMaxLevel() => SaveManager.__field_Instance.progression.shopItems[this.eShopItem] >= this.GetMaxLevel();
}

public partial class ItemData
{
    public override int CompareTo(UnlockableBase other)
    {
        int c = this.rarity.CompareTo(((ItemData)other).rarity);
        return c != 0 ? c : this.GetPrice().CompareTo(other.GetPrice());
    }
}

public partial class DataManager
{
    public SkinData GetSkin(ECharacter character, int savedIndex)
    {
        List<SkinData> skins = this.skinData[character];
        return skins[savedIndex >= 0 && savedIndex < skins.Count ? savedIndex : 0];
    }
}

public partial class UnlocksUi
{
    public void FocusCharacterPurchase(CharacterData character)
    {
        this.tabButtons.ButtonPressed(0, false);
        foreach (UnlockContainer c in this.unlockContainers) if (c.unlockable == character) ButtonManager.ForceHoverButton(c.GetComponent<MyButton>());
    }
    public void OnTabSelected(int index)
    {
        IEnumerable source;
        switch (index)
        {
            case 0: source = DataManager.Instance.unsortedCharacterData; break;
            case 1: source = DataManager.Instance.unsortedWeapons; break;
            case 2: source = DataManager.Instance.unsortedTomes; break;
            case 3: source = DataManager.Instance.unsortedItems; break;
            case 4: source = DataManager.Instance.unsortedHats; break;
            default: return;
        }
        this.Refresh(source.Cast<UnlockableBase>().ToList());
    }
    public void UpdateExclamationMarks()
    {
        HashSet<string> fresh = SaveManager.__field_Instance.progression.newUnlockables;
        DataManager data = DataManager.Instance;
        this.exclChar.SetActive(data.unsortedCharacterData.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclWeapon.SetActive(data.unsortedWeapons.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclTome.SetActive(data.unsortedTomes.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclItem.SetActive(data.unsortedItems.Any(u => fresh.Contains(u.GetInternalName())));
        this.exclHats.SetActive(data.unsortedHats.Any(u => fresh.Contains(u.GetInternalName())));
    }
}

public partial class UnlocksExtraInformation
{
    public void TrySetInfo(UnlockableBase unlockable)
    {
        this.gameObject.SetActive(true);
        if (unlockable != null)
        {
            this.t_infoNumbers.gameObject.SetActive(false);
            if (unlockable is WeaponData weapon) { this.SetInfoWeapon(weapon); return; }
            if (unlockable is CharacterData character) { this.SetCharacterInformation(character); return; }
        }
        this.gameObject.SetActive(false);
    }
    public void SetCharacterInformation(CharacterData characterData)
    {
        this.t_infoNumbers.gameObject.SetActive(true);
        this.t_info.text = string.Empty;
        this.t_infoNumbers.text = string.Empty;
        if (this.dummyInventory != null) { this.dummyInventory.Cleanup(); this.dummyInventory = null; }
        this.dummyInventory = new PlayerInventory(characterData, true);
        var stats = new List<EStat> { EStat.MaxHealth, EStat.MoveSpeedMultiplier, EStat.JumpHeight, EStat.PickupRange };
        var negative = new List<EStat>();
        foreach (StatModifier m in characterData.statModifiers)
        {
            if (ChallengesUi.IsNegativeModifier(m)) negative.Add(m.stat);
            if (!stats.Contains(m.stat)) stats.Add(m.stat);
        }
        stats.Remove(EStat.FallDamageReduction);
        foreach (EStat stat in stats)
        {
            float baseValue = PlayerStatsNew.GetBaseValue(stat), value = this.dummyInventory.playerStats.GetRawStat(stat);
            string number = StatsUi.FormatStat(stat, value) ?? "";
            StatModifier m = characterData.statModifiers.Find(x => x.stat == stat);
            if (value != baseValue && m != null)
            {
                string color = negative.Contains(stat) ? MyColorUtility.negativeColorString : MyColorUtility.positiveColorString;
                number += " <color=" + color + ">(" + StatUtility.EncapsulateNumber(StatUtility.GetModificationString(m.modifyType, m.stat, m.modification, false, true), color) + ")</color>";
            }
            this.t_title.text = this.titleStringCharacters.GetLocalizedString();
            this.t_info.text += Tooltip.GetTooltipString(stat, "#FFFFFF") + ": \n";
            this.t_infoNumbers.text += number + "\n";
        }
    }
}

public partial class HoverAnimations
{
    public void Start()
    {
        this.defaultPos = this.player.localPosition;
        this.defaultRotation = this.player.localRotation.eulerAngles;
    }
}

public partial class MyInputManager
{
    public void ChangeVerticalUI(bool active)
    {
        this.isVerticalEnabled = active;
        if (this.rewiredEventSystem != null) this.rewiredEventSystem.verticalAxis = active ? UIVertical : string.Empty;
        if (!active) this.stoppedInputAtTime = Time.time;
    }
}

public partial class AlwaysManager
{
    public sealed partial class __c
    {
        public Newtonsoft.Json.JsonSerializerSettings _Awake_b__8_0()
        {
            var settings = new Newtonsoft.Json.JsonSerializerSettings();
            settings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
            return settings;
        }
    }
}

// Key binding page. Rewired_Core.dll in this project is an empty shell (every method returns default), so keys cannot be rebound:
// the page shows the fixed browser bindings of WebPort/WebInput.cs and clicking a binding does nothing.
public partial class InputSettingNew
{
    private string[] WebKeys()
    {
        switch (this._settingName)
        {
            case "keyboard_move_forward": return new[] { "W" };
            case "keyboard_move_backward": return new[] { "S" };
            case "keyboard_move_left": return new[] { "A" };
            case "keyboard_move_right": return new[] { "D" };
            case "keyboard_jump": return new[] { "SPACE" };
            case "keyboard_interact": return new[] { "E" };
            case "keyboard_slide": return new[] { "L CTRL", "L SHIFT" };
            case "keyboard_aim": return new[] { "RMB" };
            case "keyboard_quick_reset": return new[] { "R" };
            case "map_overlay": return new[] { "TAB" };
            default: return new string[0];
        }
    }
    public void TryInit() { this.isInitialized = true; this.isController = this._settingName != null && this._settingName.Contains("controller"); }
    public override void ShowValue()
    {
        this.TryInit();
        this.CheckController();
        string[] keys = this.WebKeys();
        for (int i = 0; i < this.glyphContainers.Length; i++)
        {
            this.glyphContainers[i].Set(null);
            if (i >= keys.Length) continue;
            this.glyphContainers[i].t_text.enabled = true;
            this.glyphContainers[i].t_text.text = keys[i];
        }
    }
    public void CheckController() { if (this.isController) this.disabledOverlay.SetActive(true); }
    public void StartListening() { }
    public void ForceListen(int index) { }
    public void ShowMapBindings(IList<ControllerMap> maps) { }
    public List<InputMapper.Context> GetContextController() => new List<InputMapper.Context>();
    public List<InputMapper.Context> GetContextKeyboardAndMouse() => new List<InputMapper.Context>();
    public void UpdateMapping(bool result, ActionElementMap newActionElementMap) { }
    public void TryRemoveInputKey(ActionElementMap aem) { }
    public void TryRemoveInputKey(InputSettingNew.InputKey key) { elementToGlyphPosition.Remove(key); }
    public void TryAddInputKey(ActionElementMap aem, int index) { }
    public InputSettingNew.InputKey GetNewInputKey(ActionElementMap aem) => default;

    public partial class Hostage
    {
        public Hostage(ActionElementMap actionElementMap) : base() { this.actionElementMap = actionElementMap; }
    }
    public partial struct InputKey
    {
        public override bool Equals(object obj) => obj is InputSettingNew.InputKey k && this.Equals(k);
        public override unsafe int GetHashCode() => (this.elementId * 397 ^ (int)this.controllerType) * 397 ^ this.controllerId;
    }
}

public partial class KeyListener
{
    // never opened: InputSettingNew.StartListening does nothing in the browser
    public void Update() { }
    public void StartMappers() { this.__field_isListening = true; }
    public bool OnIsElementAllowed(ControllerPollingInfo info) => true;
}

public partial class UnlockContainer
{
    public void OnSelect(BaseEventData eventData)
    {
        if (this.visualsOnlyNoButton) return;
        if (this.unlockable != null && SaveManager.__field_Instance.progression.newUnlockables.Remove(this.unlockable.GetInternalName()))
        {
            this.alert.SetActive(false);
            if (A_RemovedAlert != null) A_RemovedAlert();
        }
        if (A_Selected != null) A_Selected(this);
    }
    public void ToggleActivation()
    {
        if (this.activationToggle == null || !MyAchievements.IsPurchased(this.unlockable) || !MyAchievements.CanToggleActivation(this.unlockable)) return;
        bool activate = !MyAchievements.IsActivated(this.unlockable);
        this.activationToggleCheckmark.SetActive(activate);
        this.unactivatedOverlay.SetActive(!activate);
        HashSet<string> off = SaveManager.__field_Instance.progression.inactivated;
        if (activate) off.Remove(this.unlockable.GetInternalName());
        else off.Add(this.unlockable.GetInternalName());
    }
}

public partial class UnlocksFooter
{
    public void TryBuyUnlockable()
    {
        UnlockableBase unlockable = this.lastSelected.unlockable;
        if (unlockable == null) return;
        if (!unlockable.CanBuy())
        {
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD_SILVER"), this.buyButton.transform.position, Color.red, 1f);
            return;
        }
        if (!SaveManager.__field_Instance.progression.PurchaseUnlockable(unlockable)) return;
        this.parentWindow.FindAllButtonsInWindow();
        ButtonManager.ForceHoverButton(this.lastSelected.GetComponent<MyButton>());
        this.buyContainer.SetActive(false);
        this.Refresh(this.unlockContainer);
        // buying a weapon makes the characters that start with it buyable
        foreach (CharacterData c in DataManager.Instance.unsortedCharacterData)
            if (c.isEnabled && c.weapon == unlockable && c.achievementRequirement != null && c.achievementRequirement.IsCompleted())
                SaveManager.__field_Instance.progression.newUnlockables.Add(c.GetInternalName());
        if (A_Purchased != null) A_Purchased(unlockable);
    }
}
