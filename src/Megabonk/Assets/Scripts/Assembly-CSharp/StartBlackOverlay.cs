// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5018

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class StartBlackOverlay : MonoBehaviour
{
    public RawImage overlay; // 0x20
    [global::System.NonSerialized] public bool hasSubscribed; // 0x28
    // RVA: 0x55AE40 VA: 0x18055AE40
    public void Awake()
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
            if (saveManager2.config == null)
            {
                var obj5 = saveManager2.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    if (saveManager2.config.cfGameSettings.super_quick_resets != 1)
                    {
                        return;
                    }
                    GameObject gameObject1 = this.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false);
                        if (this.overlay == null)
                        {
                            var obj8 = this.overlay;
                        }
                        else
                        {
                            this.overlay.enabled = false;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x55B120 VA: 0x18055B120
    public void Start()
    {
        if (!MapGenerationController.isGenerating)
        {
            return;
        }
        if (this.overlay == null)
        {
            throw new NullReferenceException();
        }
        this.overlay.enabled = true;
        this.hasSubscribed = true;
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnGenerationComplete);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
    }
    // RVA: 0x55B0E0 VA: 0x18055B0E0
    public void OnGenerationComplete()
    {
        this.Invoke("HideBlackScreen", 0f); return;
    }
    // RVA: 0x5564B0 VA: 0x1805564B0
    public void HideBlackScreen()
    {
        if (this.overlay == null)
        {
            throw new NullReferenceException();
        }
        this.overlay.enabled = false; return;
    }
    // RVA: 0x55AFB0 VA: 0x18055AFB0
    public void OnDestroy()
    {
        if (!this.hasSubscribed)
        {
            return;
        }
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnGenerationComplete);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public StartBlackOverlay() : base()
    {
        {} return;
    }
}
