// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5063

using Assets.Scripts.Saves___Serialization.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class GoldCounter : MonoBehaviour
{
    public TextMeshProUGUI t_silver; // 0x20
    // RVA: 0x566EB0 VA: 0x180566EB0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if ((SaveManager.__field_Instance).progression != null)
            {
                TextMeshProUGUI textMeshProUgui1 = this.t_silver;
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager2.progression == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = saveManager2.progression.silver;
                object obj7 = (object)(num1);
                string text1 = string.Format("<sprite name=silver> {0:N0}", obj7);
                if (textMeshProUgui1 == null)
                {
                    throw new NullReferenceException();
                }
                textMeshProUgui1.text = text1;
                if (this.t_silver == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = this.t_silver.transform;
                Vector3 vector31 = Vector3.one * 1.6f;
                float real1 = Vector3.one.y * 1.6f;
                float real2 = Vector3.one.z * 1.6f;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                float real5 = (Vector3.one * 1.6f).x;
                Vector3 vector32 = Vector3.one * 1.6f;
                transform1.localScale = new Vector3 { x = real5, y = real1, z = real2 };
            }
        }
        Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
        Action<int> action12 = new Action<int>(this.Refresh);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_SilverChanged = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_SilverChanged = null;
        }
    }
    // RVA: 0x566BF0 VA: 0x180566BF0
    public void OnDestroy()
    {
        Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
        Action<int> action12 = new Action<int>(this.Refresh);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<int> action13 = delegate1 as Action<int>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ProgressionSaveFile.A_SilverChanged = action13;
            Action<int> action14 = delegate1 as Action<int>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ProgressionSaveFile.A_SilverChanged = null;
        }
    }
    // RVA: 0x566D20 VA: 0x180566D20
    public void Refresh(int delta)
    {
        TextMeshProUGUI textMeshProUgui1 = this.t_silver;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.progression == null)
            {
                var obj5 = saveManager1.progression;
            }
            else
            {
                int num1 = saveManager1.progression.silver;
                object obj6 = (object)(num1);
                string text1 = string.Format("<sprite name=silver> {0:N0}", obj6);
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    if (this.t_silver == null)
                    {
                        var obj8 = this.t_silver;
                    }
                    else
                    {
                        Transform transform1 = this.t_silver.transform;
                        Vector3 vector31 = Vector3.one * 1.6f;
                        float real1 = Vector3.one.y * 1.6f;
                        float real2 = Vector3.one.z * 1.6f;
                        if (transform1 != null)
                        {
                            float real5 = (Vector3.one * 1.6f).x;
                            Vector3 vector32 = Vector3.one * 1.6f;
                            transform1.localScale = new Vector3 { x = real5, y = real1, z = real2 };
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5671D0 VA: 0x1805671D0
    public void Update()
    {
        TextMeshProUGUI textMeshProUgui1;
        if (this.t_silver == null)
        {
            textMeshProUgui1 = this.t_silver;
        }
        else
        {
            Transform transform1 = this.t_silver.transform;
            if (this.t_silver == null)
            {
                textMeshProUgui1 = this.t_silver;
            }
            else
            {
                Transform transform2 = this.t_silver.transform;
                if (transform2 != null)
                {
                    Vector3 vector31 = transform2.localScale;
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    Vector3 vector32 = Vector3.one;
                    float real4 = Vector3.one.y;
                    float real5 = Vector3.one.z;
                    float real6 = Time.deltaTime;
                    float real7 = (0f > real6 * 8.0f) == true ? 0f : ((real6 * 8.0f) > (1.0f)) == false ? real6 * 8.0f : 1.0f;
                    if (transform1 != null)
                    {
                        float real10 = (vector32.x - real3) * real7 + real3;
                        transform1.localScale = new Vector3 { x = real10, y = (real4 - real2) * real7 + real2, z = (real5 - real1) * real7 + real1 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GoldCounter() : base()
    {
        {} return;
    }
}
