using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5122

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ResolutionListener : MonoBehaviour
{
    [global::System.NonSerialized] public float timeout; // 0x20
    public TextMeshProUGUI timerText; // 0x28
    [global::System.NonSerialized] public Action<int> revertAction; // 0x30
    [global::System.NonSerialized] public Action<int> acceptAction; // 0x38
    [global::System.NonSerialized] public int oldValue; // 0x40
    [global::System.NonSerialized] public int newValue; // 0x44
    public GameObject content; // 0x48
    public static ResolutionListener Instance; // static @0x0
    // RVA: 0x371750 VA: 0x180371750
    public void Awake()
    {
        ResolutionListener resolutionListener1 = ResolutionListener.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (resolutionListener1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            ResolutionListener.Instance = this;
            return;
        }
    }
    // RVA: 0x371850 VA: 0x180371850
    public void NewResolution(int newResolution, int oldResolution, Action<int> revert, Action<int> accept)
    {
        if (this.content != null)
        {
            if (this.content.activeInHierarchy)
            {
                return;
            }
            if (this.content != null)
            {
                this.content.SetActive(true);
                this.revertAction = revert;
                this.acceptAction = accept;
                this.oldValue = oldResolution;
                this.newValue = newResolution;
                this.timeout = 15.0f;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3719C0 VA: 0x1803719C0
    public void Update()
    {
        if (!this.content.activeInHierarchy) return;
        this.timeout -= Time.deltaTime;
        this.timerText.text = string.Format("{0:D2}", (int)Math.Floor(Math.Max(0f, this.timeout)));
        if (this.timeout > 0f) return;
        this.revertAction?.Invoke(this.oldValue);
        this.content.SetActive(false);
        if (SaveManager.__field_Instance != null) SaveManager.__field_Instance.SaveConfig();
    }
    // RVA: 0x3718D0 VA: 0x1803718D0
    public void Response(bool r)
    {
        unsafe
        {
            if (!(r))
            {
                goto L_180371920;
            }
            if (this.acceptAction != null)
            {
                goto L_180371922;
            }
            Action<int> action11 = this.acceptAction;
            goto L_180371923;
            L_180371922:
            int num1 = this.newValue;
            Action<int> action12 = this.acceptAction;
            int num2 = num1;
            L_18037191f:
            action12.Invoke(num2);
            L_180371923:
            if (this.content == null)
            {
                var obj6 = this.content;
            }
            else
            {
                this.content.SetActive(false);
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    saveManager1.SaveConfig(); return;
                }
            }
            throw new NullReferenceException();
            L_180371920:
            if (this.revertAction == null)
            {
                var obj8 = this.revertAction;
            }
            else
            {
                int num3 = this.oldValue;
                action12 = this.revertAction;
                num2 = num3;
                goto L_18037191f;
            }
            L_180371921:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x371830 VA: 0x180371830
    public bool IsActive()
    {
        if (this.content == null)
        {
            throw new NullReferenceException();
        }
        return this.content.activeInHierarchy; /* tail */
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ResolutionListener() : base()
    {
        {} return;
    }
}
