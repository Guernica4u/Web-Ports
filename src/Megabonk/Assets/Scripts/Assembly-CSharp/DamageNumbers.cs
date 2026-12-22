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
        if (!this.started) return;

        this.transform.position += this.moveDir * Time.deltaTime * this.speed;
        this.speed = Mathf.Lerp(this.speed, 0.02f, Mathf.Clamp01(Time.deltaTime * 6f));
        this.transform.localScale = Vector3.Lerp(this.transform.localScale, this.desiredScale * this.defaultScale, Mathf.Clamp01(Time.deltaTime * 10f));
        this.desiredScale = Mathf.Lerp(this.desiredScale, 1f, Mathf.Clamp01(Time.deltaTime * 4f));
    }
    // RVA: 0x382760 VA: 0x180382760
    public static string FormatDamageNumber(float number, string decimalFormat = "0.0")
    {
        DamageNumbers.sb.Clear();
        if (number < 10000f)
        {
            DamageNumbers.sb.Append(number.ToString("N0"));
        }
        else
        {
            int suffix = 0;
            float value = number;
            while (suffix < DamageNumbers.suffixes.Length - 1 && value >= 1000f)
            {
                value /= 1000f;
                suffix++;
            }
            // the original compares against (double)0.001f, not 0.001d
            string format = Math.Abs((double)value - Math.Round((double)value)) < 0.001f ? "0" : decimalFormat;
            DamageNumbers.sb.Append(value.ToString(format));
            DamageNumbers.sb.Append(DamageNumbers.suffixes[suffix]);
        }
        return DamageNumbers.sb.ToString();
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
