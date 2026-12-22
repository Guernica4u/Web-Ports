// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5119

using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InvertedSettingTroll : MonoBehaviour
{
    [global::System.NonSerialized] public BetterSetting betterSetting; // 0x20
    public static int trollStage; // static @0x0
    [global::System.NonSerialized] public float startedTrollingTime; // 0x28
    [global::System.NonSerialized] public float trollCooldownSeconds; // 0x2c
    // RVA: 0x36DD10 VA: 0x18036DD10
    public void Start()
    {
        BetterSetting betterSetting1 = (((Component)this)).GetComponent<BetterSetting>();
        this.betterSetting = betterSetting1;
        this.Refresh();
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
    // RVA: 0x36D8D0 VA: 0x18036D8D0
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
    // RVA: 0x36DA20 VA: 0x18036DA20
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if (settingName == "vsync")
        {
            this.Refresh();
        }
    }
    // RVA: 0x36DA80 VA: 0x18036DA80
    public void Refresh()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 == null)
        {
            return;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            object obj9;
            if ((SaveManager.__field_Instance).config == null)
            {
                return;
            }
            float real1 = Time.time;
            if (ChallengeModifierInvertedControls.disableInvertedControlsOptions)
            {
                if (InvertedSettingTroll.trollStage != 0)
                {
                    float real2 = real1 - this.startedTrollingTime;
                    if (((real2) > (this.trollCooldownSeconds)) == false)
                    {
                        return;
                    }
                }
                GameManager gameManager1 = GameManager.Instance;
                bool flag2 = (gameManager1 != null);
                string obj6;
                if (flag2)
                {
                    float real3 = Time.time;
                    this.startedTrollingTime = real3;
                    InvertedSettingTroll.trollStage = 1;
                    obj6 = "TROLL_INVERTED_CONTROLS";
                }
                else
                {
                    obj6 = "TROLL_INVERTED_CONTROLS_2";
                }
                BetterSetting betterSetting1 = this.betterSetting;
                string text1 = LocalizationUtility.GetLocalizedString("Other", obj6);
                if (betterSetting1 != null)
                {
                    betterSetting1.Disable(((text1 != null) ? text1 : "")); return;
                }
            }
            else if (this.betterSetting == null)
            {
                obj9 = this.betterSetting;
            }
            else
            {
                GameObject gameObject1 = this.betterSetting.disabledOverlay;
                if (gameObject1 == null)
                {
                    obj9 = this.betterSetting;
                }
                else
                {
                    gameObject1.SetActive(false);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x36DE90 VA: 0x18036DE90
    public InvertedSettingTroll() : base()
    {
        this.trollCooldownSeconds = 20.0f;
        {} return;
    }
}
