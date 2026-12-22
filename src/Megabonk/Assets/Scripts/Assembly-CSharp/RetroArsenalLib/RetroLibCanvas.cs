using System.Collections;
using System.Collections.Generic;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5799

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

namespace RetroArsenalLib
{

    public partial class RetroLibCanvas : MonoBehaviour
    {
        public static RetroLibCanvas GlobalAccess; // static @0x0
        public bool MouseOverButton; // 0x20
        public Text PENameText; // 0x28
        public Text ToolTipText; // 0x30
        [global::System.NonSerialized] public RaycastHit rayHit; // 0x38
        // RVA: 0x4B9DC0 VA: 0x1804B9DC0
        public void Awake()
        {
            RetroLibCanvas.GlobalAccess = this;
        }
        // RVA: 0x4BA1E0 VA: 0x1804BA1E0
        public void Start()
        {
            Text text1 = this.PENameText;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(text1 != null))
            {
                return;
            }
            RetroVFXLibrary retroVfxLibrary1 = RetroVFXLibrary.GlobalAccess;
            if (retroVfxLibrary1 != null)
            {
                if (retroVfxLibrary1.effectNameBuilder == null)
                {
                    var obj5 = retroVfxLibrary1.effectNameBuilder;
                }
                else
                {
                    Text text2 = this.PENameText;
                    string text3 = retroVfxLibrary1.effectNameBuilder.ToString();
                    if (text2 != null)
                    {
                        text2.text = text3;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4BA4E0 VA: 0x1804BA4E0
        public void Update()
        {
            if (this.MouseOverButton) return;
            if (!Input.GetMouseButtonUp(0)) return;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out this.rayHit)) return;
            RetroVFXLibrary.GlobalAccess.SpawnParticleEffect(this.rayHit.point);
        }
        // RVA: 0x4BA450 VA: 0x1804BA450
        public void UpdateToolTip(string toolTipText)
        {
            Text text1 = this.ToolTipText;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(text1 != null))
            {
                return;
            }
            if (this.ToolTipText == null)
            {
                throw new NullReferenceException();
            }
            this.ToolTipText.text = toolTipText;
        }
        // RVA: 0x4B9E20 VA: 0x1804B9E20
        public void ClearToolTip()
        {
            Text text1 = this.ToolTipText;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(text1 != null))
            {
                return;
            }
            if (this.ToolTipText == null)
            {
                throw new NullReferenceException();
            }
            this.ToolTipText.text = "";
        }
        // RVA: 0x4B9FB0 VA: 0x1804B9FB0
        public void SelectPreviousPE()
        {
            RetroVFXLibrary retroVfxLibrary1 = RetroVFXLibrary.GlobalAccess;
            if (retroVfxLibrary1 != null)
            {
                retroVfxLibrary1.DestroyLoopingParticleEffects();
                int num1 = retroVfxLibrary1.CurrentParticleEffectIndex;
                int num2 = retroVfxLibrary1.TotalEffects;
                int num3 = num2 + (num1 - 1);
                int num4 = retroVfxLibrary1.TotalEffects;
                int num5 = checked((int)(unchecked((int)(num3)) / unchecked((int)(num4))));
                int num6 = unchecked((int)(num3) - num5 * (int)(num4));
                retroVfxLibrary1.CurrentParticleEffectIndex = num6;
                retroVfxLibrary1.UpdateEffectNameString();
                Text text1 = this.PENameText;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(text1 != null))
                {
                    return;
                }
                RetroVFXLibrary retroVfxLibrary2 = RetroVFXLibrary.GlobalAccess;
                if (retroVfxLibrary2 != null)
                {
                    if (retroVfxLibrary2.effectNameBuilder == null)
                    {
                        var obj6 = retroVfxLibrary2.effectNameBuilder;
                    }
                    else
                    {
                        Text text2 = this.PENameText;
                        string text3 = retroVfxLibrary2.effectNameBuilder.ToString();
                        if (text2 != null)
                        {
                            text2.text = text3;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B9EB0 VA: 0x1804B9EB0
        public void SelectNextPE()
        {
            RetroVFXLibrary retroVfxLibrary1 = RetroVFXLibrary.GlobalAccess;
            if (retroVfxLibrary1 != null)
            {
                retroVfxLibrary1.DestroyLoopingParticleEffects();
                int num1 = retroVfxLibrary1.CurrentParticleEffectIndex;
                int num2 = retroVfxLibrary1.TotalEffects;
                int num3 = checked((int)(unchecked((int)(num1 + 1)) / unchecked((int)(num2))));
                int num4 = unchecked((int)(num1 + 1) - num3 * (int)(num2));
                retroVfxLibrary1.CurrentParticleEffectIndex = num4;
                retroVfxLibrary1.UpdateEffectNameString();
                Text text1 = this.PENameText;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(text1 != null))
                {
                    return;
                }
                RetroVFXLibrary retroVfxLibrary2 = RetroVFXLibrary.GlobalAccess;
                if (retroVfxLibrary2 != null)
                {
                    if (retroVfxLibrary2.effectNameBuilder == null)
                    {
                        var obj6 = retroVfxLibrary2.effectNameBuilder;
                    }
                    else
                    {
                        Text text2 = this.PENameText;
                        string text3 = retroVfxLibrary2.effectNameBuilder.ToString();
                        if (text2 != null)
                        {
                            text2.text = text3;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4BA0B0 VA: 0x1804BA0B0
        public void SpawnCurrentParticleEffect()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out this.rayHit)) return;
            RetroVFXLibrary.GlobalAccess.SpawnParticleEffect(this.rayHit.point);
        }
        // RVA: 0x4BA2A0 VA: 0x1804BA2A0
        public void UIButtonClick(string buttonTypeClicked)
        {
            int num2;
            RetroVFXLibrary retroVfxLibrary2;
            object obj7;
            if (buttonTypeClicked != "Previous")
            {
                if (buttonTypeClicked != "Next")
                {
                    return;
                }
                RetroVFXLibrary retroVfxLibrary1 = RetroVFXLibrary.GlobalAccess;
                if (retroVfxLibrary1 != null)
                {
                    retroVfxLibrary1.DestroyLoopingParticleEffects();
                    int num1 = retroVfxLibrary1.CurrentParticleEffectIndex;
                    num2 = num1 + 1;
                    retroVfxLibrary2 = retroVfxLibrary1;
                    int num3 = retroVfxLibrary2.TotalEffects;
                    int num4 = checked((int)(unchecked((int)(num2)) / unchecked((int)(num3))));
                    int num5 = unchecked((int)(num2) - num4 * (int)(num3));
                    retroVfxLibrary2.CurrentParticleEffectIndex = num5;
                    retroVfxLibrary2.UpdateEffectNameString();
                    Text text1 = this.PENameText;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(text1 != null))
                    {
                        return;
                    }
                    RetroVFXLibrary retroVfxLibrary3 = RetroVFXLibrary.GlobalAccess;
                    if (retroVfxLibrary3 != null)
                    {
                        if (retroVfxLibrary3.effectNameBuilder == null)
                        {
                            obj7 = retroVfxLibrary3.effectNameBuilder;
                        }
                        else
                        {
                            Text text2 = this.PENameText;
                            string text3 = retroVfxLibrary3.effectNameBuilder.ToString();
                            if (text2 != null)
                            {
                                text2.text = text3;
                                return;
                            }
                        }
                    }
                }
            }
            else
            {
                RetroVFXLibrary retroVfxLibrary4 = RetroVFXLibrary.GlobalAccess;
                if (retroVfxLibrary4 != null)
                {
                    retroVfxLibrary4.DestroyLoopingParticleEffects();
                    int num6 = retroVfxLibrary4.CurrentParticleEffectIndex;
                    int num7 = retroVfxLibrary4.TotalEffects;
                    num2 = num7 + (num6 - 1);
                    retroVfxLibrary2 = retroVfxLibrary4;
                    int num8 = retroVfxLibrary2.TotalEffects;
                    int num9 = checked((int)(unchecked((int)(num2)) / unchecked((int)(num8))));
                    int num10 = unchecked((int)(num2) - num9 * (int)(num8));
                    retroVfxLibrary2.CurrentParticleEffectIndex = num10;
                    retroVfxLibrary2.UpdateEffectNameString();
                    var obj11 = this.PENameText;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(obj11 != null))
                    {
                        return;
                    }
                    RetroVFXLibrary retroVfxLibrary5 = RetroVFXLibrary.GlobalAccess;
                    if (retroVfxLibrary5 != null)
                    {
                        if (retroVfxLibrary5.effectNameBuilder == null)
                        {
                            obj7 = retroVfxLibrary5.effectNameBuilder;
                        }
                        else
                        {
                            Text text4 = this.PENameText;
                            string text5 = retroVfxLibrary5.effectNameBuilder.ToString();
                            if (text4 != null)
                            {
                                text4.text = text5;
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public RetroLibCanvas() : base()
        {
            {} return;
        }
    }
}
