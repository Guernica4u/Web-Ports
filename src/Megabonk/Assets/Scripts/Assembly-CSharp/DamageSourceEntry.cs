// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4984

using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class DamageSourceEntry : MonoBehaviour
{
    public RawImage icon; // 0x20
    public TextMeshProUGUI t_sourceName; // 0x28
    public TextMeshProUGUI t_lvl; // 0x30
    public TextMeshProUGUI t_dmg; // 0x38
    public TextMeshProUGUI t_dps; // 0x40
    // RVA: 0x531040 VA: 0x180531040
    public void Set(DamageSource dmgSource)
    {
        if (dmgSource != null)
        {
            RawImage rawImage1 = this.icon;
            Texture texture1 = dmgSource.GetIcon();
            if (rawImage1 != null)
            {
                rawImage1.texture = texture1;
                TextMeshProUGUI textMeshProUgui1 = this.t_sourceName;
                string text1 = LocalizationUtility.GetLocalizedDamageSource(dmgSource.damageSource);
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    TextMeshProUGUI textMeshProUgui2 = this.t_dmg;
                    float real1 = dmgSource.damage;
                    RuntimeHelpers.RunClassConstructor(typeof(DamageNumbers).TypeHandle);
                    string text2 = DamageNumbers.FormatDamageNumber(real1, "0.0");
                    if (textMeshProUgui2 != null)
                    {
                        textMeshProUgui2.text = text2;
                        TextMeshProUGUI textMeshProUgui3 = this.t_lvl;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (textMeshProUgui3 != null)
                        {
                            TextMeshProUGUI textMeshProUgui4 = this.t_lvl;
                            int num1 = dmgSource.GetLevel();
                            object obj15 = (object)(num1);
                            string text3 = string.Format("{0}", obj15);
                            if (textMeshProUgui4 == null)
                            {
                                throw new NullReferenceException();
                            }
                            textMeshProUgui4.text = text3;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real2 = MyTime.time - dmgSource.addedAtTime;
                        float real3 = (0f >= real2) == true ? 0f : dmgSource.damage / real2;
                        TextMeshProUGUI textMeshProUgui5 = this.t_dps;
                        string text4 = DamageNumbers.FormatDamageNumber(real3, "0.0");
                        if (textMeshProUgui5 != null)
                        {
                            textMeshProUgui5.text = text4;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x530FD0 VA: 0x180530FD0
    public string FormatNumberWithSpaces(float num)
    {
        RuntimeHelpers.RunClassConstructor(typeof(DamageNumbers).TypeHandle);
        return DamageNumbers.FormatDamageNumber(num, "0.0"); /* tail */
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DamageSourceEntry() : base()
    {
        {} return;
    }
}
