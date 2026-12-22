using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4971

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class StonksText : MonoBehaviour
{
    [global::System.NonSerialized] public int amount; // 0x20
    public TextMeshProUGUI t_gold; // 0x28
    [global::System.NonSerialized] public bool active; // 0x30
    [global::System.NonSerialized] public float rotationSpeed; // 0x34
    [global::System.NonSerialized] public float maxRotationAngle; // 0x38
    [global::System.NonSerialized] public float timeCounter; // 0x3c
    [global::System.NonSerialized] public float lerp; // 0x40
    [global::System.NonSerialized] public float lerp2; // 0x44
    [global::System.NonSerialized] public float scaleOffset; // 0x48
    // RVA: 0x541F50 VA: 0x180541F50
    public void Awake()
    {
        Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
        Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<EStatusEffect, bool> action23 = delegate1 as Action<EStatusEffect, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectAdded = action23;
            Action<EStatusEffect, bool> action24 = delegate1 as Action<EStatusEffect, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectAdded = null;
        }
        Action<EStatusEffect> action11 = PlayerStatusEffects.A_StatusEffectRemoved;
        Action<EStatusEffect> action12 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<EStatusEffect> action13 = delegate2 as Action<EStatusEffect>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectRemoved = action13;
            Action<EStatusEffect> action14 = delegate2 as Action<EStatusEffect>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectRemoved = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action25 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate3 = Delegate.Combine(action25, action26);
        if (delegate3 != null)
        {
            Action<Enemy, DamageContainer> action27 = delegate3 as Action<Enemy, DamageContainer>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action27;
            Action<Enemy, DamageContainer> action28 = delegate3 as Action<Enemy, DamageContainer>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
    }
    // RVA: 0x542820 VA: 0x180542820
    public void Reset()
    {
        TextMeshProUGUI textMeshProUgui1;
        this.amount = 0;
        if (this.t_gold == null)
        {
            textMeshProUgui1 = this.t_gold;
        }
        else
        {
            Transform transform1 = this.t_gold.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.localScale;
                float real1 = vector31.x * 1.3f;
                float real2 = vector31.z * 1.3f;
                float real3 = vector31.y * 1.3f;
                float real4 = vector31.x;
                float real5 = vector31.y;
                float real6 = vector31.z;
                transform1.localScale = new Vector3 { x = real1, y = real3, z = real2 };
                if (this.t_gold == null)
                {
                    textMeshProUgui1 = this.t_gold;
                }
                else
                {
                    this.t_gold.text = "$0";
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x542720 VA: 0x180542720
    public void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool isNewEffect)
    {
        TextMeshProUGUI textMeshProUgui1;
        if (eStatusEffect != EStatusEffect.Stonks)
        {
            return;
        }
        if (!isNewEffect)
        {
            return;
        }
        this.amount = 0;
        if (this.t_gold == null)
        {
            textMeshProUgui1 = this.t_gold;
        }
        else
        {
            Transform transform1 = this.t_gold.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.localScale;
                float real1 = vector31.x * 1.3f;
                float real2 = vector31.z * 1.3f;
                float real3 = vector31.y * 1.3f;
                float real4 = vector31.x;
                float real5 = vector31.y;
                float real6 = vector31.z;
                transform1.localScale = new Vector3 { x = real1, y = real3, z = real2 };
                if (this.t_gold == null)
                {
                    textMeshProUgui1 = this.t_gold;
                }
                else
                {
                    this.t_gold.text = "$0";
                    this.active = true;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x542810 VA: 0x180542810
    public void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
    {
        if (eStatusEffect == EStatusEffect.Stonks)
        {
            this.active = false;
        }
    }
    // RVA: 0x5425D0 VA: 0x1805425D0
    public void OnEnemyDied(Enemy e, DamageContainer deathSource)
    {
        object obj4;
        if (e != null)
        {
            goto L_180542712;
        }
        L_180542711:
        throw new NullReferenceException();
        L_180542712:
        EnemyData enemyData1 = e.__field_enemyData;
        if (enemyData1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = enemyData1.GetGold();
        this.amount = this.amount + num1;
        if (this.t_gold == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.t_gold.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.localScale;
        if ((2.5f > vector31.x) == false)
        {
            float real1 = vector31.z;
            float real2 = vector31.y;
            float real3 = vector31.x;
        }
        else
        {
            if (this.t_gold == null)
            {
                throw new NullReferenceException();
            }
            float real7 = vector31.z;
            float real8 = vector31.y;
            float real9 = vector31.x;
            Transform transform2 = this.t_gold.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = transform2.localScale;
            float real10 = vector32.x * 1.3f;
            float real11 = vector32.z * 1.3f;
            float real12 = vector32.y * 1.3f;
            float real13 = vector32.x;
            float real14 = vector32.y;
            float real15 = vector32.z;
            transform2.localScale = new Vector3 { x = real10, y = real12, z = real11 };
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_gold;
        string text1 = this.amount.ToString();
        string text2 = string.Concat("$", text1);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text2;
    }
    // RVA: 0x542900 VA: 0x180542900
    public void Update()
    {
        if (!this.active) return;

        Transform transform = this.t_gold.transform;
        Vector3 scale = this.t_gold.transform.localScale;
        Vector3 target = Vector3.one * this.scaleOffset;
        float t = Mathf.Clamp01(Time.deltaTime * 5f);
        transform.localScale = new Vector3(
            (target.x - scale.x) * t + scale.x,
            (target.y - scale.y) * t + scale.y,
            (target.z - scale.z) * t + scale.z);

        float time = Time.time;
        float wave1 = Mathf.Clamp(time + time - Mathf.Floor((time + time) * 0.25f) * 4f, 0f, 4f);
        float time2 = Time.time;
        float wave2 = Mathf.Clamp(time2 * 4f - Mathf.Floor(time2 * 4f * 0.25f) * 4f, 0f, 4f);

        float lerp = this.lerp;
        float t2 = Mathf.Clamp01(Time.deltaTime + Time.deltaTime);
        this.lerp = (2f - Mathf.Abs(wave1 - 2f) - 1f - lerp) * t2 + lerp;

        float lerp2 = this.lerp2;
        float t3 = Mathf.Clamp01(Time.deltaTime + Time.deltaTime);
        this.lerp2 = (2f - Mathf.Abs(wave2 - 2f) - 1f - lerp2) * t3 + lerp2;

        this.scaleOffset = this.lerp2 * 0.25f + 1f;
        this.t_gold.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(0f, 0f, this.lerp * 5f * 0.017453292f));
    }
    // RVA: 0x542290 VA: 0x180542290
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
        Action<EStatusEffect, bool> action25 = PlayerStatusEffects.A_StatusEffectAdded;
        Action<EStatusEffect, bool> action26 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
        Delegate delegate2 = Delegate.Remove(action25, action26);
        if (delegate2 != null)
        {
            Action<EStatusEffect, bool> action27 = delegate2 as Action<EStatusEffect, bool>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectAdded = action27;
            Action<EStatusEffect, bool> action28 = delegate2 as Action<EStatusEffect, bool>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectAdded = null;
        }
        Action<EStatusEffect> action11 = PlayerStatusEffects.A_StatusEffectRemoved;
        Action<EStatusEffect> action12 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
        Delegate delegate3 = Delegate.Remove(action11, action12);
        if (delegate3 != null)
        {
            Action<EStatusEffect> action13 = delegate3 as Action<EStatusEffect>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectRemoved = action13;
            Action<EStatusEffect> action14 = delegate3 as Action<EStatusEffect>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectRemoved = null;
        }
    }
    // RVA: 0x542C70 VA: 0x180542C70
    public StonksText() : base()
    {
        this.rotationSpeed = 1.0f;
        this.maxRotationAngle = 10.0f;
        {} return;
    }
}
