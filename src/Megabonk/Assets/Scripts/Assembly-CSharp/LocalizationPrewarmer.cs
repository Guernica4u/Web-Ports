using System.Collections;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4845

using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

using static __SharedBodyStubs;

public partial class LocalizationPrewarmer : MonoBehaviour
{
    public TMP_FontAsset mainFont; // 0x20
    public TMP_FontAsset notoDefault; // 0x28
    public TMP_FontAsset notoJp; // 0x30
    public TMP_FontAsset notoKo; // 0x38
    public TMP_FontAsset notoSc; // 0x40
    public TMP_FontAsset notoTc; // 0x48
    public TMP_FontAsset notoTh; // 0x50
    public List<string> tableNamesToPreload; // 0x58
    // RVA: 0x5095E0 VA: 0x1805095E0
    public void Start()
    {
    Locale locale1 = LocalizationSettings.SelectedLocale;
    TMP_FontAsset tmpFontAsset1 = this.GetFontAsset(locale1);
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (tmpFontAsset1 == null)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
        Debug.LogError("Font asset is null, can't prewarm...");
    }
    else
    {
        TMP_FontAsset tmpFontAsset2 = this.GetFontAsset(locale1);
        this.PrewarmFontAsset(tmpFontAsset2, locale1);
    }
    Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
    LocalizationSettings.SelectedLocaleChanged += action11; return;
    }
    // RVA: 0x508AF0 VA: 0x180508AF0
    public void OnDestroy()
    {
    Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
    LocalizationSettings.SelectedLocaleChanged -= action11; return;
    }
    // RVA: 0x508B60 VA: 0x180508B60
    public void OnLocaleChanged(Locale locale)
    {
    TMP_FontAsset tmpFontAsset1 = this.GetFontAsset(locale);
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if (tmpFontAsset1 == null)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
        Debug.LogError("Font asset is null, can't prewarm..."); return;
    }
    else
    {
        TMP_FontAsset tmpFontAsset2 = this.GetFontAsset(locale);
        this.PrewarmFontAsset(tmpFontAsset2, locale); return;
    }
    }
    // RVA: 0x508C40 VA: 0x180508C40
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
    // RVA: 0x509150 VA: 0x180509150
    public void SortFallbacks(TMP_FontAsset fontAsset)
    {
    List<TMP_FontAsset> list11 = new List<TMP_FontAsset>();
    if (list11 != null)
    {
        object[] objectArray1;
        TMP_FontAsset tmpFontAsset1;
        object obj8 = null;
        global::WebPort.Raw.L(list11)._version += 1;
        if (global::WebPort.Raw.L(list11)._items == null)
        {
            objectArray1 = global::WebPort.Raw.L(list11)._items;
            tmpFontAsset1 = this.notoDefault;
        }
        else
        {
            int num1 = global::WebPort.Raw.L(list11)._size;
            long num2 = unchecked((long)(int)(num1));
            if (!(unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length))))
            {
                goto L_1805095ca;
            }
            int num3 = unchecked((int)(unchecked((long)(int)(num1)))) + 0x1;
            global::WebPort.Raw.L(list11)._size = unchecked((int)(num2)) + 0x1;
            if (!(unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length))))
            {
                goto L_1805095cc;
            }
            object[] objectArray2 = global::WebPort.Raw.L(list11)._items;
            object obj12 = this.notoDefault;
            L_1805095c9:
            throw new IndexOutOfRangeException();
            L_1805095cc:
            global::WebPort.Raw.L(list11)._items[num2] = this.notoDefault;
            L_180509256:
            object obj13 = null;
            global::WebPort.Raw.L(list11)._version += 1;
            if (global::WebPort.Raw.L(list11)._items == null)
            {
                objectArray1 = global::WebPort.Raw.L(list11)._items;
                tmpFontAsset1 = this.notoJp;
            }
            else
            {
                int num4 = global::WebPort.Raw.L(list11)._size;
                long num5 = unchecked((long)(int)(num4));
                if (unchecked((uint)(unchecked((int)(num5)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                {
                    int num6 = unchecked((int)(unchecked((long)(int)(num4)))) + 0x1;
                    global::WebPort.Raw.L(list11)._size = unchecked((int)(num5)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num5)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        objectArray2 = global::WebPort.Raw.L(list11)._items;
                        obj12 = this.notoJp;
                        throw new IndexOutOfRangeException();
                    }
                    global::WebPort.Raw.L(list11)._items[num5] = this.notoJp;
                }
                else
                {
                    list11.Add(this.notoJp);
                }
                object obj14 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    objectArray1 = global::WebPort.Raw.L(list11)._items;
                    tmpFontAsset1 = this.notoKo;
                }
                else
                {
                    int num7 = global::WebPort.Raw.L(list11)._size;
                    long num8 = unchecked((long)(int)(num7));
                    if (unchecked((uint)(unchecked((int)(num8)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        int num9 = unchecked((int)(unchecked((long)(int)(num7)))) + 0x1;
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num8)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num8)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            objectArray2 = global::WebPort.Raw.L(list11)._items;
                            obj12 = this.notoKo;
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num8] = this.notoKo;
                    }
                    else
                    {
                        list11.Add(this.notoKo);
                    }
                    object obj15 = null;
                    global::WebPort.Raw.L(list11)._version += 1;
                    if (global::WebPort.Raw.L(list11)._items == null)
                    {
                        objectArray1 = global::WebPort.Raw.L(list11)._items;
                        tmpFontAsset1 = this.notoSc;
                    }
                    else
                    {
                        int num10 = global::WebPort.Raw.L(list11)._size;
                        long num11 = unchecked((long)(int)(num10));
                        if (unchecked((uint)(unchecked((int)(num11)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            int num12 = unchecked((int)(unchecked((long)(int)(num10)))) + 0x1;
                            global::WebPort.Raw.L(list11)._size = unchecked((int)(num11)) + 0x1;
                            if (unchecked((uint)(unchecked((int)(num11)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                            {
                                objectArray2 = global::WebPort.Raw.L(list11)._items;
                                obj12 = this.notoSc;
                                throw new IndexOutOfRangeException();
                            }
                            global::WebPort.Raw.L(list11)._items[num11] = this.notoSc;
                        }
                        else
                        {
                            list11.Add(this.notoSc);
                        }
                        object obj16 = null;
                        global::WebPort.Raw.L(list11)._version += 1;
                        if (global::WebPort.Raw.L(list11)._items == null)
                        {
                            objectArray1 = global::WebPort.Raw.L(list11)._items;
                            tmpFontAsset1 = this.notoTc;
                        }
                        else
                        {
                            int num13 = global::WebPort.Raw.L(list11)._size;
                            long num14 = unchecked((long)(int)(num13));
                            if (unchecked((uint)(unchecked((int)(num14)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                            {
                                int num15 = unchecked((int)(unchecked((long)(int)(num13)))) + 0x1;
                                global::WebPort.Raw.L(list11)._size = unchecked((int)(num14)) + 0x1;
                                if (unchecked((uint)(unchecked((int)(num14)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                                {
                                    objectArray2 = global::WebPort.Raw.L(list11)._items;
                                    obj12 = this.notoTc;
                                    throw new IndexOutOfRangeException();
                                }
                                global::WebPort.Raw.L(list11)._items[num14] = this.notoTc;
                            }
                            else
                            {
                                list11.Add(this.notoTc);
                            }
                            object obj17 = null;
                            global::WebPort.Raw.L(list11)._version += 1;
                            if (global::WebPort.Raw.L(list11)._items == null)
                            {
                                objectArray1 = global::WebPort.Raw.L(list11)._items;
                                tmpFontAsset1 = this.notoTh;
                            }
                            else
                            {
                                int num16 = global::WebPort.Raw.L(list11)._size;
                                long num17 = unchecked((long)(int)(num16));
                                if (unchecked((uint)(unchecked((int)(num17)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                                {
                                    int num18 = unchecked((int)(unchecked((long)(int)(num16)))) + 0x1;
                                    global::WebPort.Raw.L(list11)._size = unchecked((int)(num17)) + 0x1;
                                    if (unchecked((uint)(unchecked((int)(num17)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                                    {
                                        objectArray2 = global::WebPort.Raw.L(list11)._items;
                                        obj12 = this.notoTh;
                                        throw new IndexOutOfRangeException();
                                    }
                                    global::WebPort.Raw.L(list11)._items[num17] = this.notoTh;
                                }
                                else
                                {
                                    list11.Add(this.notoTh);
                                }
                                bool flag1 = list11.Remove(fontAsset);
                                list11.Insert(0, fontAsset);
                                TMP_FontAsset tmpFontAsset2 = this.mainFont;
                                List<TMP_FontAsset> list12 = new List<TMP_FontAsset>();
                                TMP_FontAsset tmpFontAsset3 = list11[0];
                                if (list12 != null)
                                {
                                    object obj21 = null;
                                    global::WebPort.Raw.L(list12)._version += 1;
                                    if (global::WebPort.Raw.L(list12)._items == null)
                                    {
                                        objectArray1 = global::WebPort.Raw.L(list12)._items;
                                    }
                                    else
                                    {
                                        int num19 = global::WebPort.Raw.L(list12)._size;
                                        long num20 = unchecked((long)(int)(num19));
                                        if (unchecked((uint)(unchecked((int)(num20)))) < unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                                        {
                                            int num21 = unchecked((int)(unchecked((long)(int)(num19)))) + 0x1;
                                            global::WebPort.Raw.L(list12)._size = unchecked((int)(num20)) + 0x1;
                                            if (unchecked((uint)(unchecked((int)(num20)))) >= unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                                            {
                                                objectArray2 = global::WebPort.Raw.L(list12)._items;
                                                throw new IndexOutOfRangeException();
                                            }
                                            global::WebPort.Raw.L(list12)._items[num20] = tmpFontAsset3;
                                        }
                                        else
                                        {
                                            list12.Add(tmpFontAsset3);
                                        }
                                        if (tmpFontAsset2 != null)
                                        {
                                            tmpFontAsset2.fallbackFontAssetTable = list12;
                                            int num22 = 0;
                                            while (true)
                                            {
                                                if (num22 >= global::WebPort.Raw.L(list11)._size)
                                                {
                                                    return;
                                                }
                                                int num23 = global::WebPort.Raw.L(list11)._size;
                                                if (num22 == num23 - 1)
                                                {
                                                    return;
                                                }
                                                TMP_FontAsset tmpFontAsset4 = list11[num22];
                                                List<TMP_FontAsset> list13 = new List<TMP_FontAsset>();
                                                TMP_FontAsset tmpFontAsset5 = list11[(num22 + 0x1)];
                                                if (list13 == null)
                                                {
                                                    break;
                                                }
                                                object obj25 = (global::WebPort.Raw.Add(list13, tmpFontAsset5));
                                                if (tmpFontAsset4 == null)
                                                {
                                                    break;
                                                }
                                                tmpFontAsset4.fallbackFontAssetTable = list13;
                                                num22 += 1;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            goto L_1805095cb;
            L_1805095ca:
            list11.Add(this.notoDefault);
            goto L_180509256;
            L_1805095cb: ;
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x508920 VA: 0x180508920
    public TMP_FontAsset GetFontAsset(Locale locale)
    {
    if (locale != null)
    {
        string text1 = locale.Identifier.Code;
        if (text1 != null)
        {
            string text2 = text1.ToLower();
            if (text2 != null)
            {
                if (text2.StartsWith("ja"))
                {
                    return this.notoJp;
                }
                if (text2.StartsWith("ko"))
                {
                    return this.notoKo;
                }
                if (text2.StartsWith("zh-hans"))
                {
                    return this.notoSc;
                }
                if (text2 == "zh-cn")
                {
                    return this.notoSc;
                }
                if (text2.StartsWith("zh-hant"))
                {
                    return this.notoTc;
                }
                if (text2 == "zh-tw")
                {
                    return this.notoTc;
                }
                if (text2 == "zh-hk")
                {
                    return this.notoTc;
                }
                if (text2.StartsWith("th"))
                {
                    return this.notoTh;
                }
                return this.notoDefault;
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x509710 VA: 0x180509710
    public LocalizationPrewarmer() : base()
    {
    List<string> list11 = new List<string>();
    this.tableNamesToPreload = list11;
    {} return;
    }
}
