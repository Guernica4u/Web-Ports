// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5089

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts._Data.Hats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class HatSelection : MonoBehaviour
{
    public HatSelectionPopupWindow hatSelectionPopupWindow; // 0x20
    public Texture noHatTexture; // 0x28
    public LocalizedString localizedNoHat; // 0x30
    public ButtonTextWrapper textWrapper; // 0x38
    public TextSizer textSizer; // 0x40
    public static int index; // static @0x0
    public TextMeshProUGUI t_hatName; // 0x48
    public RawImage i_hatIcon; // 0x50
    [global::System.NonSerialized] public List<HatData> availableHats; // 0x58
    [global::System.NonSerialized] public ECharacter character; // 0x60
    public HatData selectedHatData; // 0x68
    public static Action A_HatChanged; // static @0x8
    public static Action<HatData> A_HatHover; // static @0x10
    // RVA: 0x567DD0 VA: 0x180567DD0
    public void Awake()
    {
        Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Select;
        Action<MyButtonCharacter> action12 = new Action<MyButtonCharacter>(this.OnSelectCharacter);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButtonCharacter> action13 = delegate1 as Action<MyButtonCharacter>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonCharacter.A_Select = action13;
            Action<MyButtonCharacter> action14 = delegate1 as Action<MyButtonCharacter>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonCharacter.A_Select = null;
        }
    }
    // RVA: 0x568230 VA: 0x180568230
    public void OnDestroy()
    {
        Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Select;
        Action<MyButtonCharacter> action12 = new Action<MyButtonCharacter>(this.OnSelectCharacter);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButtonCharacter> action13 = delegate1 as Action<MyButtonCharacter>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonCharacter.A_Select = action13;
            Action<MyButtonCharacter> action14 = delegate1 as Action<MyButtonCharacter>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonCharacter.A_Select = null;
        }
    }
    // RVA: 0x568360 VA: 0x180568360
    public void OnEnable()
    {
        this.CheckInit(true);
        HatSelectionPopupWindow hatSelectionPopupWindow1 = this.hatSelectionPopupWindow;
        if (hatSelectionPopupWindow1 == null)
        {
            throw new NullReferenceException();
        }
        hatSelectionPopupWindow1.RefreshHatButtons(this.availableHats, this.selectedHatData); return;
    }
    // RVA: 0x567F00 VA: 0x180567F00
    public void CheckInit(bool force)
    {
        object obj7;
        HatSelection hatSelection1 = this;
        if (this.availableHats != null)
        {
            if (!(force))
            {
                return;
            }
        }
        List<HatData> list11 = new List<HatData>();
        this.availableHats = list11;
        if (this.availableHats == null)
        {
            obj7 = this.availableHats;
        }
        else
        {
            object obj8 = null;
            global::WebPort.Raw.L(this.availableHats)._version += 1;
            object[] objectArray1 = global::WebPort.Raw.L(this.availableHats)._items;
            if (objectArray1 == null)
            {
                obj7 = this.availableHats;
            }
            else
            {
                DataManager dataManager1;
                int num1 = global::WebPort.Raw.L(this.availableHats)._size;
                long num2 = unchecked((long)(int)(num1));
                if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(this.availableHats)._items.Length)))
                {
                    global::WebPort.Raw.L(this.availableHats)._size = unchecked((int)(num2)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(objectArray1.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    objectArray1[num2] = null;
                }
                else
                {
                    this.availableHats.Add(null);
                }
                if (DataManager.Instance == null)
                {
                    dataManager1 = DataManager.Instance;
                }
                else
                {
                    List<HatData> list12 = DataManager.Instance.unsortedHats;
                    if (list12 == null)
                    {
                        dataManager1 = DataManager.Instance;
                    }
                    else
                    {
                        HatSelection hatSelection2;
                        List<HatData>.Enumerator list13 = list12.GetEnumerator();
                        List<HatData>.Enumerator list14 = list13;
                        ;
                        long num3 = 0;
                        object obj15 = null;
                        try
                        {
                            while (true)
                            {
                                if (!(list14.MoveNext()))
                                {
                                    break;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                                if (MyAchievements.IsPurchased(list14.Current))
                                {
                                    if (this.availableHats == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    object obj16 = (global::WebPort.Raw.Add(this.availableHats, list14.Current));
                                }
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            ;
                            throw;
                            hatSelection2 = hatSelection1;
                        }
                        list14.Dispose();
                        hatSelection2 = this;
                        if (hatSelection2.availableHats == null)
                        {
                            obj7 = hatSelection2.availableHats;
                        }
                        else
                        {
                            hatSelection2.availableHats.Sort();
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_18056816f:
        throw new NullReferenceException();
    }
    // RVA: 0x568180 VA: 0x180568180
    public void HoverHat(HatData hatData)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
            if (HatSelection.A_HatHover == null)
            {
                return;
            }
            HatSelection.A_HatHover.Invoke(hatData);
            return;
        }
    }
    // RVA: 0x5684E0 VA: 0x1805684E0
    public void SelectHat(HatData hatData)
    {
        unsafe
        {
            EHat eHat1;
            object obj6;
            this.CheckInit(false);
            this.selectedHatData = hatData;
            HatData hatData1 = this.selectedHatData;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(hatData1 != null))
            {
                eHat1 = default;
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    if (saveManager1.config == null)
                    {
                        obj6 = saveManager1.config;
                    }
                    else
                    {
                        Preferences preferences1 = saveManager1.config.preferences;
                        if (preferences1 == null)
                        {
                            obj6 = saveManager1.config;
                        }
                        else
                        {
                            preferences1.SetCharacterHat(this.character, eHat1);
                            HatSelectionPopupWindow hatSelectionPopupWindow1 = this.hatSelectionPopupWindow;
                            if (hatSelectionPopupWindow1 != null)
                            {
                                hatSelectionPopupWindow1.FindStartButton(this.selectedHatData);
                                this.UpdateHatText();
                                RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
                                Action action1 = HatSelection.A_HatChanged;
                                if (action1 != null)
                                {
                                    action1.Invoke();
                                }
                                return;
                            }
                        }
                    }
                }
            }
            else if (this.selectedHatData == null)
            {
                obj6 = this.selectedHatData;
            }
            else
            {
                var obj11 = this.selectedHatData;
                eHat1 = obj11.eHat;
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 != null)
                {
                    if (saveManager2.config == null)
                    {
                        obj6 = saveManager2.config;
                    }
                    else
                    {
                        Preferences preferences2 = saveManager2.config.preferences;
                        if (preferences2 == null)
                        {
                            obj6 = saveManager2.config;
                        }
                        else
                        {
                            preferences2.SetCharacterHat(this.character, eHat1);
                            HatSelectionPopupWindow hatSelectionPopupWindow2 = this.hatSelectionPopupWindow;
                            if (hatSelectionPopupWindow2 != null)
                            {
                                hatSelectionPopupWindow2.FindStartButton(this.selectedHatData);
                                this.UpdateHatText();
                                RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
                                Action action2 = HatSelection.A_HatChanged;
                                if (action2 != null)
                                {
                                    action2.Invoke();
                                }
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x568670 VA: 0x180568670
    public void UpdateHatText()
    {
        object obj4;
        TextMeshProUGUI textMeshProUgui1;
        Texture texture1;
        this.CheckInit(false);
        HatData hatData1 = this.selectedHatData;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (hatData1 != null)
        {
            if (this.selectedHatData == null)
            {
                obj4 = this.selectedHatData;
                textMeshProUgui1 = this.t_hatName;
            }
            else
            {
                TextMeshProUGUI textMeshProUgui2 = this.t_hatName;
                string text1 = this.selectedHatData.GetName();
                string text2 = ((text1 != null) ? text1 : "");
                if (textMeshProUgui2 != null)
                {
                    object obj9;
                    textMeshProUgui2.text = text2;
                    if (this.selectedHatData == null)
                    {
                        obj9 = this.selectedHatData;
                    }
                    else if (this.i_hatIcon == null)
                    {
                        obj4 = this.i_hatIcon;
                        obj9 = this.selectedHatData;
                    }
                    else
                    {
                        texture1 = this.selectedHatData.icon;
                        this.i_hatIcon.texture = texture1;
                        if (this.textSizer == null)
                        {
                            obj4 = this.textSizer;
                        }
                        else
                        {
                            this.textSizer.Recalculate();
                            if (this.textSizer == null)
                            {
                                obj4 = this.textSizer;
                            }
                            else
                            {
                                this.textSizer.Refresh();
                                if (this.textWrapper == null)
                                {
                                    obj4 = this.textWrapper;
                                }
                                else
                                {
                                    this.textWrapper.Refresh(); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        else
        {
            if (this.localizedNoHat == null)
            {
                obj4 = this.localizedNoHat;
                textMeshProUgui1 = this.t_hatName;
            }
            else
            {
                TextMeshProUGUI textMeshProUgui3 = this.t_hatName;
                string text3 = this.localizedNoHat.GetLocalizedString();
                string text4 = ((text3 != null) ? text3 : "");
                if (textMeshProUgui3 != null)
                {
                    textMeshProUgui3.text = text4;
                    if (this.i_hatIcon == null)
                    {
                        obj4 = this.i_hatIcon;
                    }
                    else
                    {
                        texture1 = this.noHatTexture;
                        this.i_hatIcon.texture = texture1;
                        if (this.textSizer == null)
                        {
                            obj4 = this.textSizer;
                        }
                        else
                        {
                            this.textSizer.Recalculate();
                            if (this.textSizer == null)
                            {
                                obj4 = this.textSizer;
                            }
                            else
                            {
                                this.textSizer.Refresh();
                                if (this.textWrapper == null)
                                {
                                    obj4 = this.textWrapper;
                                }
                                else
                                {
                                    this.textWrapper.Refresh(); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5683A0 VA: 0x1805683A0
    public void OnSelectCharacter(MyButtonCharacter characterButton)
    {
        this.CheckInit(false);
        if (characterButton != null)
        {
            CharacterData characterData1 = characterButton.characterData;
            if (characterData1 != null)
            {
                this.character = characterData1.eCharacter;
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    object obj5;
                    if (saveManager1.config == null)
                    {
                        obj5 = saveManager1.config;
                    }
                    else
                    {
                        Preferences preferences1 = saveManager1.config.preferences;
                        if (preferences1 == null)
                        {
                            obj5 = saveManager1.config;
                        }
                        else
                        {
                            EHat eHat1 = preferences1.GetCharacterHat(this.character);
                            if (DataManager.Instance == null)
                            {
                                var obj8 = DataManager.Instance;
                            }
                            else
                            {
                                HatData hatData1 = DataManager.Instance.GetHat(eHat1);
                                this.selectedHatData = hatData1;
                                HatSelectionPopupWindow hatSelectionPopupWindow1 = this.hatSelectionPopupWindow;
                                if (hatSelectionPopupWindow1 != null)
                                {
                                    hatSelectionPopupWindow1.FindStartButton(this.selectedHatData);
                                    this.UpdateHatText(); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5681F0 VA: 0x1805681F0
    public int NumSongs()
    {
        if (this.availableHats == null)
        {
            throw new NullReferenceException();
        }
        int num1 = global::WebPort.Raw.L(this.availableHats)._size;
        return num1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public HatSelection() : base()
    {
        {} return;
    }
    // RVA: 0x5687E0 VA: 0x1805687E0
    static HatSelection()
    {
        HatSelection.index = -1;
    }
}
