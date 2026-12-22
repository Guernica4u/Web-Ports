using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4717

using Assets.Scripts.Actors;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class KillEnemyTrigger : MonoBehaviour
{
    public float bossPercentage; // 0x20
    public float knockback; // 0x24
    public string customDamageSource; // 0x28
    public bool canOneshotRedGhost; // 0x30
    [global::System.NonSerialized] public float chanceToOneshotRedGhosts; // 0x34
    public bool isBossLamp; // 0x38
    // RVA: 0x499790 VA: 0x180499790
    public void OnTriggerEnter(Collider collider)
    {
        if (EnemyManager.Instance == null || !EnemyManager.Instance.GetEnemy(collider, out Enemy e) || e == null || !e.CanTakeDamage()) return;
        bool redGhost = !this.canOneshotRedGhost && (int)e.__field_enemyData.enemyName == 39;
        if (!e.IsBoss() && !(redGhost && UnityEngine.Random.Range(0f, 1f) > this.chanceToOneshotRedGhosts))
        {
            e.Kill(this.GetDamageSource());
            return;
        }
        var dc = new DamageContainer(0f, this.GetDamageSource());
        dc.damage = e.maxHp * this.bossPercentage;
        dc.enemy = e;
        dc.knockback = this.knockback;
        dc.direction = (e.transform.position - this.transform.position + Vector3.up).normalized;
        dc.flags = DcFlags.BypassAll;
        e.DamageExternal(dc);
        if (e.IsDead() && this.isBossLamp) MyAchievements.TryUnlock("a_bobsLantern");
    }
    // RVA: 0x499730 VA: 0x180499730
    public string GetDamageSource()
    {
        if (this.customDamageSource == string.Empty)
        {
            return "Unkown";
        }
        return this.customDamageSource;
    }
    // RVA: 0x499B30 VA: 0x180499B30
    public KillEnemyTrigger() : base()
    {
        this.bossPercentage = 0.15f;
        this.customDamageSource = string.Empty;
        this.canOneshotRedGhost = true;
        this.chanceToOneshotRedGhosts = 0.33f;
        {} return;
    }
}
