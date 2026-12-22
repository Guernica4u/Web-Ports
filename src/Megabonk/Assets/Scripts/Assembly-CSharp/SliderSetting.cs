using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5136

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

public partial class SliderSetting : BetterSetting
{
    public TMP_InputField valueText; // 0xa8
    public Slider slider; // 0xb0
    [global::System.NonSerialized] public bool useWholeNumbers; // 0xb8
    // RVA: 0x377490 VA: 0x180377490 Slot: 4
    public override void SetSetting(Action<string, object, CFSettings> saveAction, string settingName, object currentValue, Settings settings, CFSettings cfSettings)
    {
        object obj5;
        float num2 = default;
        float num3 = default;
        base.SetSetting(saveAction, settingName, currentValue, settings, cfSettings);
        bool flag1 = ConfigSettingsUtility.GetSliderWholeNumbers(settingName);
        this.useWholeNumbers = flag1;
        if (this.slider == null)
        {
            obj5 = this.slider;
        }
        else
        {
            this.slider.wholeNumbers = flag1;
            bool flag2 = this.useWholeNumbers;
            int num4 = ((0 < unchecked((byte)((flag2 ? 1 : 0)))) ? -1 : 0) + 3;
            if (this.valueText == null)
            {
                var obj6 = unchecked((byte)(-(flag2 ? 1 : 0)));
                obj5 = this.valueText;
            }
            else
            {
                this.valueText.contentType = (TMP_InputField.ContentType)(num4);
                ConfigSettingsUtility.GetSliderRange(settingName, out num2, out num3);
                if (this.slider == null)
                {
                    obj5 = this.slider;
                }
                else
                {
                    this.slider.minValue = num2;
                    if (this.slider == null)
                    {
                        obj5 = this.slider;
                    }
                    else
                    {
                        this.slider.maxValue = num3;
                        this.ShowValue();
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3777E0 VA: 0x1803777E0
    public void UpdateValueSlider()
    {
        unsafe
        {
            object obj3;
            if (this.slider == null)
            {
                obj3 = this.slider;
            }
            else
            {
                float real1 = this.slider.value;
                object obj4 = (object)(real1);
                this._settingValue = obj4;
                if (this._settingValue == null)
                {
                    obj3 = this._settingValue;
                }
                else
                {
                    TMP_InputField tmpInputField1 = this.valueText;
                    string text1 = this._settingValue.ToString();
                    if (tmpInputField1 != null)
                    {
                        tmpInputField1.text = text1;
                        this.ShowValue();
                        if (this.saveAction == null)
                        {
                            Action<string, object, CFSettings> action31 = this.saveAction;
                        }
                        else
                        {
                            IntPtr num1 = default;
                            this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3776B0 VA: 0x1803776B0
    public void UpdateValueInputField()
    {
        unsafe
        {
            if (this.valueText == null)
            {
                TMP_InputField tmpInputField1 = this.valueText;
            }
            else
            {
                float real1 = float.Parse(this.valueText.text);
                if (this.slider == null)
                {
                    Slider slider1 = this.slider;
                }
                else
                {
                    float real2 = (this.slider.minValue > real1) == true ? this.slider.minValue : (real1 > this.slider.maxValue) == true ? this.slider.maxValue : real1;
                    object obj5 = (object)(real2);
                    this._settingValue = obj5;
                    object obj6 = this._settingValue;
                    if (obj6 != null)
                    {
                        if (!(obj6 is float))
                        {
                            throw new InvalidCastException();
                        }
                        Slider slider2 = this.slider;
                        float obj8 = (float)obj6;
                        if (slider2 != null)
                        {
                            slider2.value = obj8;
                            this.ShowValue();
                            if (this.saveAction == null)
                            {
                                Action<string, object, CFSettings> action31 = this.saveAction;
                            }
                            else
                            {
                                IntPtr num1 = default;
                                this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3771F0 VA: 0x1803771F0 Slot: 5
    public override void ControllerInputDir(int dir, float multiplier)
    {
        unsafe
        {
            float real6;
            object obj13;
            GameObject gameObject1 = this.disabledOverlay;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameObject1 == null))
            {
                goto L_18037742d;
            }
            L_180377273:
            if (!(this.useWholeNumbers))
            {
                goto L_18037742f;
            }
            float real1 = 1.0f;
            L_1803772d1:
            if (this.slider != null)
            {
                goto L_180377431;
            }
            var obj10 = this.slider;
            L_18037742c:
            throw new NullReferenceException();
            L_180377431:
            float real2 = real1;
            L_1803772e1:
            Slider slider1 = this.slider;
            float real3 = this.slider.value;
            if (this.slider == null)
            {
                throw new NullReferenceException();
            }
            float real4 = (float)(dir) * real2 + real3;
            float real5;
            if ((this.slider.minValue > real4) == true)
            {
                real5 = this.slider.minValue;
            }
            else if ((real4 > this.slider.maxValue) == false)
            {
                real6 = this.slider.maxValue;
                real5 = real4;
            }
            else
            {
                real6 = this.slider.maxValue;
                real5 = this.slider.maxValue;
            }
            slider1.value = real5;
            if (this.slider == null)
            {
                obj13 = this.slider;
            }
            else
            {
                float real7 = this.slider.value;
                object obj14 = (object)(real7);
                this._settingValue = obj14;
                if (this._settingValue == null)
                {
                    obj13 = this._settingValue;
                }
                else
                {
                    TMP_InputField tmpInputField1 = this.valueText;
                    string text1 = this._settingValue.ToString();
                    if (tmpInputField1 != null)
                    {
                        tmpInputField1.text = text1;
                        this.ShowValue();
                        if (this.saveAction == null)
                        {
                            Action<string, object, CFSettings> action31 = this.saveAction;
                        }
                        else
                        {
                            IntPtr num1 = default;
                            this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
            goto L_180377430;
            L_18037742f:
            float real9 = ConfigSettingsUtility.GetSliderIncrement(this._settingName);
            if (!(float.IsNaN(real9)))
            {
                if (real9 == -1.0f || float.IsNaN(real9))
                {
                    if (this.slider == null)
                    {
                        throw new NullReferenceException();
                    }
                    real2 = (this.slider.maxValue - this.slider.minValue) / 100.0f * multiplier;
                    goto L_1803772e1;
                }
            }
            real1 = real9 * multiplier;
            goto L_1803772d1;
            L_180377430:
            goto L_18037742e;
            L_18037742d:
            if (this.disabledOverlay == null)
            {
                throw new NullReferenceException();
            }
            if (this.disabledOverlay.activeSelf)
            {
                return;
            }
            goto L_180377273;
            L_18037742e: ;
        }
    }
    // RVA: 0x377440 VA: 0x180377440
    public float GetValue()
    {
        unsafe
        {
            object obj1 = this._settingValue;
            if (obj1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(obj1 is float))
            {
                throw new InvalidCastException();
            }
            float obj2 = (float)obj1;
            return obj2;
        }
    }
    // RVA: 0x377590 VA: 0x180377590 Slot: 7
    public override void ShowValue()
    {
        if (!(this._settingValue is float v)) return;
        this.valueText.SetTextWithoutNotify(string.Format(this.useWholeNumbers ? "{0:N0}" : "{0:F2}", v));
        this.slider.SetValueWithoutNotify(v);
    }
    // RVA: 0x363F50 VA: 0x180363F50
    public SliderSetting() : base()
    {
    }
}
