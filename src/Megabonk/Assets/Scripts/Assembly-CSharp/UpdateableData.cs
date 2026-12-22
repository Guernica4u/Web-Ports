// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4870

using System;
using System.Threading;
using UnityEngine;

public partial class UpdateableData : ScriptableObject
{
    [global::System.NonSerialized] public Action __field_OnValuesUpdate; // 0x18
    public bool autoUpdate; // 0x20
    public event Action OnValuesUpdate
    {
        // RVA: 0x514250 VA: 0x180514250
        add
        {
            Action action1 = this.__field_OnValuesUpdate;
            while (true)
            {
                Action action2;
                Delegate delegate1 = Delegate.Combine(action1, value);
                if (delegate1 == null)
                {
                    action2 = null;
                }
                else
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        break;
                    }
                    action2 = action;
                }
                Action action3 = Interlocked.CompareExchange(ref this.__field_OnValuesUpdate, action2, action1);
                if (action3 == action1)
                {
                    return;
                }
                action1 = action3;
            }
            throw new InvalidCastException();
        }
        // RVA: 0x5142F0 VA: 0x1805142F0
        remove
        {
            Action action1 = this.__field_OnValuesUpdate;
            while (true)
            {
                Action action2;
                Delegate delegate1 = Delegate.Remove(action1, value);
                if (delegate1 == null)
                {
                    action2 = null;
                }
                else
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        break;
                    }
                    action2 = action;
                }
                Action action3 = Interlocked.CompareExchange(ref this.__field_OnValuesUpdate, action2, action1);
                if (action3 == action1)
                {
                    return;
                }
                action1 = action3;
            }
            throw new InvalidCastException();
        }
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public UpdateableData() : base()
    {
    }
}
