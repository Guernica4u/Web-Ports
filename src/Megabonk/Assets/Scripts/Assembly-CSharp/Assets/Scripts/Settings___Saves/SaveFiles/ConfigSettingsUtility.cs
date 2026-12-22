using UnityEngine.Audio;
using UnityEngine.Localization.Components;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5474

using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Rewired;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{

    public static partial class ConfigSettingsUtility
    {
        // RVA: 0x3DA0A0 VA: 0x1803DA0A0
        public static SettingType GetSettingType(FieldInfo field)
        {
            switch (field.Name)
            {
                case "resolution": return SettingType.Resolution;
                case "language": return SettingType.Language;
                case "controller": return SettingType.ControllerDisplay;
            }
            Type t = field.FieldType;
            if (t == typeof(int[])) return SettingType.Control;
            if (t == typeof(bool) || t == typeof(int)) return SettingType.Enum;
            return t == typeof(float) ? SettingType.Slider : SettingType.ControlNew;
        }
        // RVA: 0x3D9090 VA: 0x1803D9090
        public static string CheckSettingName(string settingName)
        {
            if (settingName != "controller_sensitivity")
            {
                if (settingName == "pause_on_controller_disconnect")
                {
                    return settingName;
                }
                if (settingName != null)
                {
                    string text1 = settingName.Replace("controller_", "");
                    if (text1 != null)
                    {
                        return text1.Replace("keyboard_", ""); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
            return settingName;
        }
        // RVA: 0x3D9E00 VA: 0x1803D9E00
        public static string GetSettingDescription(string settingName)
        {
            if (settingName != null)
            {
                char character1 = settingName[0];
                RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                char character2 = char.ToUpper(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character1)))))));
                char character3 = character2;
                string text1 = (string)((character3).ToString());
                string text2 = settingName.Replace("_", " ");
                if (text2 != null)
                {
                    string text3 = text2.Substring(1);
                    string text4 = string.Concat(text1, text3);
                    string text5 = string.Concat("Configure ", text4);
                    return text5;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DA320 VA: 0x1803DA320
        public static string[] GetSettingValues(string settingName)
        {
            unsafe
            {
                RuntimeTypeHandle runtimeTypeHandle1;
                uint num1 = _PrivateImplementationDetails_.ComputeStringHash(settingName);
                if (unchecked((uint)(unchecked((int)(num1)))) <= 2400797266)
                {
                    object obj2;
                    if (!(unchecked((uint)(unchecked((int)(num1)))) <= 1516116007))
                    {
                        runtimeTypeHandle1 = unchecked((uint)(unchecked((int)(num1)))) <= 1755353376 ? unchecked((int)(num1)) != 1562258959 ? unchecked((int)(num1)) != 1755353376 ? typeof(BoolSetting).TypeHandle : !(settingName == "shadow_resolution") ? typeof(BoolSetting).TypeHandle : typeof(ShadowResolution).TypeHandle : !(settingName == "enemy_targeting_mode") ? typeof(BoolSetting).TypeHandle : typeof(EEnemyTargetingMode).TypeHandle : unchecked((int)(num1)) != -2088274174 ? unchecked((int)(num1)) != -1894170030 ? typeof(BoolSetting).TypeHandle : !(settingName == "fullscreen_mode") ? typeof(BoolSetting).TypeHandle : typeof(FullScreenMode).TypeHandle : !(settingName == "texture_quality") ? typeof(BoolSetting).TypeHandle : typeof(TextureQuality).TypeHandle;
                    }
                    else if (unchecked((uint)(unchecked((int)(num1)))) <= 241741775)
                    {
                        if (unchecked((int)(num1)) == 116977766)
                        {
                            runtimeTypeHandle1 = !(settingName == "vsync") ? typeof(BoolSetting).TypeHandle : typeof(VSync).TypeHandle;
                        }
                        else if (unchecked((int)(num1)) != 241741775)
                        {
                            runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                        }
                        else
                        {
                            obj2 = "hp_bar_color";
                            runtimeTypeHandle1 = !((bool)(string.Equals(settingName, obj2))) ? typeof(BoolSetting).TypeHandle : typeof(EHpBarColor).TypeHandle;
                        }
                    }
                    else if (unchecked((int)(num1)) != 488725647)
                    {
                        if (unchecked((int)(num1)) != 1516116007)
                        {
                            runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                        }
                        else
                        {
                            obj2 = "warning_color";
                            runtimeTypeHandle1 = !((bool)(string.Equals(settingName, obj2))) ? typeof(BoolSetting).TypeHandle : typeof(EHpBarColor).TypeHandle;
                        }
                    }
                    else
                    {
                        if (settingName != "resolution")
                        {
                            runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                        }
                        else
                        {
                            return ConfigSettingsUtility.GetResolutionNames(); /* tail */
                        }
                    }
                }
                else if (!(unchecked((uint)(unchecked((int)(num1)))) <= 3119462523))
                {
                    runtimeTypeHandle1 = unchecked((uint)(unchecked((int)(num1)))) <= 3582686958 ? unchecked((int)(num1)) != -900185401 ? unchecked((int)(num1)) != -712280338 ? typeof(BoolSetting).TypeHandle : !(settingName == "anti_aliasing") ? typeof(BoolSetting).TypeHandle : typeof(AntiAliasing).TypeHandle : !(settingName == "shadow_quality") ? typeof(BoolSetting).TypeHandle : typeof(ShadowQuality).TypeHandle : unchecked((int)(num1)) != -556817661 ? unchecked((int)(num1)) != -454123812 ? typeof(BoolSetting).TypeHandle : !(settingName == "bloom") ? typeof(BoolSetting).TypeHandle : typeof(Bloom).TypeHandle : !(settingName == "grass_quality") ? typeof(BoolSetting).TypeHandle : typeof(GrassQuality).TypeHandle;
                }
                else if (unchecked((uint)(unchecked((int)(num1)))) <= 2942216506)
                {
                    if (unchecked((int)(num1)) != -1755305175)
                    {
                        runtimeTypeHandle1 = unchecked((int)(num1)) != -1352750790 ? typeof(BoolSetting).TypeHandle : !(settingName == "controller_type") ? typeof(BoolSetting).TypeHandle : typeof(EControllerType).TypeHandle;
                    }
                    else if (!(settingName == "target_monitor"))
                    {
                        runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                    }
                    else
                    {
                        return ConfigSettingsUtility.GetMonitorNames(); /* tail */
                    }
                }
                else if (unchecked((int)(num1)) != -1268437887)
                {
                    if (unchecked((int)(num1)) != -1175504773)
                    {
                        runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                    }
                    else if (!(settingName == "language"))
                    {
                        runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                    }
                    else
                    {
                        ILocalesProvider localesProvider1 = LocalizationSettings.AvailableLocales;
                        if (localesProvider1 != null)
                        {
                            goto L_1803da92d;
                        }
                        L_1803da92c:
                        throw new NullReferenceException();
                        L_1803da92d:
                        Type type1 = localesProvider1.GetType();
                        ILocalesProvider localesProvider2 = localesProvider1;
                        ILocalesProvider localesProvider3 = localesProvider2;
                        List<UnityEngine.Localization.Locale> obj20 = localesProvider3.Locales;
                        if (obj20 == null)
                        {
                            throw new NullReferenceException();
                        }
                        string[] textArray1 = new string[global::WebPort.Raw.L(obj20)._size];
                        int num9 = 0;
                        string[] textArray2 = textArray1;
                        var obj23 = obj20;
                        while (true)
                        {
                            int num10 = global::WebPort.Raw.L(obj20)._size;
                            if (num9 >= num10)
                            {
                                break;
                            }
                            Locale locale1 = obj23[num9];
                            if (locale1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (textArray2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (unchecked((uint)(num9)) >= unchecked((uint)(textArray2.Length)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            string text1 = locale1.Identifier.Code;
                            textArray2[unchecked((long)(int)(num9))] = text1;
                            num9 += 1;
                        }
                        return textArray2;
                    }
                }
                else if (!(settingName == "controller"))
                {
                    runtimeTypeHandle1 = typeof(BoolSetting).TypeHandle;
                }
                else
                {
                    return ConfigSettingsUtility.GetControllers(); /* tail */
                }
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type3 = Type.GetTypeFromHandle(runtimeTypeHandle1);
                RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                return Enum.GetNames(type3); /* tail */
                L_1803da926:
                throw new IndexOutOfRangeException();
            }
        }
        // RVA: 0x3DAE40 VA: 0x1803DAE40
        public static bool GetSliderWholeNumbers(string settingName)
        {
            if (settingName == "fov")
            {
                return true;
            }
            if (settingName == "fps_limit")
            {
                return true;
            }
            if (settingName == "input_delay")
            {
                return true;
            }
            if (settingName == "max_splits")
            {
                return true;
            }
            if (settingName == "num_tomes")
            {
                return true;
            }
            bool flag6 = settingName == "auto_select_after_level";
            return flag6;
        }
        // RVA: 0x3DA9C0 VA: 0x1803DA9C0
        public static void GetSliderRange(string settingName, out float min, out float max)
        {
            min = 0.0f;
            max = 10.0f;
            uint num1 = _PrivateImplementationDetails_.ComputeStringHash(settingName);
            if (!(unchecked((uint)(unchecked((int)(num1)))) <= 2931535181))
            {
                goto L_1803dae26;
            }
            if (!(unchecked((uint)(unchecked((int)(num1)))) <= 1894656452))
            {
                goto L_1803dae28;
            }
            if (!(unchecked((uint)(unchecked((int)(num1)))) <= 1547907707))
            {
                goto L_1803dae2a;
            }
            if (unchecked((int)(num1)) == 164617456)
            {
                goto L_1803dae2c;
            }
            if (unchecked((int)(num1)) != 1547907707)
            {
                goto L_1803dae2e;
            }
            if (settingName == "ui")
            {
                goto L_1803dae2f;
            }
            goto L_1803dae30;
            L_1803dae2f:
            L_1803dae25:
            max = 1.0f;
            L_1803dae30:
            L_1803dae2e:
            return;
            L_1803dae2c:
            object obj5 = "difficulty";
            L_1803dada0:
            if ((bool)(string.Equals(settingName, obj5)))
            {
                goto L_1803dae25;
            }
            return;
            goto L_1803dae2b;
            L_1803dae2a:
            if (unchecked((int)(num1)) != 1551578485)
            {
                if (unchecked((int)(num1)) != 1762831070)
                {
                    if (unchecked((int)(num1)) != 1894656452)
                    {
                        return;
                    }
                    if (settingName != "fps_limit")
                    {
                        return;
                    }
                    min = 30.0f;
                    max = 300.0f;
                    return;
                }
                obj5 = "xp_and_gold";
                goto L_1803dada0;
            }
            if (settingName != "particle_opacity")
            {
                return;
            }
            min = 0.0f;
            goto L_1803dae25;
            L_1803dae2b:
            goto L_1803dae29;
            L_1803dae28:
            if (unchecked((uint)(unchecked((int)(num1)))) <= 2563466029)
            {
                if (unchecked((int)(num1)) != 1924803052)
                {
                    if (unchecked((int)(num1)) != -1731501267)
                    {
                        return;
                    }
                    if (settingName != "crosshair_size")
                    {
                        return;
                    }
                    min = 0.25f;
                    max = 2.0f;
                    return;
                }
                obj5 = "controller_vibration";
                goto L_1803dada0;
            }
            if (unchecked((int)(num1)) != -1617145900)
            {
                if (unchecked((int)(num1)) != -1559170759)
                {
                    if (unchecked((int)(num1)) != -1363432115)
                    {
                        return;
                    }
                    obj5 = "ambience";
                    goto L_1803dada0;
                }
                obj5 = "random_enemy_targeting";
                goto L_1803dada0;
            }
            obj5 = "music";
            goto L_1803dada0;
            L_1803dae29:
            goto L_1803dae27;
            L_1803dae26:
            if (unchecked((uint)(unchecked((int)(num1)))) <= 3278063179)
            {
                if (unchecked((uint)(unchecked((int)(num1)))) <= 2996456135)
                {
                    if (unchecked((int)(num1)) != -1326216740)
                    {
                        if (unchecked((int)(num1)) != -1298511161)
                        {
                            return;
                        }
                        obj5 = "crosshair_height";
                        goto L_1803dada0;
                    }
                    if (settingName != "fov")
                    {
                        return;
                    }
                    min = 60.0f;
                    max = 140.0f;
                    return;
                }
                if (unchecked((int)(num1)) != -1216161941)
                {
                    if (unchecked((int)(num1)) != -1147514474)
                    {
                        if (unchecked((int)(num1)) != -1016904117)
                        {
                            return;
                        }
                        if (settingName != "auto_select_after_level")
                        {
                            return;
                        }
                        min = 10.0f;
                        max = 600.0f;
                        return;
                    }
                    obj5 = "master_volume";
                    goto L_1803dada0;
                }
                if (settingName != "input_delay")
                {
                    return;
                }
                max = 6.0f;
                return;
            }
            if (unchecked((uint)(unchecked((int)(num1)))) <= 3421771688)
            {
                if (unchecked((int)(num1)) != -995097993)
                {
                    if (unchecked((int)(num1)) != -873195608)
                    {
                        return;
                    }
                    obj5 = "crosshair_alpha";
                    goto L_1803dada0;
                }
                obj5 = "look_smoothing";
                goto L_1803dada0;
            }
            if (unchecked((int)(num1)) != -457326128)
            {
                if (unchecked((int)(num1)) != -213149828)
                {
                    if (unchecked((int)(num1)) != -200892793)
                    {
                        return;
                    }
                    obj5 = "game_sfx";
                    goto L_1803dada0;
                }
                if (settingName != "camera_distance")
                {
                    return;
                }
                min = 0.0f;
                max = 5.0f;
                return;
            }
            if (settingName != "minimap_size")
            {
                return;
            }
            min = 0.5f;
            max = 2.0f;
            return;
            L_1803dae27: ;
        }
        // RVA: 0x3D9C30 VA: 0x1803D9C30
        public static string[] GetResolutionNames()
        {
            var names = new List<string>();
            foreach (Resolution r in GetMyResolutions()) names.Add(string.Format("{0}x{1}", r.width, r.height));
            return names.ToArray();
        }
        // RVA: 0x3D9590 VA: 0x1803D9590
        public static string[] GetLanguageNames()
        {
            unsafe
            {
                ILocalesProvider localesProvider1 = LocalizationSettings.AvailableLocales;
                if (localesProvider1 != null)
                {
                    goto L_1803d96ef;
                }
                L_1803d96e8:
                throw new NullReferenceException();
                L_1803d96ef:
                Type type1 = localesProvider1.GetType();
                ILocalesProvider localesProvider2 = localesProvider1;
                ILocalesProvider localesProvider3 = localesProvider2;
                List<UnityEngine.Localization.Locale> obj18 = localesProvider3.Locales;
                if (obj18 == null)
                {
                    throw new NullReferenceException();
                }
                string[] textArray1 = new string[global::WebPort.Raw.L(obj18)._size];
                int num8 = 0;
                string[] textArray2 = textArray1;
                var obj21 = obj18;
                while (true)
                {
                    int num9 = global::WebPort.Raw.L(obj18)._size;
                    if (num8 >= num9)
                    {
                        break;
                    }
                    Locale locale1 = obj21[num8];
                    if (locale1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (textArray2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(num8)) >= unchecked((uint)(textArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    string text1 = locale1.Identifier.Code;
                    textArray2[unchecked((long)(int)(num8))] = text1;
                    num8 += 1;
                }
                return textArray2;
                L_1803d96ee:
                throw new IndexOutOfRangeException();
            }
        }
        // RVA: 0x3D9950 VA: 0x1803D9950
        public static Resolution[] GetMyResolutions()
        {
            var list = new List<Resolution>();
            foreach (Resolution r in Screen.resolutions)
            {
                bool dup = false;
                foreach (Resolution have in list) if (have.width == r.width && have.height == r.height) { dup = true; break; }
                if (!dup) list.Add(r);
            }
            return list.ToArray();
        }
        // RVA: 0x3D9170 VA: 0x1803D9170
        public static string[] GetControllers()
        {
            var list = new List<string> { "None" };
            if (ReInput.isReady)
                foreach (Joystick j in ReInput.controllers.Joysticks) list.Add(j.name);
            return list.ToArray();
        }
        // RVA: 0x3D9020 VA: 0x1803D9020
        public static bool AreResolutionSame(Resolution r1, Resolution r2) => r1.width == r2.width && r1.height == r2.height;
        // RVA: 0x3D9700 VA: 0x1803D9700
        public static string[] GetMonitorNames()
        {
            var displays = new List<DisplayInfo>();
            if (Application.platform != RuntimePlatform.WebGLPlayer) Screen.GetDisplayLayout(displays);
            var names = new List<string>();
            foreach (DisplayInfo d in displays) names.Add(d.name);
            if (names.Count == 0) names.Add("Browser");
            return names.ToArray();
        }
        // RVA: 0x3DB2A0 VA: 0x1803DB2A0
        public static string SettingNameToReadable(string s)
        {
            if (s != null)
            {
                char character1 = s[0];
                RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                char character2 = char.ToUpper(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character1)))))));
                char character3 = character2;
                string text1 = (string)((character3).ToString());
                string text2 = s.Replace("_", " ");
                if (text2 != null)
                {
                    string text3 = text2.Substring(1);
                    string text4 = string.Concat(text1, text3);
                    return text4;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DAF40 VA: 0x1803DAF40
        public static string SettingNameToReadable(string s, CFSettings cfSettings)
        {
            unsafe
            {
                object obj16;
                object obj17;
                string text6;
                if (s != "controller_sensitivity")
                {
                    goto L_1803db1fd;
                }
                string text1 = s;
                L_1803db0b3:
                if (cfSettings != null)
                {
                    goto L_1803db1ff;
                }
                L_1803db1fc:
                if (text1 != null)
                {
                    char character1 = text1[0];
                    RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                    char character2 = char.ToUpper(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character1)))))));
                    char character3 = character2;
                    string text2 = (string)((character3).ToString());
                    string text3 = text1.Replace("_", " ");
                    if (text3 != null)
                    {
                        string text4 = text3.Substring(1);
                        string text5 = string.Concat(text2, text4);
                        return text5;
                    }
                }
                goto L_1803db200;
                L_1803db1ff:
                Type type1 = cfSettings.GetType();
                if (!(unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(CFGameSettings))))))))
                {
                    goto L_1803db201;
                }
                object obj12 = global::WebPort.Raw.Depth(typeof(CFGameSettings));
                L_1803db117:
                if (!(unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(CFVideoSettings))))))))
                {
                    goto L_1803db203;
                }
                object obj13 = global::WebPort.Raw.Depth(typeof(CFVideoSettings));
                L_1803db14e:
                if (!(unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(CFControlSettings))))))))
                {
                    goto L_1803db205;
                }
                object obj14 = global::WebPort.Raw.Depth(typeof(CFControlSettings));
                L_1803db188:
                if (!(unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(CFAudioSettings))))))))
                {
                    goto L_1803db207;
                }
                object obj15 = global::WebPort.Raw.Depth(typeof(CFAudioSettings));
                L_1803db1c2:
                if (unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(CFVisualsSettings)))))))
                {
                    obj16 = global::WebPort.Raw.Depth(typeof(CFVisualsSettings));
                    goto L_1803db1fc;
                }
                System.Type num1 = global::WebPort.Raw.HierAt(type1, typeof(CFVisualsSettings));
                if (num1 != typeof(CFVisualsSettings))
                {
                    obj16 = type1;
                    int num2 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(CFVisualsSettings))));
                    goto L_1803db1fc;
                }
                obj17 = type1;
                text6 = "SettingsVisuals";
                goto L_1803db208;
                L_1803db207:
                System.Type num3 = global::WebPort.Raw.HierAt(type1, typeof(CFAudioSettings));
                if (num3 != typeof(CFAudioSettings))
                {
                    obj15 = type1;
                    int num4 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(CFAudioSettings))));
                    goto L_1803db1c2;
                }
                obj17 = type1;
                text6 = "SettingsAudio";
                L_1803db208:
                goto L_1803db206;
                L_1803db205:
                System.Type num5 = global::WebPort.Raw.HierAt(type1, typeof(CFControlSettings));
                if (num5 != typeof(CFControlSettings))
                {
                    obj14 = type1;
                    int num6 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(CFControlSettings))));
                    goto L_1803db188;
                }
                obj17 = type1;
                text6 = "SettingsControls";
                L_1803db206:
                goto L_1803db204;
                L_1803db203:
                System.Type num7 = global::WebPort.Raw.HierAt(type1, typeof(CFVideoSettings));
                if (num7 != typeof(CFVideoSettings))
                {
                    obj13 = type1;
                    int num8 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(CFVideoSettings))));
                    goto L_1803db14e;
                }
                obj17 = type1;
                text6 = "SettingsVideo";
                L_1803db204:
                goto L_1803db202;
                L_1803db201:
                System.Type num9 = global::WebPort.Raw.HierAt(type1, typeof(CFGameSettings));
                if (num9 != typeof(CFGameSettings))
                {
                    obj12 = cfSettings.GetType();
                    int num10 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(CFGameSettings))));
                    goto L_1803db117;
                }
                text6 = "SettingsGame";
                L_1803db202:
                LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference(text6, text1);
                if (localizedString1 != null)
                {
                    string text7 = localizedString1.GetLocalizedString();
                    return text7;
                }
                L_1803db200:
                throw new NullReferenceException();
                L_1803db1fd:
                if (s == "pause_on_controller_disconnect")
                {
                    text1 = s;
                    goto L_1803db0b3;
                }
                if (s != null)
                {
                    string text8 = s.Replace("controller_", "");
                    if (text8 != null)
                    {
                        string text9 = text8.Replace("keyboard_", "");
                        text1 = text9;
                        goto L_1803db0b3;
                    }
                }
                L_1803db1fe:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3D9F00 VA: 0x1803D9F00
        public static string GetSettingEnumLocalized(string settingEnumValue)
        {
            if (LocalizationUtility.HasLocalizedString("SettingEnums", settingEnumValue))
                return LocalizationUtility.GetLocalizedString("SettingEnums", settingEnumValue);
            string lang = LocalizationUtility.GetLanguageName(settingEnumValue);
            return string.IsNullOrEmpty(lang) ? settingEnumValue : lang;
        }
        // RVA: 0x3DA940 VA: 0x1803DA940
        public static float GetSliderIncrement(string settingName)
        {
            if (settingName != "sensitivity")
            {
                if (settingName == "controller_sensitivity")
                {
                    return 0.01f;
                }
                return -1.0f;
            }
            return 0.01f;
        }
    }
}
