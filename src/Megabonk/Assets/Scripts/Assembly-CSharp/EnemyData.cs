// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5195

using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.MapsAndStages;
using Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

public partial class EnemyData : ScriptableObject
{
    public EEnemy enemyName; // 0x18
    public Material material; // 0x20
    public AnimatedMeshScriptableObject animation; // 0x28
    public Vector3 rendererOffset; // 0x30
    public Vector3 rendererRotationOffset; // 0x3c
    public float rendererScale; // 0x48
    public float colliderRadius; // 0x4c
    public float overrideHeight; // 0x50
    public Vector3 colliderCenter; // 0x54
    public int hp; // 0x60
    public int damage; // 0x64
    public int shield; // 0x68
    public bool isPoison; // 0x6c
    public float knockbackResistance; // 0x70
    public bool nukeProtection; // 0x74
    public float mass; // 0x78
    public float speed; // 0x7c
    public bool isFlying; // 0x80
    public float teleportCooldown; // 0x84
    public bool isRunningFromPlayer; // 0x88
    public float minStayAtDistance; // 0x8c
    public float maxStayAtDistance; // 0x90
    public int xp; // 0x94
    public float despawnTime; // 0x98
    public bool canBeElite; // 0x9c
    public bool canBeExecuted; // 0x9d
    public float maxSuckTime; // 0xa0
    public EnemySpecialAttack[] specialAttacks; // 0xa8
    public EMap maps; // 0xb0
    public int minStage; // 0xb4
    public float creditCost; // 0xb8
    public float canSpawnAfterTime; // 0xbc
    public LocalizedString forceName; // 0xc0
    // RVA: 0x383BF0 VA: 0x180383BF0
    public string GetName()
    {
        if (this.forceName != null)
        {
            if (this.forceName.IsEmpty)
            {
                return LocalizationUtility.GetEnemyName(this.enemyName); /* tail */
            }
            else if (this.forceName == null)
            {
            }
            else
            {
                return this.forceName.GetLocalizedString(); /* tail */
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x383BD0 VA: 0x180383BD0
    public int GetGold()
    {
        return 1;
    }
    // RVA: 0x383C40 VA: 0x180383C40
    public int GetXp()
    {
        return this.xp;
    }
    // RVA: 0x383B20 VA: 0x180383B20
    public int GetEliteXp()
    {
        int num1 = this.xp;
        RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
        float real1 = (float)(num1) * XpUtility.eliteEnemyXpMultiplier;
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real2 = Math.Round(real1);
        return (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue);
    }
    // RVA: 0x383BE0 VA: 0x180383BE0
    public float GetKnockback()
    {
        return 3.0f;
    }
    // RVA: 0x383B10 VA: 0x180383B10
    public float GetDamage()
    {
        return (float)(this.damage);
    }
    // RVA: 0x383C50 VA: 0x180383C50
    public EnemyData() : base()
    {
        this.rendererScale = 1.0f;
        this.colliderRadius = 0.5f;
        this.colliderCenter.x = Vector3.zero.x;
        this.colliderCenter.y = Vector3.zero.y;
        float real1 = Vector3.zero.z;
        Vector3 vector31 = Vector3.zero;
        this.colliderCenter.z = real1;
        this.hp = 20;
        this.damage = 5;
        this.mass = 40.0f;
        this.speed = 5.0f;
        this.teleportCooldown = 20.0f;
        this.xp = 1;
        this.canBeElite = true;
        this.canBeExecuted = true;
        this.maxSuckTime = 15.0f;
        this.creditCost = 1.0f;
    }
}
