using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4620

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class EnemyRenderer : MonoBehaviour
{
    public Enemy enemy; // 0x20
    public Renderer enemyRenderer; // 0x28
    [global::System.NonSerialized] public MaterialPropertyBlock propertyBlock; // 0x30
    [global::System.NonSerialized] public Color freezeColorSpecular; // 0x38
    [global::System.NonSerialized] public Color freezeColorAlbedo; // 0x48
    [global::System.NonSerialized] public Color stunColorSpecular; // 0x58
    [global::System.NonSerialized] public Color stunColorAlbedo; // 0x68
    [global::System.NonSerialized] public Color echoColorSpecular; // 0x78
    [global::System.NonSerialized] public Color echoColorAlbedo; // 0x88
    [global::System.NonSerialized] public Color charmColorAlbedo; // 0x98
    [global::System.NonSerialized] public Color charmColorSpecular; // 0xa8
    [global::System.NonSerialized] public Color lastSetSpecularColor; // 0xb8
    [global::System.NonSerialized] public string specularColorKey; // 0xc8
    [global::System.NonSerialized] public string albedoColorKey; // 0xd0
    [global::System.NonSerialized] public string rimColorKey; // 0xd8
    // RVA: 0x334690 VA: 0x180334690
    public void Awake()
    {
        if (this.enemy != null)
        {
            Action<EDebuff> action11 = this.enemy.A_DebuffAdded;
            Enemy enemy1 = this.enemy;
            Action<EDebuff> action12 = new Action<EDebuff>(this.OnDebuffAdded);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<EDebuff> action13 = delegate1 as Action<EDebuff>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                enemy1.A_DebuffAdded = action13;
                Action<EDebuff> action14 = delegate1 as Action<EDebuff>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                enemy1.A_DebuffAdded = null;
            }
            if (this.enemy != null)
            {
                Action<EDebuff> action15 = this.enemy.A_DebuffRemoved;
                Enemy enemy2 = this.enemy;
                Action<EDebuff> action16 = new Action<EDebuff>(this.OnDebuffRemoved);
                Delegate delegate2 = Delegate.Combine(action15, action16);
                if (delegate2 != null)
                {
                    Action<EDebuff> action17 = delegate2 as Action<EDebuff>;
                    if (action17 == null)
                    {
                        throw new InvalidCastException();
                    }
                    enemy2.A_DebuffRemoved = action17;
                    Action<EDebuff> action18 = delegate2 as Action<EDebuff>;
                    if (action18 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    enemy2.A_DebuffRemoved = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x334AA0 VA: 0x180334AA0
    public void OnDestroy()
    {
        if (this.enemy != null)
        {
            Action<EDebuff> action11 = this.enemy.A_DebuffAdded;
            Enemy enemy1 = this.enemy;
            Action<EDebuff> action12 = new Action<EDebuff>(this.OnDebuffAdded);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<EDebuff> action13 = delegate1 as Action<EDebuff>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                enemy1.A_DebuffAdded = action13;
                Action<EDebuff> action14 = delegate1 as Action<EDebuff>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                enemy1.A_DebuffAdded = null;
            }
            if (this.enemy != null)
            {
                Action<EDebuff> action15 = this.enemy.A_DebuffRemoved;
                Enemy enemy2 = this.enemy;
                Action<EDebuff> action16 = new Action<EDebuff>(this.OnDebuffRemoved);
                Delegate delegate2 = Delegate.Remove(action15, action16);
                if (delegate2 != null)
                {
                    Action<EDebuff> action17 = delegate2 as Action<EDebuff>;
                    if (action17 == null)
                    {
                        throw new InvalidCastException();
                    }
                    enemy2.A_DebuffRemoved = action17;
                    Action<EDebuff> action18 = delegate2 as Action<EDebuff>;
                    if (action18 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    enemy2.A_DebuffRemoved = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Reset()
    {
    }
    // RVA: 0x334E40 VA: 0x180334E40
    public void Set(EnemyData enemyData)
    {
        if (this.propertyBlock == null)
        {
            MaterialPropertyBlock materialPropertyBlock1 = new MaterialPropertyBlock();
            this.propertyBlock = materialPropertyBlock1;
        }
        if (enemyData != null)
        {
            object obj6;
            if (this.enemyRenderer == null)
            {
                obj6 = this.enemyRenderer;
            }
            else
            {
                ((Renderer)(object)(this.enemyRenderer)).material = (Material)(object)(enemyData.material);
                if (this.enemyRenderer == null)
                {
                    obj6 = this.enemyRenderer;
                }
                else
                {
                    this.enemyRenderer.GetPropertyBlock(this.propertyBlock, 0);
                    if (this.propertyBlock == null)
                    {
                        obj6 = this.propertyBlock;
                    }
                    else
                    {
                        this.propertyBlock.Clear();
                        if (this.enemyRenderer == null)
                        {
                            obj6 = this.enemyRenderer;
                        }
                        else
                        {
                            this.enemyRenderer.SetPropertyBlock(this.propertyBlock, 0); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x334A90 VA: 0x180334A90
    public void OnDebuffAdded(EDebuff debuff)
    {
        this.RefreshColor(debuff); return;
    }
    // RVA: 0x334860 VA: 0x180334860
    public void GetDebuffColor(out Color specular, out Color albedo)
    {
        specular = Color.black;
        albedo = Color.white;
        if (this.enemy.debuffs.Count <= 0) return;
        if (this.enemy.debuffs.ContainsKey(EDebuff.Echo))
        {
            specular = this.echoColorSpecular;
            albedo = this.echoColorAlbedo;
        }
        foreach (EDebuff debuff in this.enemy.debuffs.Keys)
        {
            if (debuff == EDebuff.Freeze)
            {
                specular = this.freezeColorSpecular;
                albedo = this.freezeColorAlbedo;
                return;
            }
            if (debuff == EDebuff.Stun)
            {
                specular = this.stunColorSpecular;
                albedo = this.stunColorAlbedo;
                return;
            }
            return;
        }
    }
    // RVA: 0x334A90 VA: 0x180334A90
    public void OnDebuffRemoved(EDebuff debuff)
    {
        this.RefreshColor(debuff); return;
    }
    // RVA: 0x334DA0 VA: 0x180334DA0
    public void SetInvulnerable(bool invulnerable)
    {
        object obj3;
        if (this.enemyRenderer == null)
        {
            obj3 = this.enemyRenderer;
        }
        else
        {
            this.enemyRenderer.GetPropertyBlock(this.propertyBlock, 0);
            float real1 = !(invulnerable) ? 0.0f : 1.0f;
            if (this.propertyBlock == null)
            {
                obj3 = this.propertyBlock;
            }
            else
            {
                this.propertyBlock.SetColor(this.rimColorKey, new Color { r = 0.0f, g = 1.0f, b = 1.0f, a = real1 });
                if (this.enemyRenderer == null)
                {
                    obj3 = this.enemyRenderer;
                }
                else
                {
                    this.enemyRenderer.SetPropertyBlock(this.propertyBlock, 0); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x334C70 VA: 0x180334C70
    public void RefreshColor(EDebuff debuff)
    {
        object obj5;
        Color obj1;
        Color obj2;
        obj1.r = 0f;
        obj2.r = 0f;
        this.GetDebuffColor(out obj1, out obj2);
        float real1 = (this.lastSetSpecularColor.r - obj1.r) * (this.lastSetSpecularColor.r - obj1.r);
        float real2 = (this.lastSetSpecularColor.g - obj1.g) * (this.lastSetSpecularColor.g - obj1.g) + real1 + (this.lastSetSpecularColor.b - obj1.b) * (this.lastSetSpecularColor.b - obj1.b);
        float real3 = (this.lastSetSpecularColor.a - obj1.a) * (this.lastSetSpecularColor.a - obj1.a);
        float real4 = real2 + (this.lastSetSpecularColor.a - obj1.a) * (this.lastSetSpecularColor.a - obj1.a);
        if ((9.9999994e-11f > real2 + real3) == true)
        {
            return;
        }
        float real5 = (this.lastSetSpecularColor.a - obj1.a) * (this.lastSetSpecularColor.a - obj1.a);
        float real6 = (this.lastSetSpecularColor.r - obj1.r) * (this.lastSetSpecularColor.r - obj1.r);
        float real7 = real2 + (this.lastSetSpecularColor.a - obj1.a) * (this.lastSetSpecularColor.a - obj1.a);
        this.lastSetSpecularColor = obj1;
        if (this.enemyRenderer == null)
        {
            obj5 = this.enemyRenderer;
        }
        else
        {
            this.enemyRenderer.GetPropertyBlock(this.propertyBlock, 0);
            if (this.propertyBlock == null)
            {
                obj5 = this.propertyBlock;
            }
            else
            {
                Color color1 = obj1;
                obj1 = color1;
                this.propertyBlock.SetColor(this.specularColorKey, color1);
                if (this.propertyBlock == null)
                {
                    obj5 = this.propertyBlock;
                }
                else
                {
                    Color color2 = obj2;
                    obj2 = color2;
                    this.propertyBlock.SetColor(this.albedoColorKey, color2);
                    if (this.enemyRenderer == null)
                    {
                        obj5 = this.enemyRenderer;
                    }
                    else
                    {
                        this.enemyRenderer.SetPropertyBlock(this.propertyBlock, 0);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x334F10 VA: 0x180334F10
    public EnemyRenderer() : base()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#009A9A"));
        this.freezeColorSpecular = color1;
        float real1 = color1.r;
        float real2 = color1.g;
        float real3 = color1.b;
        float real4 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#A8FEFF"));
        this.freezeColorAlbedo = color1;
        float real5 = color1.r;
        float real6 = color1.g;
        float real7 = color1.b;
        float real8 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#918200"));
        this.stunColorSpecular = color1;
        float real9 = color1.r;
        float real10 = color1.g;
        float real11 = color1.b;
        float real12 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#FFFF88"));
        this.stunColorAlbedo = color1;
        float real13 = color1.r;
        float real14 = color1.g;
        float real15 = color1.b;
        float real16 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#00D182"));
        this.echoColorSpecular = color1;
        float real17 = color1.r;
        float real18 = color1.g;
        float real19 = color1.b;
        float real20 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#94FFCD"));
        this.echoColorAlbedo = color1;
        float real21 = color1.r;
        float real22 = color1.g;
        float real23 = color1.b;
        float real24 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#FFD5E9"));
        this.charmColorAlbedo = color1;
        float real25 = color1.r;
        float real26 = color1.g;
        float real27 = color1.b;
        float real28 = color1.a;
        color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#C11B85"));
        this.charmColorSpecular = color1;
        this.specularColorKey = "_SpecularColor";
        float real29 = color1.r;
        float real30 = color1.g;
        float real31 = color1.b;
        float real32 = color1.a;
        this.albedoColorKey = "_AlbedoColor";
        this.rimColorKey = "_RimColor";
        {} return;
    }
}
