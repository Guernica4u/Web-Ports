// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5137

using Assets.Scripts.UI.Menu.Windows;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class UpdateNavOnSettingChanged : MonoBehaviour
{
    public TabsExplicitNavigation navigation; // 0x20
    public AutoScrollRect autoScrollRect; // 0x28
    // RVA: 0x37E370 VA: 0x18037E370
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x37E4C0 VA: 0x18037E4C0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x37E610 VA: 0x18037E610
    public void OnEnable()
    {
        object obj1;
        if (this.navigation == null)
        {
            obj1 = this.navigation;
        }
        else
        {
            this.navigation.Refresh();
            if (this.autoScrollRect == null)
            {
                var obj2 = this.autoScrollRect;
            }
            else
            {
                AutoScrollRect autoScrollRect1 = this.autoScrollRect;
                GameObject gameObject1 = autoScrollRect1.lastSelected;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameObject1 == null)
                {
                    return;
                }
                if (autoScrollRect1.lastSelected == null)
                {
                    obj1 = autoScrollRect1.lastSelected;
                }
                else
                {
                    RectTransform rectTransform1 = autoScrollRect1.lastSelected.GetComponent<RectTransform>();
                    autoScrollRect1.EnsureVisible(rectTransform1, 20.0f); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37E6E0 VA: 0x18037E6E0
    public void OnSettingUpdated(string settingName, object o1, object o2)
    {
        if (settingName == "show_advanced_settings")
        {
            this.Invoke("Refresh", 0f);
        }
    }
    // RVA: 0x37E610 VA: 0x18037E610
    public void Refresh()
    {
        object obj1;
        if (this.navigation == null)
        {
            obj1 = this.navigation;
        }
        else
        {
            this.navigation.Refresh();
            if (this.autoScrollRect == null)
            {
                var obj2 = this.autoScrollRect;
            }
            else
            {
                AutoScrollRect autoScrollRect1 = this.autoScrollRect;
                GameObject gameObject1 = autoScrollRect1.lastSelected;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameObject1 == null)
                {
                    return;
                }
                if (autoScrollRect1.lastSelected == null)
                {
                    obj1 = autoScrollRect1.lastSelected;
                }
                else
                {
                    RectTransform rectTransform1 = autoScrollRect1.lastSelected.GetComponent<RectTransform>();
                    autoScrollRect1.EnsureVisible(rectTransform1, 20.0f); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37E750 VA: 0x18037E750
    public void OnValidate()
    {
        TabsExplicitNavigation tabsExplicitNavigation1 = (((Component)this)).GetComponent<TabsExplicitNavigation>();
        this.navigation = tabsExplicitNavigation1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UpdateNavOnSettingChanged() : base()
    {
        {} return;
    }
}
