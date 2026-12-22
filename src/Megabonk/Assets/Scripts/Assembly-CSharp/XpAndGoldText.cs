// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4973

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class XpAndGoldText : MonoBehaviour
{
    public string prefix; // 0x20
    public TextMeshProUGUI text; // 0x28
    [global::System.NonSerialized] public float timeout; // 0x30
    [global::System.NonSerialized] public int amount; // 0x34
    [global::System.NonSerialized] public float startFadeTime; // 0x38
    [global::System.NonSerialized] public float fadeTime; // 0x3c
    [global::System.NonSerialized] public float timeToFade; // 0x40
    // RVA: 0x5471D0 VA: 0x1805471D0
    public void Add(int amount)
    {
        if (amount < 0)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_180547370;
        }
        L_18054736f:
        throw new NullReferenceException();
        L_180547370:
        if (!(gameObject1.activeInHierarchy))
        {
            GameObject gameObject2 = this.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(true);
            this.amount = 0;
        }
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localScale;
        if ((2.0f > vector31.x) == false)
        {
            float real1 = vector31.z;
            float real2 = vector31.y;
            float real3 = vector31.x;
        }
        else
        {
            float real4 = vector31.z;
            float real5 = vector31.y;
            float real6 = vector31.x;
            Transform transform2 = this.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = transform2.localScale;
            float real7 = vector32.x * 1.3f;
            float real8 = vector32.z * 1.3f;
            float real9 = vector32.y * 1.3f;
            float real10 = vector32.x;
            float real11 = vector32.y;
            float real12 = vector32.z;
            transform2.localScale = new Vector3 { x = real7, y = real9, z = real8 };
        }
        this.amount = this.amount + amount;
        string text1 = this.prefix;
        TextMeshProUGUI textMeshProUgui1 = this.text;
        string text2 = this.amount.ToString();
        string text3 = string.Concat(text1, text2);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text3;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real13 = MyTime.time + this.timeToFade;
        this.startFadeTime = real13;
    }
    // RVA: 0x547380 VA: 0x180547380
    public void Update()
    {
        TextMeshProUGUI textMeshProUgui1;
        float real14;
        Transform transform1 = this.transform;
        Transform transform2 = this.transform;
        if (transform2 != null)
        {
            goto L_18054761c;
        }
        L_18054761b:
        throw new NullReferenceException();
        L_18054761c:
        Vector3 vector31 = transform2.localScale;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = Vector3.one.z;
        Vector3 vector32 = Vector3.one;
        float real5 = Vector3.one.y;
        float real6 = Time.deltaTime;
        float real7 = (0f > real6 * 6.0f) == true ? 0f : ((real6 * 6.0f) > (1.0f)) == false ? real6 * 6.0f : 1.0f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real10 = (vector32.x - real3) * real7 + real3;
        transform1.localScale = new Vector3 { x = real10, y = (real5 - real2) * real7 + real2, z = (real4 - real1) * real7 + real1 };
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real11 = MyTime.time;
        if ((real11 > this.startFadeTime) == true)
        {
            float real12 = (MyTime.time - this.startFadeTime) / this.timeToFade;
            float real13 = (0f > real12) == true ? 0f : ((real12) > (1.0f)) == false ? real12 : 1.0f;
            if (this.text == null)
            {
                throw new NullReferenceException();
            }
            real14 = 1.0f - real13;
        }
        else
        {
            if (this.text == null)
            {
                throw new NullReferenceException();
            }
            real14 = 1.0f;
        }
        this.text.alpha = real14;
        float real15 = MyTime.time;
        float real16 = this.fadeTime + this.startFadeTime;
        if (((real15) > (real16)) == false)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false);
    }
    // RVA: 0x547630 VA: 0x180547630
    public XpAndGoldText() : base()
    {
        this.timeout = 1.0f;
        this.fadeTime = 0.75f;
        this.timeToFade = 0.75f;
        {} return;
    }
}
