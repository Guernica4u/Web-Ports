// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5757

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{

    [Serializable]
    public partial class EnemySpecialAttack : IComparer<EnemySpecialAttack>
    {
        public bool isEnabled = true; // 0x10
        public int priority; // 0x14
        public string attackName; // 0x18
        public GameObject attackPrefab; // 0x20
        public float attackChargeTime; // 0x28
        public float attackRadius; // 0x2c
        public float attackCooldown; // 0x30
        public float attackCooldownMax; // 0x34
        public float initialCooldown; // 0x38
        public float duration; // 0x3c
        public float nextSpecialAttackCooldown; // 0x40
        public float triggerDistance; // 0x44
        public float endLag; // 0x48
        public float damageMultiplier; // 0x4c
        // RVA: 0x471C40 VA: 0x180471C40
        public float GetDamage(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            float real1 = EnemyStats.GetDamage(enemy);
            return real1 * this.damageMultiplier;
        }
        // RVA: 0x471B60 VA: 0x180471B60 Slot: 4
        public int Compare(EnemySpecialAttack x, EnemySpecialAttack y)
        {
            if (x == y)
            {
                int num1 = 0;
                return num1;
            }
            if (y == null)
            {
                return 1;
            }
            if (x == null)
            {
                return -1;
            }
            int num2 = y.priority;
            int num3 = x.priority.CompareTo(num2);
            if (num3 != 0)
            {
                return num3;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
            if (MyRandom.random == null)
            {
                throw new NullReferenceException();
            }
            int num4 = MyRandom.random.Next(-1, 2);
            return num4;
        }
        // RVA: 0x471CA0 VA: 0x180471CA0
        public EnemySpecialAttack() : base()
        {
            this.attackChargeTime = 1.0f;
            this.attackRadius = 4.0f;
            this.attackCooldown = 5.0f;
            this.nextSpecialAttackCooldown = 3.0f;
            this.triggerDistance = 5.0f;
            this.endLag = 1.0f;
            this.damageMultiplier = 1.0f;
        }
    }
}
