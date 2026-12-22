// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4988

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Animation;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class QuestsCompletedEntry : MonoBehaviour
{
    public RawImage icon; // 0x20
    public TextMeshProUGUI t_name; // 0x28
    public TextMeshProUGUI t_description; // 0x30
    public TextMeshProUGUI t_unlock; // 0x38
    public UiAnimation uiAnimation; // 0x40
    public MyButton myButton; // 0x48
    // RVA: 0x53F200 VA: 0x18053F200
    public void Set(MyAchievement achievement)
    {
        if (achievement != null)
        {
            RawImage rawImage1 = this.icon;
            Texture texture1 = achievement.GetIcon();
            if (rawImage1 != null)
            {
                rawImage1.texture = texture1;
                TextMeshProUGUI textMeshProUgui1 = this.t_name;
                string text1 = achievement.GetDisplayName();
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    TextMeshProUGUI textMeshProUgui2 = this.t_description;
                    string text2 = achievement.GetUnlockRequirement();
                    if (textMeshProUgui2 != null)
                    {
                        textMeshProUgui2.text = text2;
                        TextMeshProUGUI textMeshProUgui3 = this.t_unlock;
                        string text3 = achievement.GetUnlockedString();
                        if (textMeshProUgui3 != null)
                        {
                            textMeshProUgui3.text = text3;
                            Transform transform1 = this.transform;
                            if (transform1 != null)
                            {
                                object obj17;
                                Vector3 vector31 = Vector3.zero;
                                float real1 = vector31.z;
                                float real2 = Vector3.zero.x;
                                float real3 = Vector3.zero.y;
                                Vector3 vector32 = Vector3.zero;
                                transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                                if (this.uiAnimation == null)
                                {
                                    obj17 = this.uiAnimation;
                                }
                                else
                                {
                                    this.uiAnimation.Scale(1.0f, 0.2f, EEasing.InOutCirc);
                                    if (this.myButton == null)
                                    {
                                        obj17 = this.myButton;
                                    }
                                    else
                                    {
                                        GameObject gameObject1 = this.myButton.gameObject;
                                        if (gameObject1 != null)
                                        {
                                            gameObject1.SetActive(true); return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public QuestsCompletedEntry() : base()
    {
        {} return;
    }
}
