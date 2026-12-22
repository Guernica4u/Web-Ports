// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5036

using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MyButtonResolution : MyButton
{
    public TextMeshProUGUI t_resolution; // 0x58
    public GameObject selected; // 0x60
    [global::System.NonSerialized] public int value; // 0x68
    // RVA: 0x553EB0 VA: 0x180553EB0
    public void Awake()
    {
        base.Awake();
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<int> action11 = CurrentSettings.A_ResolutionChanged;
        Action<int> action12 = new Action<int>(this.OnResolutionChanged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_ResolutionChanged = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_ResolutionChanged = null;
        }
    }
    // RVA: 0x5541D0 VA: 0x1805541D0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<int> action11 = CurrentSettings.A_ResolutionChanged;
        Action<int> action12 = new Action<int>(this.OnResolutionChanged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_ResolutionChanged = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_ResolutionChanged = null;
        }
    }
    // RVA: 0x5543B0 VA: 0x1805543B0
    public void SetResolution(Resolution resolution, bool isSelected, int value)
    {
        this.value = value;
        TextMeshProUGUI textMeshProUgui1 = this.t_resolution;
        int num1 = resolution.width;
        object obj6 = (object)(num1);
        int num3 = resolution.height;
        object obj7 = (object)(num3);
        string text1 = string.Format("{0}x{1}", obj6, obj7);
        if (textMeshProUgui1 != null)
        {
            textMeshProUgui1.text = text1;
            if (this.selected == null)
            {
                GameObject gameObject1 = this.selected;
            }
            else
            {
                this.selected.SetActive(isSelected);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x554000 VA: 0x180554000
    public void ClickButton()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
        Type type1 = Type.GetTypeFromHandle(typeof(CFVideoSettings).TypeHandle);
        if (type1 == null)
        {
            var obj6 = typeof(CFVideoSettings).TypeHandle;
        }
        else
        {
            FieldInfo fieldInfo1 = type1.GetField("resolution");
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            if (fieldInfo1 != null)
            {
                CurrentSettings currentSettings1 = CurrentSettings.Instance;
                string text1 = fieldInfo1.Name;
                int num1 = this.value;
                object obj10 = (object)(num1);
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    ConfigSaveFile configSaveFile1;
                    if (saveManager1.config == null)
                    {
                        configSaveFile1 = saveManager1.config;
                    }
                    else if (currentSettings1 == null)
                    {
                        configSaveFile1 = saveManager1.config;
                    }
                    else
                    {
                        currentSettings1.BetterUpdateCfSettings(text1, obj10, saveManager1.config.cfVideoSettings);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x554380 VA: 0x180554380
    public void Select()
    {
        if (this.selected == null)
        {
            GameObject gameObject1 = this.selected;
        }
        else
        {
            GameObject gameObject2 = this.selected.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(true); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5541A0 VA: 0x1805541A0
    public void Deselect()
    {
        if (this.selected == null)
        {
            GameObject gameObject1 = this.selected;
        }
        else
        {
            GameObject gameObject2 = this.selected.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x554320 VA: 0x180554320
    public void OnResolutionChanged(int resIndex)
    {
        if (this.selected == null)
        {
            GameObject gameObject1 = this.selected;
        }
        else if (resIndex == this.value)
        {
            GameObject gameObject2 = this.selected.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(true); return;
            }
        }
        else
        {
            GameObject gameObject3 = this.selected.gameObject;
            if (gameObject3 != null)
            {
                gameObject3.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void StartHover()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void StopHover()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonResolution() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
