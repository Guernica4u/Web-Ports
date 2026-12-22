using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5177

using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DamageNumbers : MonoBehaviour
{
    public TextMeshProUGUI damageText; // 0x20
    [global::System.NonSerialized] public Vector3 randomDir; // 0x28
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x34
    [global::System.NonSerialized] public float fadeTime; // 0x40
    [global::System.NonSerialized] public float startFadeoutTime; // 0x44
    [global::System.NonSerialized] public bool started; // 0x48
    [global::System.NonSerialized] public IEnumerator shakeRoutine; // 0x50
    public static StringBuilder sb; // static @0x0
    [global::System.NonSerialized] public float moveMultiplier; // 0x58
    [global::System.NonSerialized] public float speed; // 0x5c
    [global::System.NonSerialized] public Vector3 moveDir; // 0x60
    public static string[] suffixes; // static @0x8
    [global::System.NonSerialized] public float desiredScale; // 0x6c
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void StartFadeOut()
    {
    }
    // RVA: 0x382A20 VA: 0x180382A20
    public void SetDamage(float dmg, Color color, Vector3 position, int textSize = 24)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(DamageNumbers).TypeHandle);
            string text1 = DamageNumbers.FormatDamageNumber(dmg, "0.0");
            float real1 = position.z;
            var obj8 = position.x;
            Color color1 = color;
            float real2 = position.x;
            float real3 = position.y;
            float real4 = position.x;
            float real5 = position.y;
            this.SetDamage(text1, color1, new Vector3 { x = real2, y = real3, z = real1 }, textSize);
            return;
        }
    }
    // RVA: 0x382AF0 VA: 0x180382AF0
    public void SetDamage(string text, Color color, Vector3 position, int textSize = 24)
    {
        this.damageText.fontSize = (float)textSize;
        this.gameObject.SetActive(true);
        this.speed = 8f;
        this.desiredScale = 5f;
        if (this.defaultScale.sqrMagnitude < 1e-10f) this.defaultScale = this.transform.localScale;
        this.transform.localScale = this.defaultScale * 0.1f;
        this.transform.position = position;
        this.transform.LookAt(PlayerCamera.Instance.transform.position);
        this.randomDir = UnityEngine.Random.insideUnitSphere;
        this.moveDir = (this.transform.forward + this.randomDir) * this.moveMultiplier + Vector3.up;
        this.damageText.color = color;
        this.damageText.text = text;
        this.Invoke("StartFadeOut", this.startFadeoutTime);
        this.Invoke("DestroySelf", this.startFadeoutTime + this.fadeTime);
        this.started = true;
    }
    // RVA: 0x382EF0 VA: 0x180382EF0
    public void Update()
    {
        if (!(this.started))
        {
            return;
        }
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.position;
            float real1 = this.moveDir.z;
            float real2 = vector31.z;
            float real3 = this.moveDir.x;
            float real4 = vector31.x;
            float real5 = this.moveDir.y;
            float real6 = vector31.y;
            float real7 = Time.deltaTime;
            float real8 = real3 * real7 * this.speed + real4;
            float real9 = real5 * real7 * this.speed + real6;
            float real10 = real1 * real7 * this.speed + real2;
            float real11 = real1 * real7 * this.speed + real2;
            float real12 = real3 * real7 * this.speed + real4;
            float real13 = real5 * real7 * this.speed + real6;
            transform1.position = new Vector3 { x = real8, y = real9, z = real10 };
            float real14 = this.speed;
            float real15 = Time.deltaTime;
            float real16 = (0f > real15 * 6.0f) == true ? 0f : ((real15 * 6.0f) > (1.0f)) == false ? real15 * 6.0f : 1.0f;
            float real17 = (0.02f - real14) * real16 + real14;
            this.speed = real17;
            Transform transform2 = this.transform;
            Transform transform3 = this.transform;
            if (transform3 != null)
            {
                vector31 = transform3.localScale;
                float real18 = vector31.x;
                float real19 = vector31.y;
                float real20 = vector31.z;
                float real21 = this.desiredScale * this.defaultScale.z;
                float real22 = this.desiredScale * this.defaultScale.x;
                float real23 = this.desiredScale * this.defaultScale.y;
                float real24 = Time.deltaTime;
                float real25 = (0f > real24 * 10.0f) == true ? 0f : ((real24 * 10.0f) > (1.0f)) == false ? real24 * 10.0f : 1.0f;
                if (transform2 != null)
                {
                    transform2.localScale = new Vector3 { x = (real22 - real18) * real25 + real18, y = (real23 - real19) * real25 + real19, z = (real21 - real20) * real25 + real20 };
                    float real26 = this.desiredScale;
                    float real27 = Time.deltaTime;
                    float real28 = (0f > real27 * 4.0f) == true ? 0f : ((real27 * 4.0f) > (1.0f)) == false ? real27 * 4.0f : 1.0f;
                    this.desiredScale = (1.0f - real26) * real28 + real26;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x382760 VA: 0x180382760
    public static string FormatDamageNumber(float number, string decimalFormat = "0.0")
    {
        StringBuilder stringBuilder3;
        string text2;
        float real1 = number;
        RuntimeHelpers.RunClassConstructor(typeof(DamageNumbers).TypeHandle);
        if (DamageNumbers.sb != null)
        {
            goto L_180382a0c;
        }
        var obj9 = DamageNumbers.sb;
        L_180382a0b:
        throw new NullReferenceException();
        L_180382a0c:
        StringBuilder stringBuilder1 = DamageNumbers.sb.Clear();
        if ((10000.0f > number) == true)
        {
            StringBuilder stringBuilder2 = DamageNumbers.sb;
            string text1 = real1.ToString("N0");
            if (stringBuilder2 == null)
            {
                throw new NullReferenceException();
            }
            stringBuilder3 = stringBuilder2;
            text2 = text1;
        }
        else
        {
            string[] textArray1;
            if ((number >= 1000.0f) != false)
            {
                goto L_180382a0e;
            }
            int num1 = 0;
            float real2 = number;
            L_180382879:
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real3 = Math.Round((double)(real2));
            double real4 = global::WebPort.Raw.Abs((double)(real2) - real3);
            string obj15;
            if ((0.0010000000474974513d > (real4)) == true)
            {
                if (1 == 0)
                {
                    double real5 = global::WebPort.Raw.Abs((double)(real2) - real3);
                }
                obj15 = "0";
            }
            else
            {
                if (1 == 0)
                {
                    double real6 = global::WebPort.Raw.Abs((double)(real2) - real3);
                }
                obj15 = decimalFormat;
            }
            StringBuilder stringBuilder4 = DamageNumbers.sb;
            string text3 = real1.ToString(obj15);
            if (stringBuilder4 == null)
            {
                throw new NullReferenceException();
            }
            StringBuilder stringBuilder5 = stringBuilder4.Append(text3);
            if (DamageNumbers.suffixes == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num1)) >= unchecked((uint)(DamageNumbers.suffixes.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            if (DamageNumbers.sb == null)
            {
                throw new NullReferenceException();
            }
            string text4 = DamageNumbers.suffixes[unchecked((long)(int)(num1))];
            string[] textArray2 = DamageNumbers.suffixes;
            stringBuilder3 = DamageNumbers.sb;
            text2 = text4;
            goto L_180382a0f;
            L_180382a0e:
            float real7 = number;
            int num2 = 0;
            float real8 = 1000.0f;
            while (true)
            {
                float real9 = 1 != 0 ? real7 : real7;
                if (DamageNumbers.suffixes == null)
                {
                    var obj22 = DamageNumbers.suffixes;
                    break;
                }
                int num3 = DamageNumbers.suffixes.Length;
                if (num2 >= num3 - 1)
                {
                    num1 = num2;
                    real2 = real9;
                    goto L_180382879;
                }
                real1 = real9 / real8;
                if ((real9 / real8 >= real8) != true)
                {
                    float real10 = real9 / real8;
                    num1 = num2 + 1;
                    real2 = real9 / real8;
                    goto L_180382879;
                }
                real7 = real9 / real8;
                num2 += 1;
            }
            throw new NullReferenceException();
            L_180382a0f: ;
        }
        StringBuilder stringBuilder6 = stringBuilder3.Append(text2);
        if (DamageNumbers.sb == null)
        {
            throw new NullReferenceException();
        }
        string text5 = DamageNumbers.sb.ToString();
        return text5;
    }
    // RVA: 0x3825A0 VA: 0x1803825A0
    public void DestroySelf()
    {
        PoolManager.Instance.damageNumbersPool.Release(this.gameObject);
        this.gameObject.SetActive(false);
    }
    // RVA: 0x383490 VA: 0x180383490
    public DamageNumbers() : base()
    {
        this.fadeTime = 0.4f;
        this.startFadeoutTime = 0.5f;
        this.moveMultiplier = 1.0f;
        this.speed = 8.0f;
        this.desiredScale = 4.0f;
        {} return;
    }
    // RVA: 0x383190 VA: 0x180383190
    static DamageNumbers()
    {
        StringBuilder stringBuilder1 = new StringBuilder();
        DamageNumbers.sb = stringBuilder1;
        string[] textArray1 = new string[13];
        if (textArray1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(unchecked((uint)(textArray1.Length)) <= 0))
        {
            textArray1[0x0] = "";
            if (!(unchecked((uint)(textArray1.Length)) <= 1))
            {
                textArray1[0x1] = "K";
                if (!(unchecked((uint)(textArray1.Length)) <= 2))
                {
                    textArray1[0x2] = "M";
                    if (!(unchecked((uint)(textArray1.Length)) <= 3))
                    {
                        textArray1[0x3] = "B";
                        if (!(unchecked((uint)(textArray1.Length)) <= 4))
                        {
                            textArray1[0x4] = "T";
                            if (!(unchecked((uint)(textArray1.Length)) <= 5))
                            {
                                textArray1[0x5] = "Q";
                                if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                {
                                    textArray1[0x6] = "Qi";
                                    if (!(unchecked((uint)(textArray1.Length)) <= 7))
                                    {
                                        textArray1[0x7] = "Sx";
                                        if (!(unchecked((uint)(textArray1.Length)) <= 8))
                                        {
                                            textArray1[0x8] = "Sp";
                                            if (!(unchecked((uint)(textArray1.Length)) <= 9))
                                            {
                                                textArray1[0x9] = "Oc";
                                                if (!(unchecked((uint)(textArray1.Length)) <= 10))
                                                {
                                                    textArray1[0xa] = "No";
                                                    if (!(unchecked((uint)(textArray1.Length)) <= 11))
                                                    {
                                                        textArray1[0xb] = "Dc";
                                                        if (!(unchecked((uint)(textArray1.Length)) <= 12))
                                                        {
                                                            textArray1[0xc] = "Ud";
                                                            DamageNumbers.suffixes = textArray1;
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
                }
            }
        }
        throw new IndexOutOfRangeException();
    }
}
