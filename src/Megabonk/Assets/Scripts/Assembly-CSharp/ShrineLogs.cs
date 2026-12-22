// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5008

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ShrineLogs : MonoBehaviour
{
    public GameObject prefab; // 0x20
    public static List<StatModifier> backLog; // static @0x0
    public static List<StatModifier> shownLog; // static @0x8
    [global::System.NonSerialized] public bool isInitialized; // 0x28
    // RVA: 0x558990 VA: 0x180558990
    public void Start()
    {
        this.isInitialized = true;
        RuntimeHelpers.RunClassConstructor(typeof(ShrineLogs).TypeHandle);
        if (ShrineLogs.shownLog == null)
        {
            throw new NullReferenceException();
        }
        List<StatModifier>.Enumerator list11 = ShrineLogs.shownLog.GetEnumerator();
        List<StatModifier>.Enumerator list12 = list11;
        long num1 = 0;
        object obj6 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                this.AddLog(list12.Current, false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list12.Dispose();
    }
    // RVA: 0x5588A0 VA: 0x1805588A0
    public static void Reset()
    {
        List<StatModifier> list11 = new List<StatModifier>();
        RuntimeHelpers.RunClassConstructor(typeof(ShrineLogs).TypeHandle);
        ShrineLogs.backLog = list11;
        List<StatModifier> list12 = new List<StatModifier>();
        ShrineLogs.shownLog = list12;
    }
    // RVA: 0x5584D0 VA: 0x1805584D0
    public void AddLog(StatModifier statModifier, bool isNew = true)
    {
        object obj7;
        if (!(this.isInitialized))
        {
            RuntimeHelpers.RunClassConstructor(typeof(ShrineLogs).TypeHandle);
            if (ShrineLogs.shownLog == null)
            {
                obj7 = ShrineLogs.shownLog;
            }
            else
            {
                object obj8 = (global::WebPort.Raw.Add(ShrineLogs.shownLog, statModifier));
                return;
            }
        }
        else
        {
            if (isNew)
            {
                goto L_1805585d7;
            }
            L_1805585d6:
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            if (statModifier != null)
            {
                float real1 = statModifier.modification;
                float real2 = statModifier.modifyType == EStatModifyType.Multiplication ? 1.0f : 0f;
                string obj9;
                if ((real2 > real1) == false)
                {
                    obj9 = MyColorUtility.requirementCompletedColor;
                }
                else
                {
                    if (1 != 0)
                    {
                        string text1 = MyColorUtility.requirementCompletedColor;
                    }
                    else
                    {
                        string text2 = MyColorUtility.requirementCompletedColor;
                    }
                    obj9 = MyColorUtility.requirementMissingColor;
                }
                string[] textArray1 = new string[6];
                if (textArray1 != null)
                {
                    if (unchecked((uint)(textArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x0] = "<color=";
                    if (unchecked((uint)(textArray1.Length)) <= 1)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x1] = obj9;
                    if (unchecked((uint)(textArray1.Length)) <= 2)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x2] = ">";
                    string text3 = StatUtility.GetModificationString(statModifier, false);
                    if (unchecked((uint)(textArray1.Length)) <= 3)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x3] = text3;
                    if (unchecked((uint)(textArray1.Length)) <= 4)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x4] = "</color> ";
                    string text4 = EnumUtility.EnumToReadable(statModifier.stat);
                    if (unchecked((uint)(textArray1.Length)) <= 5)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x5] = text4;
                    string text5 = string.Concat(textArray1);
                    if (this.prefab == null)
                    {
                        obj7 = this.prefab;
                    }
                    else
                    {
                        GameObject gameObject1 = this.prefab;
                        Transform transform1 = this.prefab.transform;
                        if (transform1 != null)
                        {
                            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform2);
                            if (gameObject2 != null)
                            {
                                GameObject gameObject3 = gameObject2.gameObject;
                                if (gameObject3 != null)
                                {
                                    gameObject3.SetActive(true);
                                    ShrineLogEntry shrineLogEntry1 = gameObject2.GetComponent<ShrineLogEntry>();
                                    if (shrineLogEntry1 != null)
                                    {
                                        if (shrineLogEntry1.text == null)
                                        {
                                            obj7 = shrineLogEntry1.text;
                                        }
                                        else
                                        {
                                            shrineLogEntry1.text.text = text5;
                                            if (shrineLogEntry1.textSizer == null)
                                            {
                                                obj7 = shrineLogEntry1.textSizer;
                                            }
                                            else
                                            {
                                                shrineLogEntry1.textSizer.Refresh();
                                                if (shrineLogEntry1.textSizer == null)
                                                {
                                                    obj7 = shrineLogEntry1.textSizer;
                                                }
                                                else
                                                {
                                                    shrineLogEntry1.textSizer.Recalculate();
                                                    Transform transform3 = shrineLogEntry1.transform;
                                                    UiUtility.RebuildUi(transform3);
                                                    Transform transform4 = this.transform;
                                                    UiUtility.RebuildUi(transform4);
                                                    return;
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
            goto L_1805585d8;
            L_1805585d7:
            RuntimeHelpers.RunClassConstructor(typeof(ShrineLogs).TypeHandle);
            if (ShrineLogs.shownLog == null)
            {
                obj7 = ShrineLogs.shownLog;
            }
            else
            {
                object obj24 = (global::WebPort.Raw.Add(ShrineLogs.shownLog, statModifier));
                goto L_1805585d6;
            }
            L_1805585d8: ;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShrineLogs() : base()
    {
        {} return;
    }
    // RVA: 0x558AD0 VA: 0x180558AD0
    static ShrineLogs()
    {
        List<StatModifier> list11 = new List<StatModifier>();
        ShrineLogs.backLog = list11;
        List<StatModifier> list12 = new List<StatModifier>();
        ShrineLogs.shownLog = list12;
    }
}
