using System.Collections.Generic;
using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4748

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class WorldColliderTrigger : MonoBehaviour
{
    [global::System.NonSerialized] public float maxSlopeAngle; // 0x20
    // RVA: 0x4DA2F0 VA: 0x1804DA2F0
    public void OnCollisionStay(Collision collision)
    {
        if (collision.contacts.Length == 0) return;
        int layer = collision.gameObject.layer;
        if (layer != LayerMask.NameToLayer("Player") && layer != LayerMask.NameToLayer("Enemy")) return;
        if (collision.contactCount <= 0) return;
        ContactPoint[] contacts = collision.contacts;
        for (int i = 0; i < contacts.Length; i++)
        {
            if (!this.IsFloor(contacts[i].normal)) continue;
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                MyPlayer myPlayer = MyPlayer.Instance;
                Vector3 spawnPosition = SpawnPositions.GetEnemySpawnPositionAroundPoint(myPlayer.playerMovement.__field_lastGroundedPosition, 0f, 20f, 50, true, 5f);
                if (spawnPosition == SpawnPositions.INVALID_POS) return;
                MyPlayer.Instance.playerMovement.TeleportPlayerBackToBounds(spawnPosition);
                return;
            }
            if (collision.gameObject.layer != LayerMask.NameToLayer("Enemy")) return;
            if (EnemyManager.Instance.GetEnemy(collision.collider, out Enemy enemy))
            {
                enemy.TeleportToPlayer();
            }
            return;
        }
    }
    // RVA: 0x4DA280 VA: 0x1804DA280
    public bool IsFloor(Vector3 v)
    {
        float real1 = v.y;
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        return (0.075f > (global::WebPort.Raw.Abs(real1 - -1.0f))) == true;
    }
    // RVA: 0x4DA1F0 VA: 0x1804DA1F0
    public bool IsCeiling(Vector3 v)
    {
        unsafe
        {
            float real1 = v.z;
            var obj3 = v.x;
            Vector3 vector31 = Vector3.up;
            float real2 = vector31.z;
            float real3 = v.x;
            float real4 = v.y;
            float real5 = Vector3.up.x;
            float real6 = Vector3.up.y;
            float real7 = v.x;
            float real8 = v.y;
            Vector3 vector32 = Vector3.up;
            float real9 = Vector3.Angle(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 });
            return (this.maxSlopeAngle > real9) == true;
        }
    }
    // RVA: 0x4DA7D0 VA: 0x1804DA7D0
    public WorldColliderTrigger() : base()
    {
        this.maxSlopeAngle = 45.0f;
        {} return;
    }
}
