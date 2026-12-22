using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;

// Hand-ported from the recovered bodies; which Navigation side each button goes to was read from the machine code.
public partial class Window
{
    public void Update()
    {
        if (ButtonManager.selectedButton2 != null) { this.lastHadButtonTime = Time.time; return; }
        if (!this.isFocused || Time.time - this.lastHadButtonTime < 0.5f) return;
        if (!(Mathf.Abs(MyInputManager.GetAxis(MyInputManager.UIHorizontal)) > 0.1f) && !(Mathf.Abs(MyInputManager.GetAxis(MyInputManager.UIVertical)) > 0.1f)
            && !MyInputManager.GetButtonDown(MyInputManager.UISubmit) && !MyInputManager.GetButtonDown(MyInputManager.UICancel)) return;
        MyButton current = ButtonManager.GetCurrentButton();
        if (current != null && this.allButtonsHashed.Contains(current.gameObject)) return;
        if (this.startBtn != null && this.startBtn.gameObject.activeInHierarchy) { ButtonManager.ForceHoverButton(this.startBtn); return; }
        for (int i = 0; i < this.allButtons.Count; i++)
            if (this.allButtons[i] != null && this.allButtons[i].gameObject.activeInHierarchy) { ButtonManager.ForceHoverButton(this.allButtons[i]); return; }
    }
}
public partial class CharacterMenu
{
    public void OnEnable()
    {
        base.OnEnable();
        if (this.selectedButton != null) this.selectedButton.StartHover();
        bool anyHat = false;
        foreach (HatData hat in DataManager.Instance.unsortedHats) if (MyAchievements.IsPurchased(hat)) { anyHat = true; break; }
        this.hatSelection.SetActive(anyHat);
    }
    public void DisableNavigationStatWindow()
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.mode = Navigation.Mode.None;
        this.b_confirm.GetButton().navigation = nav;
        this.skinSelection.DisableNavigation();
    }
    public void EnableNavigationStatWindow()
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.mode = Navigation.Mode.Explicit;
        nav.selectOnLeft = this.selectedButton.GetButton();
        nav.selectOnDown = this.b_hatPrev.GetButton();
        this.b_confirm.GetButton().navigation = nav;
        this.skinSelection.EnableNavigation(this.selectedButton.GetButton());
    }
    public void OnSelectCharacter(MyButtonCharacter characterButton)
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.selectOnLeft = characterButton.GetButton();
        nav.selectOnDown = this.b_hats.GetButton();
        this.b_confirm.GetButton().navigation = nav;
        this.windowBackEscape.enabled = true;
        this.selectedButton = characterButton;
        this.b_purchase.gameObject.SetActive(false);
        this.b_confirm.gameObject.SetActive(true);
        if (!MyAchievements.IsUnlocked(characterButton.characterData, out string _)) { this.b_confirm.state = MyButton.EButtonState.Inactive; this.b_confirm.RefreshState(); return; }
        if (!MyAchievements.IsPurchased(characterButton.characterData)) { this.b_purchase.gameObject.SetActive(true); this.b_confirm.gameObject.SetActive(false); return; }
        this.b_confirm.state = MyButton.EButtonState.Active;
        this.b_confirm.RefreshState();
        CharacterMenu.selectedCharacter = characterButton.characterData.eCharacter;
        SaveManager.__field_Instance.config.preferences.selectedCharacter = CharacterMenu.selectedCharacter;
    }
    public void SetupButtonNavigation()
    {
        for (int i = 0; i < this.characterButtons.Count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            if (i - 4 >= 0) nav.selectOnUp = this.characterButtons[i - 4].GetButton();
            if (i + 4 < this.characterButtons.Count) nav.selectOnDown = this.characterButtons[i + 4].GetButton();
            if (i % 4 > 0) nav.selectOnLeft = this.characterButtons[i - 1].GetButton();
            if (i % 4 < 3 && i + 1 < this.characterButtons.Count) nav.selectOnRight = this.characterButtons[i + 1].GetButton();
            if (i / 4 == 0) nav.selectOnUp = this.b_back.GetButton();
            this.characterButtons[i].GetButton().navigation = nav;
        }
    }
    public void TryInit()
    {
        if (this.characterButtons != null && this.characterButtons.Count > 0) return;
        this.characterButtons = new List<MyButtonCharacter> { this.characterPrefabUi.GetComponent<MyButtonCharacter>() };
        List<CharacterData> characters = DataManager.Instance.unsortedCharacterData.ToList();
        characters.Sort();
        int i = 0;
        foreach (CharacterData c in characters)
        {
            if (i >= this.characterButtons.Count) this.characterButtons.Add(UnityEngine.Object.Instantiate<GameObject>(this.characterPrefabUi, this.characterGridParent).GetComponent<MyButtonCharacter>());
            this.characterButtons[i].SetCharacter(DataManager.Instance.GetCharacterData(c.eCharacter));
            i++;
        }
        for (int f = 0; f < MyAchievements.fakeCharacters; f++)
        {
            MyButtonCharacter fake = UnityEngine.Object.Instantiate<GameObject>(this.characterPrefabUi, this.characterGridParent).GetComponent<MyButtonCharacter>();
            this.characterButtons.Add(fake);
            fake.SetCharacter(null);
        }
        this.FindAllButtonsInWindow();
        this.SetupButtonNavigation();
        foreach (MyButtonCharacter b in this.characterButtons)
            if (b.characterData != null && b.characterData.eCharacter == SaveManager.__field_Instance.config.preferences.selectedCharacter) { this.startBtn = b; break; }
        MyButtonCharacter.A_Select += this.OnSelectCharacter;
        MyButtonCharacter.A_Confirm += this.OnConfirmCharacter;
    }
}
public partial class SkinSelection
{
    public void CreateNavigation(Button backButton) { this.EnableNavigation(backButton); }
    public void EnableNavigation(Button backButton)
    {
        for (int i = 0; i < this.skins.Count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnLeft = i == 0 ? backButton : this.containers[i - 1].GetButton();
            if (i < this.containers.Count - 1) nav.selectOnRight = this.containers[i + 1].GetButton();
            nav.selectOnDown = this.b_confirm.GetButton();
            this.containers[i].GetButton().navigation = nav;
        }
        this.SetConfirmButtonNav();
    }
    public void SetConfirmButtonNav()
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.mode = Navigation.Mode.Explicit;
        nav.selectOnUp = this.containers[this.currentlySelected].GetButton();
        this.b_confirm.GetButton().navigation = nav;
    }
}
public partial class MapStatsWindow
{
    public void OnMapSelected(SelectionGroupToggleSingleButton mapButton, MapData mapData)
    {
        var buttons = new List<Button>();
        foreach (var tier in this.tierButtons) buttons.Add(tier.GetButton());
        buttons.Add(this.btnChallenges.GetButton());
        foreach (Button b in buttons)
        {
            Navigation nav = b.navigation;
            nav.selectOnLeft = mapButton.GetButton();
            b.navigation = nav;
        }
    }
    public void RefreshTiers()
    {
        EMap map = this.mapSelectionUi.runConfig.mapData.eMap;
        int tiers = map != EMap.Graveyard ? 3 : 1;
        int highest = SaveManager.__field_Instance.progression.menuMeta.GetHighestCompletedTier(map);
        for (int i = 0; i < this.tierButtons.Length; i++)
        {
            this.tierButtons[i].CanSelect(i <= highest + 1);
            this.tierButtons[i].SetCompleted(i <= highest, this.mapSelectionUi.runConfig);
            this.tierButtons[i].gameObject.SetActive(i < tiers);
        }
        for (int i = 0; i < tiers; i++)
        {
            Navigation nav = this.tierButtons[i].GetButton().navigation;
            bool last = i == tiers - 1;
            nav.selectOnDown = last ? this.btnChallenges.GetButton() : this.tierButtons[i + 1].GetButton();
            if (last)
            {
                Navigation up = this.btnChallenges.GetButton().navigation;
                up.selectOnUp = this.tierButtons[i].GetButton();
                this.btnChallenges.GetButton().navigation = up;
            }
            this.tierButtons[i].GetButton().navigation = nav;
        }
        this.tierSelection.FindButtons();
    }
    public void Refresh()
    {
        this.RefreshTiers();
        int tier = this.tierSelection.GetSelectedIndex();
        RunConfig run = this.mapSelectionUi.runConfig;
        string stages = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "STAGES").GetLocalizedString(new object[] { new Dictionary<string, string> { { "numStages", (tier + 1).ToString() } } });
        string text = stages + "\n<sprite name=silver> " + MyStringUtil.ShowOnlyDecimals(run.GetSilverMultiplier()) + "x " + LocalizationUtility.GetStatName(EStat.SilverIncreaseMultiplier) + "\n";
        if (run.challenge != null) text += "<color=orange>" + run.challenge.GetDisplayName() + "</color>";
        this.t_mapSpecs.text = text;
        MenuMeta meta = SaveManager.__field_Instance.progression.menuMeta;
        this.btnChallenges.SetInteractableButKeepSelectionOn(meta.IsTierCompleted(run.mapData.eMap, tier));
        this.newChallengesIndicator.SetActive(meta.mapsProgress.ContainsKey(run.mapData.eMap) && meta.mapsProgress[run.mapData.eMap].tierChallengeNotifications.Contains(tier));
    }
}
public partial class MapMenu
{
    public void OnSelectMap(MyButtonMap mapButton)
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.selectOnUp = mapButton.GetButton();
        this.b_confirm.GetButton().navigation = nav;
        this.selectedMap = mapButton.mapData;
        this.windowBackEscape.enabled = true;
        this.selectedButton = mapButton;
        bool none = mapButton.mapData == null;
        this.b_confirm.state = none ? MyButton.EButtonState.Inactive : MyButton.EButtonState.Active;
        this.b_confirm.RefreshState();
        if (none) this.t_buttonDisabledText.text = "Unavailable\nin demo :(";
    }
}
public partial class MapSelectionWindow
{
    public void InitButtons()
    {
        int i = 0;
        foreach (MapData map in DataManager.Instance.maps.OrderBy(a => a.unlockOrder).ToList())
        {
            GameObject entry = i <= 0 ? this.mapEntryPrefab : UnityEngine.Object.Instantiate<GameObject>(this.mapEntryPrefab, this.mapEntryPrefab.transform.parent);
            entry.GetComponent<MapEntry>().Set(map);
            i++;
        }
        Transform list = this.mapEntryPrefab.transform.parent;
        for (int c = 0; c < list.childCount; c++)
        {
            Button b = list.GetChild(c).GetComponent<Button>();
            Navigation nav = b.navigation;
            if (c > 0) nav.selectOnUp = list.GetChild(c - 1).GetComponent<Button>();
            if (c < list.childCount - 1) nav.selectOnDown = list.GetChild(c + 1).GetComponent<Button>();
            b.navigation = nav;
        }
        this.selectionGroup.FindButtons();
    }
}
public partial class UiAnimation
{
    public void CrossFadeAndScaleIn(float time, EEasing easing = (EEasing)0)
    {
        if (!this.checkedChildren) { this.checkedChildren = true; this.subElements = this.GetComponentsInChildren<MaskableGraphic>(); }
        foreach (MaskableGraphic g in this.subElements) g.CrossFadeAlpha(0f, 0f, true);
        foreach (MaskableGraphic g in this.subElements) g.CrossFadeAlpha(1f, time, true);
        this.Scale(0f, 0f, easing);
        this.Scale(1f, time, easing);
    }
    public void Update()
    {
        if (!(this.scaleTimer < 1f)) return;
        this.scaleTimer = Mathf.Clamp01(this.scaleTimer + Time.deltaTime / this.scaleTimespan);
        float t = this.scaleEasing == EEasing.InOutCirc ? Easing.InOutCirc(this.scaleTimer) : this.scaleEasing == EEasing.OutCirc ? Easing.OutCirc(this.scaleTimer) : this.scaleTimer;
        this.element.transform.localScale = Vector3.Lerp(Vector3.one * this.fromScale, Vector3.one * this.scaleTarget, t);
    }
}
public partial class PPController
{
    public void Awake()
    {
        PostProcessProfile profile = this.GetComponent<PostProcessVolume>().profile;
        profile.TryGetSettings<UnityEngine.Rendering.PostProcessing.Bloom>(out this.bloom);
        profile.TryGetSettings(out this.motionBlur);
        profile.TryGetSettings(out this.ao);
        CurrentSettings.A_SettingUpdated += this.OnSettingUpdated;
    }
    public void SetBloom(int value)
    {
        if (value < 0 || value > 2) return;
        this.bloom.enabled.value = value != 0;
        if (value != 0) this.bloom.fastMode.value = value == 1;
    }
}
public partial class ButtonNavigationBackdropAndText
{
    public void Select()
    {
        if (this.associatedContent != null) this.associatedContent.SetActive(true);
        if (!this.isTabSelectable) return;
        this.selected = true;
        this.text.color = this.textSelectedColor * this.overlayMultiplier;
        this.overlay.color = this.c_overlaySelected;
    }
}
