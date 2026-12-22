using System.Linq;
using UnityEngine.EventSystems;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using System.Collections;
using Rewired;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5147

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UnlocksFooter : MonoBehaviour
{
    public TextMeshProUGUI t_unlockName; // 0x20
    public TextMeshProUGUI t_unlockDescription; // 0x28
    public UnlockContainer unlockContainer; // 0x30
    public MyButton buyButton; // 0x38
    public RequirementPrefab[] reqContainers; // 0x40
    public RequirementsContainer requirementsContainer; // 0x48
    public GameObject buyContainer; // 0x50
    public TextMeshProUGUI t_buyPrice; // 0x58
    public TextMeshProUGUI t_suggestedBy; // 0x60
    public UnlocksExtraInformation extraInformation; // 0x68
    public ButtonNavigationSelectionOnly tabNavigation; // 0x70
    public static Action<UnlockableBase> A_Purchased; // static @0x0
    [global::System.NonSerialized] public UnlockContainer lastSelected; // 0x78
    [global::System.NonSerialized] public Vector2 reqContainerPosDefault; // 0x80
    [global::System.NonSerialized] public Vector2 reqContainerPosSmall; // 0x88
    [global::System.NonSerialized] public Vector2 reqContainerScaleDefault; // 0x90
    [global::System.NonSerialized] public Vector2 reqContainerScaleSmall; // 0x98
    public Window parentWindow; // 0xa0
    // RVA: 0x37BBF0 VA: 0x18037BBF0
    public void Awake()
    {
        this.SetEmpty();
        Action<UnlockContainer> action11 = UnlockContainer.A_Selected;
        Action<UnlockContainer> action12 = new Action<UnlockContainer>(this.OnUnlockSelected);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<UnlockContainer> action13 = delegate1 as Action<UnlockContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            UnlockContainer.A_Selected = action13;
            Action<UnlockContainer> action14 = delegate1 as Action<UnlockContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlockContainer.A_Selected = null;
        }
        Action<UnlockContainer> action15 = MyButtonUnlock.A_Clicked;
        Action<UnlockContainer> action16 = new Action<UnlockContainer>(this.OnUnlockClicked);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<UnlockContainer> action17 = delegate2 as Action<UnlockContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonUnlock.A_Clicked = action17;
            Action<UnlockContainer> action18 = delegate2 as Action<UnlockContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonUnlock.A_Clicked = null;
        }
        if (this.tabNavigation == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action19 = this.tabNavigation.A_ButtonSelected;
        ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.tabNavigation;
        Action<int> action110 = new Action<int>(this.OnTabChanged);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<int> action111 = delegate3 as Action<int>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            buttonNavigationSelectionOnly1.A_ButtonSelected = action111;
            Action<int> action112 = delegate3 as Action<int>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            buttonNavigationSelectionOnly1.A_ButtonSelected = null;
        }
    }
    // RVA: 0x37BEE0 VA: 0x18037BEE0
    public void OnDestroy()
    {
        Action<UnlockContainer> action11 = UnlockContainer.A_Selected;
        Action<UnlockContainer> action12 = new Action<UnlockContainer>(this.OnUnlockSelected);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<UnlockContainer> action13 = delegate1 as Action<UnlockContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            UnlockContainer.A_Selected = action13;
            Action<UnlockContainer> action14 = delegate1 as Action<UnlockContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlockContainer.A_Selected = null;
        }
        Action<UnlockContainer> action15 = MyButtonUnlock.A_Clicked;
        Action<UnlockContainer> action16 = new Action<UnlockContainer>(this.OnUnlockClicked);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<UnlockContainer> action17 = delegate2 as Action<UnlockContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonUnlock.A_Clicked = action17;
            Action<UnlockContainer> action18 = delegate2 as Action<UnlockContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonUnlock.A_Clicked = null;
        }
        if (this.tabNavigation == null)
        {
            throw new NullReferenceException();
        }
        Action<int> action19 = this.tabNavigation.A_ButtonSelected;
        ButtonNavigationSelectionOnly buttonNavigationSelectionOnly1 = this.tabNavigation;
        Action<int> action110 = new Action<int>(this.OnTabChanged);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<int> action111 = delegate3 as Action<int>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            buttonNavigationSelectionOnly1.A_ButtonSelected = action111;
            Action<int> action112 = delegate3 as Action<int>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            buttonNavigationSelectionOnly1.A_ButtonSelected = null;
        }
    }
    // RVA: 0x37C1D0 VA: 0x18037C1D0
    public void OnTabChanged(int index)
    {
        this.SetEmpty(); return;
    }
    // RVA: 0x37CBB0 VA: 0x18037CBB0
    public void SetEmpty()
    {
        object obj3;
        if (this.t_unlockName == null)
        {
            obj3 = this.t_unlockName;
        }
        else
        {
            this.t_unlockName.text = "";
            TextMeshProUGUI textMeshProUgui1 = this.t_unlockDescription;
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = "";
                if (this.t_suggestedBy == null)
                {
                    obj3 = this.t_suggestedBy;
                }
                else
                {
                    UnlockContainer unlockContainer1;
                    this.t_suggestedBy.text = "";
                    if (this.unlockContainer == null)
                    {
                        unlockContainer1 = this.unlockContainer;
                    }
                    else
                    {
                        RawImage rawImage1 = this.unlockContainer.icon;
                        if (rawImage1 == null)
                        {
                            unlockContainer1 = this.unlockContainer;
                        }
                        else
                        {
                            UnlockContainer unlockContainer2 = this.unlockContainer;
                            rawImage1.enabled = false;
                            GameObject gameObject1 = unlockContainer2.notPurchasedOverlay;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(false);
                                if (this.buyContainer == null)
                                {
                                    obj3 = this.buyContainer;
                                }
                                else
                                {
                                    this.buyContainer.SetActive(false);
                                    RequirementsContainer requirementsContainer1 = this.requirementsContainer;
                                    if (requirementsContainer1 != null)
                                    {
                                        GameObject gameObject2 = requirementsContainer1.gameObject;
                                        if (gameObject2 != null)
                                        {
                                            gameObject2.SetActive(false);
                                            if (this.extraInformation == null)
                                            {
                                                obj3 = this.extraInformation;
                                            }
                                            else
                                            {
                                                GameObject gameObject3 = this.extraInformation.gameObject;
                                                if (gameObject3 != null)
                                                {
                                                    gameObject3.SetActive(false); return;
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
    // RVA: 0x37C260 VA: 0x18037C260
    public void OnUnlockSelected(UnlockContainer container)
    {
        this.lastSelected = container;
        if (container != null)
        {
            if (this.unlockContainer == null)
            {
                UnlockContainer unlockContainer1 = this.unlockContainer;
            }
            else
            {
                UnlockableBase unlockableBase1 = this.unlockContainer.unlockable;
                UnlockableBase unlockableBase2 = container.unlockable;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(unlockableBase2 == unlockableBase1))
                {
                    this.Refresh(container);
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37C310 VA: 0x18037C310
    public void Refresh(UnlockContainer container)
    {
        this.extraInformation.gameObject.SetActive(false);
        this.requirementsContainer.gameObject.SetActive(true);
        this.unlockContainer.Set(container.unlockable);
        this.t_suggestedBy.text = string.Empty;
        UnlockableBase u = container.unlockable;
        if (u == null || !u.isEnabled)
        {
            this.t_unlockDescription.gameObject.SetActive(true);
            this.t_unlockName.gameObject.SetActive(true);
            this.t_unlockName.text = "???";
            this.t_unlockDescription.text = "";
            this.t_suggestedBy.text = "";
            this.buyContainer.SetActive(false);
            this.requirementsContainer.gameObject.SetActive(false);
            this.extraInformation.gameObject.SetActive(false);
            return;
        }
        this.buyButton.gameObject.SetActive(true);
        foreach (RequirementPrefab r in this.reqContainers) r.gameObject.SetActive(false);
        this.buyContainer.SetActive(container.isUnlocked && !container.isPurchased);
        this.t_unlockName.text = u.GetName();
        RectTransform rt = this.requirementsContainer.GetComponent<RectTransform>();
        if (!container.isUnlocked)
        {
            this.t_unlockDescription.gameObject.SetActive(false);
            this.requirementsContainer.Set(u);
            rt.anchoredPosition = this.reqContainerPosDefault;
            rt.sizeDelta = this.reqContainerScaleDefault;
            return;
        }
        if (!container.isPurchased)
        {
            this.t_buyPrice.text = "<sprite name=silver> " + u.GetPrice().ToString();
            this.t_unlockDescription.gameObject.SetActive(false);
            this.requirementsContainer.gameObject.SetActive(true);
            this.requirementsContainer.Set(u);
            foreach (RequirementPrefab r in this.requirementsContainer.reqContainers) { r.progress.SetActive(false); r.t_progress.text = ""; }
            rt.anchoredPosition = this.reqContainerPosSmall;
            rt.sizeDelta = this.reqContainerScaleSmall;
            return;
        }
        this.t_unlockDescription.gameObject.SetActive(true);
        this.t_unlockDescription.text = u.GetDescription();
        if (!string.IsNullOrEmpty(u.author))
            this.t_suggestedBy.text = LocalizationUtility.GetLocalizedString("Unlockables", "SUGGESTED_BY", new Dictionary<string, string> { { "author", u.author } });
        this.extraInformation.gameObject.SetActive(true);
        this.extraInformation.t_infoNumbers.gameObject.SetActive(false);
        if (u is WeaponData w) this.extraInformation.SetInfoWeapon(w);
        else if (u is CharacterData ch) this.extraInformation.SetCharacterInformation(ch);
        else this.extraInformation.gameObject.SetActive(false);
    }
    // RVA: 0x37C1E0 VA: 0x18037C1E0
    public void OnUnlockClicked(UnlockContainer container)
    {
        if (this.buyButton == null)
        {
            MyButton myButton1 = this.buyButton;
        }
        else
        {
            GameObject gameObject1 = this.buyButton.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                MyButton myButton2 = this.buyButton;
                RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                ButtonManager.ForceHoverButton(myButton2); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37CCE0 VA: 0x18037CCE0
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
    // RVA: 0x37D180 VA: 0x18037D180
    public UnlocksFooter() : base()
    {
        this.reqContainerPosDefault = new Vector2(662f, -100f);
        this.reqContainerPosSmall = new Vector2(563f, -100f);
        this.reqContainerScaleDefault = new Vector2(1000f, 77f);
        this.reqContainerScaleSmall = new Vector2(800f, 77f);
    }
}
