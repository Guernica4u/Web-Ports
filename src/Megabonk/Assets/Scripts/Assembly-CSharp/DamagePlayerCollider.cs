using System.Collections.Generic;
using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4694

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DamagePlayerCollider : MonoBehaviour
{
    public float knockbackForce; // 0x20
    public float damage; // 0x24
    public float refreshTime; // 0x28
    [global::System.NonSerialized] public float readyAtTime; // 0x2c
    // RVA: 0x48BD10 VA: 0x18048BD10
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        if (this.readyAtTime > MyTime.time) return;
        Vector3 direction = (collision.transform.position - this.transform.position + Vector3.up * 0.25f).normalized;
        MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(this.damage, this.knockbackForce, direction, false, "Cactus", DcFlags.None, EDamageEffect.None, null);
        this.readyAtTime = MyTime.time + this.refreshTime;
    }
    // RVA: 0x48BFE0 VA: 0x18048BFE0
    public DamagePlayerCollider() : base()
    {
        this.knockbackForce = 10.0f;
        this.damage = 2.0f;
        this.refreshTime = 0.5f;
        {} return;
    }
}
