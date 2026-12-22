using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4708

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EnemySpecialAttackPrefabMulti : EnemySpecialAttackPrefab
{
    public bool grounded = true; // 0x50
    public int numLines = 1; // 0x54
    public int degreesBetweenLines = 30; // 0x58
    public int numHits = 5; // 0x5c
    public float hitsSpacingMultiplier; // 0x60
    public float delayBetweenHits; // 0x64
    [global::System.NonSerialized] public int numSpawned; // 0x68
    // RVA: 0x48EAD0 VA: 0x18048EAD0 Slot: 4
    public override void Init()
    {
        this.numSpawned = 0;
        this.attackEffectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        this.StartCoroutine(this.DoAttack());
    }
    // RVA: 0x48EA60 VA: 0x18048EA60
    public IEnumerator DoAttack()
    {
        EnemySpecialAttackPrefabMulti._DoAttack_d__7 obj3 = (global::EnemySpecialAttackPrefabMulti._DoAttack_d__7)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EnemySpecialAttackPrefabMulti._DoAttack_d__7));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x48EBF0 VA: 0x18048EBF0
    public void SpawnHitEffect(Vector3 pos)
    {
        GameObject effect = this.GetEffectPrefab();
        if (effect != null)
        {
            effect.transform.position = pos;
            effect.SetActive(true);
            effect.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        }
        if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numHits * this.numLines) this.ReturnToPool();
    }
    // RVA: 0x48EF20 VA: 0x18048EF20
    public EnemySpecialAttackPrefabMulti() : base()
    {
        this.hitsSpacingMultiplier = 1.0f;
        this.delayBetweenHits = 0.3f;
    }

    public sealed partial class __c__DisplayClass7_0
    {
        public Vector3 pos; // 0x10
        public EnemySpecialAttackPrefabMulti __4__this; // 0x20
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass7_0() : base()
        {
        }
        // RVA: 0x4A41F0 VA: 0x1804A41F0
        public void _DoAttack_b__0()
        {
            unsafe
            {
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                var obj1 = this.pos.x;
                float real1 = this.pos.z;
                float real2 = this.pos.x;
                float real3 = this.pos.y;
                float real4 = this.pos.x;
                float real5 = this.pos.y;
                (this.__4__this).SpawnHitEffect(new Vector3 { x = real2, y = real3, z = real1 });
                return;
            }
        }
    }

    // iterator state machine for DoAttack (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoAttack_d__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public EnemySpecialAttackPrefabMulti __4__this; // 0x20
        public List<Vector3>[] _positionsList_5__2; // 0x28
        public int _i_5__3; // 0x30
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoAttack_d__7(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4A07B0 VA: 0x1804A07B0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                EnemySpecialAttackPrefabMulti self = this.__4__this;
                Vector3 feet = self.enemy.GetFeetPosition();
                Vector3 direction = (MyPlayer.Instance.transform.position - feet).normalized;
                this._positionsList_5__2 = new List<Vector3>[self.numHits];
                for (int i = 0; i < self.numHits; i++) this._positionsList_5__2[i] = new List<Vector3>();

                float spacing = self.__field_specialAttack.attackRadius * 2f;
                float startAngle = (float)((1 - self.numLines) * self.degreesBetweenLines) * 0.5f;
                for (int line = 0; line < self.numLines; line++)
                {
                    Quaternion rotation = Quaternion.Euler(0f, (float)(line * self.degreesBetweenLines) + startAngle, 0f);
                    Vector3 lineDir = rotation * direction;
                    Vector3 lineStart = feet + lineDir * self.__field_specialAttack.attackRadius;
                    for (int hit = 0; hit < self.numHits; hit++)
                    {
                        Vector3 pos = lineDir * ((float)hit * spacing * self.hitsSpacingMultiplier) + lineStart;
                        if (self.grounded)
                        {
                            RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                            if (hits.Length != 0) pos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                        }
                        this._positionsList_5__2[hit].Add(pos);
                    }
                }
                this._i_5__3 = 0;
            }
            else if (state == 1)
            {
                this.__1__state = -1;
                this._i_5__3++;
            }
            else
            {
                return false;
            }
            if (this._i_5__3 >= this.__4__this.numHits) return false;
            foreach (Vector3 position in this._positionsList_5__2[this._i_5__3])
            {
                EnemySpecialAttackPrefabMulti.__c__DisplayClass7_0 display = new EnemySpecialAttackPrefabMulti.__c__DisplayClass7_0();
                display.__4__this = this.__4__this;
                display.pos = position;
                this.__4__this.CreateWarningSphere(display.pos, display._DoAttack_b__0);
            }
            this.__2__current = this.__4__this.WaitForSecondsCustom(this.__4__this.delayBetweenHits);
            this.__1__state = 1;
            return true;
        }
        // RVA: 0x4A15F0 VA: 0x1804A15F0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
