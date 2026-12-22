using System.Collections.Generic;
using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4712

using Assets.Scripts.Actors;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ExplodeEnemyTrigger : MonoBehaviour
{
    public float radius; // 0x20
    // RVA: 0x491620 VA: 0x180491620
    public void Start()
    {
        Collider[] colliders = Physics.OverlapSphere(this.transform.position, this.radius, (int)GameManager.Instance.whatIsEnemy);
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider collider = colliders[i];
            if (collider.gameObject.layer != LayerMask.NameToLayer("Enemy")) continue;
            if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
            float distance = Vector3.Distance(collider.transform.position, this.transform.position);
            float falloff = Mathf.Clamp((distance - 1f) / this.radius, 0.3f, 1f);
            DamageContainer dc = new DamageContainer(0f, "ExplodeEnemyTrigger (Bug probably)");
            dc.direction = (collider.transform.position - this.transform.position).normalized + Vector3.up * 0.4f;
            dc.knockback = (1f - falloff) * 60f;
            enemy.enemyMovement.Knockback(dc);
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ExplodeEnemyTrigger() : base()
    {
        {} return;
    }
}
