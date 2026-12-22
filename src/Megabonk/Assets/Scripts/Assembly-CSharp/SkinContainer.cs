// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5052

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SkinContainer : MyButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    public RawImage skinIcon; // 0x58
    public GameObject locked; // 0x60
    public GameObject notSelectedOverlay; // 0x68
    public GameObject purchaseOverlay; // 0x70
    public TextMeshProUGUI t_price; // 0x78
    public SkinData skin; // 0x80
    public static Action<SkinContainer> A_Hover; // static @0x0
    public static Action<SkinContainer> A_HoverMouse; // static @0x8
    public static Action<SkinContainer> A_HoverMouseExit; // static @0x10
    public static Action<SkinData> A_Purchased; // static @0x18
    // RVA: 0x559120 VA: 0x180559120
    public void SetSkin(SkinData skin)
    {
        object obj11;
        string num1 = default;
        this.skin = skin;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (MyAchievements.IsUnlocked(skin, out num1))
        {
            object obj5;
            if (this.skinIcon == null)
            {
                obj5 = this.skinIcon;
            }
            else
            {
                GameObject gameObject1 = this.skinIcon.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(true);
                    if (this.locked == null)
                    {
                        obj5 = this.locked;
                    }
                    else
                    {
                        this.locked.SetActive(false);
                        if (skin != null)
                        {
                            if (this.skinIcon == null)
                            {
                                obj5 = this.skinIcon;
                            }
                            else
                            {
                                this.skinIcon.texture = skin.icon;
                                GameObject gameObject2 = this.purchaseOverlay;
                                bool flag2 = MyAchievements.IsPurchased(skin);
                                if (gameObject2 != null)
                                {
                                    gameObject2.SetActive(!(flag2));
                                    TextMeshProUGUI textMeshProUgui1 = this.t_price;
                                    int num2 = skin.GetPrice();
                                    object obj9 = (object)(num2);
                                    string text1 = string.Format("<sprite name=silver> {0}", obj9);
                                    if (textMeshProUgui1 != null)
                                    {
                                        textMeshProUgui1.text = text1;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        if (this.skinIcon == null)
        {
            obj11 = this.skinIcon;
        }
        else
        {
            GameObject gameObject3 = this.skinIcon.gameObject;
            if (gameObject3 != null)
            {
                gameObject3.SetActive(false);
                if (this.locked == null)
                {
                    obj11 = this.locked;
                }
                else
                {
                    this.locked.SetActive(true);
                    if (this.purchaseOverlay == null)
                    {
                        obj11 = this.purchaseOverlay;
                    }
                    else
                    {
                        this.purchaseOverlay.SetActive(false);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5590E0 VA: 0x1805590E0
    public void SetSelected(bool isSelected)
    {
        if (this.notSelectedOverlay == null)
        {
            GameObject gameObject1 = this.notSelectedOverlay;
        }
        else
        {
            GameObject gameObject2 = this.notSelectedOverlay.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(!(isSelected)); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x559320 VA: 0x180559320 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            this.TooltipHoverEnter();
            if (this.locked == null)
            {
                throw new NullReferenceException();
            }
            if (this.locked.activeInHierarchy)
            {
                return;
            }
            if (SkinContainer.A_Hover == null)
            {
                var obj1 = SkinContainer.A_Hover;
                return;
            }
            SkinContainer.A_Hover.Invoke(this);
            return;
        }
    }
    // RVA: 0x558BC0 VA: 0x180558BC0
    public bool IsLocked()
    {
        if (this.locked == null)
        {
            throw new NullReferenceException();
        }
        return this.locked.activeInHierarchy; /* tail */
    }
    // RVA: 0x558BE0 VA: 0x180558BE0
    public bool NeedPurchase()
    {
        SkinData skinData1 = this.skin;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag1 = MyAchievements.IsPurchased(skinData1);
        return !(flag1);
    }
    // RVA: 0x558BA0 VA: 0x180558BA0
    public ECharacter GetCharacter()
    {
        if (this.skin == null)
        {
            throw new NullReferenceException();
        }
        return this.skin.character;
    }
    // RVA: 0x558FA0 VA: 0x180558FA0 Slot: 6
    public override void StopHover()
    {
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.HideTip(); return;
    }
    // RVA: 0x558FA0 VA: 0x180558FA0
    public void OnDisable()
    {
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.HideTip(); return;
    }
    // RVA: 0x558C40 VA: 0x180558C40 Slot: 7
    public override void OnClick()
    {
        string num1 = default;
        SkinData skinData1 = this.skin;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (MyAchievements.IsPurchased(skinData1))
        {
            return;
        }
        SkinData skinData2 = this.skin;
        if (!(MyAchievements.IsUnlocked(skinData2, out num1)))
        {
            return;
        }
        if (this.skin == null)
        {
            var obj7 = this.skin;
        }
        else
        {
            int num2 = this.skin.GetPrice();
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj9;
                if (saveManager1.progression == null)
                {
                    obj9 = saveManager1.progression;
                }
                else if (!(saveManager1.progression.silver < num2))
                {
                    object obj20 = (object)(num2);
                    string text1 = string.Format("Purchase skin for <sprite name=silver> {0}?", obj20);
                    if (AlwaysUi.Instance == null)
                    {
                        var obj22 = AlwaysUi.Instance;
                    }
                    else
                    {
                        DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
                        Action action1 = new Action(this._OnClick_b__18_0);
                        if (dynamicWindows1 != null)
                        {
                            dynamicWindows1.NewWindowPrompt("Skin", text1, action1);
                            return;
                        }
                    }
                    throw new NullReferenceException();
                }
                else if (AlwaysUi.Instance == null)
                {
                    obj9 = AlwaysUi.Instance;
                }
                else
                {
                    UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
                    string text2 = LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD");
                    Transform transform1 = this.transform;
                    if (transform1 != null)
                    {
                        Vector3 vector31 = transform1.position;
                        float real1 = vector31.z;
                        float real2 = vector31.y;
                        float real3 = vector31.x;
                        float real4 = vector31.x;
                        float real5 = vector31.y;
                        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                        if (uiTextPopup1 != null)
                        {
                            Color color1 = MyColorUtility.interactDisabledOutlineColor;
                            long num4 = ((long)(1.0f));
                            uiTextPopup1.SetText(text2, new Vector3 { x = real4, y = real5, z = real1 }, color1, num4);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5593A0 VA: 0x1805593A0
    public void TooltipHoverEnter()
    {
        string text2;
        ToolTip toolTip2;
        if (this.locked != null)
        {
            goto L_180559497;
        }
        GameObject gameObject1 = this.locked;
        L_180559496:
        throw new NullReferenceException();
        L_180559497:
        bool flag1 = this.locked.activeInHierarchy;
        if (this.skin == null)
        {
            throw new NullReferenceException();
        }
        if (!flag1)
        {
            ToolTip toolTip1 = ToolTip.Instance;
            string text1 = this.skin.GetName();
            text2 = text1;
            toolTip2 = toolTip1;
        }
        else
        {
            ToolTip toolTip3 = ToolTip.Instance;
            MyAchievement myAchievement1 = this.skin.GetUnlockRequirement();
            if (myAchievement1 == null)
            {
                throw new NullReferenceException();
            }
            string text3 = myAchievement1.GetUnlockRequirement();
            text2 = text3;
            toolTip2 = toolTip3;
        }
        RectTransform rectTransform1 = this.GetComponent<RectTransform>();
        if (toolTip2 == null)
        {
            throw new NullReferenceException();
        }
        toolTip2.SetTip(text2, rectTransform1); return;
    }
    // RVA: 0x558FA0 VA: 0x180558FA0
    public void TooltipHoverExit()
    {
        if (ToolTip.Instance == null)
        {
            throw new NullReferenceException();
        }
        ToolTip.Instance.HideTip(); return;
    }
    // RVA: 0x558FF0 VA: 0x180558FF0 Slot: 8
    public void OnPointerEnter(PointerEventData eventData)
    {
        unsafe
        {
            Action<SkinContainer> action11 = SkinContainer.A_HoverMouse;
            if (action11 != null)
            {
                action11.Invoke(this);
            }
            this.TooltipHoverEnter(); return;
        }
    }
    // RVA: 0x559050 VA: 0x180559050 Slot: 9
    public void OnPointerExit(PointerEventData eventData)
    {
        unsafe
        {
            Action<SkinContainer> action11 = SkinContainer.A_HoverMouseExit;
            if (action11 != null)
            {
                action11.Invoke(this);
            }
            if (ToolTip.Instance == null)
            {
                throw new NullReferenceException();
            }
            ToolTip.Instance.HideTip(); return;
        }
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public SkinContainer() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
    // RVA: 0x5594A0 VA: 0x1805594A0
    public void _OnClick_b__18_0()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj2;
                if (saveManager1.progression == null)
                {
                    obj2 = saveManager1.progression;
                }
                else
                {
                    bool flag1 = saveManager1.progression.PurchaseUnlockable(this.skin);
                    if (this.purchaseOverlay == null)
                    {
                        obj2 = this.purchaseOverlay;
                    }
                    else
                    {
                        this.purchaseOverlay.SetActive(false);
                        Action<SkinData> action11 = SkinContainer.A_Purchased;
                        if (action11 != null)
                        {
                            action11.Invoke(this.skin);
                        }
                        if (SkinContainer.A_Hover == null)
                        {
                            return;
                        }
                        SkinContainer.A_Hover.Invoke(this);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
}
