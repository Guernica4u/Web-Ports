using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5762

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{

    public partial class EnemySpecialAttackFollowing : EnemySpecialAttackPrefab
    {
        public bool grounded = true; // 0x50
        public bool predictive; // 0x51
        public float delayBetweenHits; // 0x54
        public int numHits; // 0x58
        [global::System.NonSerialized] public int numSpawned; // 0x5c
        // RVA: 0x4716D0 VA: 0x1804716D0 Slot: 4
        public override void Init()
        {
            this.numSpawned = 0;
            this.attackEffectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            this.StartCoroutine(this.DoAttack());
        }
        // RVA: 0x471660 VA: 0x180471660
        public IEnumerator DoAttack()
        {
            EnemySpecialAttackFollowing._DoAttack_d__5 obj3 = (global::Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations.EnemySpecialAttackFollowing._DoAttack_d__5)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations.EnemySpecialAttackFollowing._DoAttack_d__5));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4717F0 VA: 0x1804717F0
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
                float damage = EnemyStats.GetDamage(this.enemy) * this.__field_specialAttack.damageMultiplier;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
            }
            this.numSpawned++;
            if (this.numSpawned >= this.numHits) this.ReturnToPool();
        }
        // RVA: 0x471B40 VA: 0x180471B40
        public EnemySpecialAttackFollowing() : base()
        {
            this.delayBetweenHits = 0.4f;
            this.numHits = 8;
        }

        public sealed partial class __c__DisplayClass5_0
        {
            public Vector3 pos; // 0x10
            public EnemySpecialAttackFollowing __4__this; // 0x20
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass5_0() : base()
            {
            }
            // RVA: 0x48A2C0 VA: 0x18048A2C0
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
        public sealed partial class _DoAttack_d__5 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public EnemySpecialAttackFollowing __4__this; // 0x20
            public int _i_5__2; // 0x28
            public float _elapsed_5__3; // 0x2c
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
            public _DoAttack_d__5(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x489C30 VA: 0x180489C30 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                EnemySpecialAttackFollowing self = this.__4__this;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this._i_5__2 = 0;
                }
                else if (state == 1)
                {
                    this.__1__state = -1;
                    if (self.delayBetweenHits > this._elapsed_5__3)
                    {
                        this._elapsed_5__3 += MyTime.deltaTime;
                        this.__2__current = null;
                        this.__1__state = 1;
                        return true;
                    }
                    this._i_5__2++;
                }
                else
                {
                    return false;
                }
                while (true)
                {
                    if (this._i_5__2 >= self.numHits) return false;
                    EnemySpecialAttackFollowing.__c__DisplayClass5_0 display = new EnemySpecialAttackFollowing.__c__DisplayClass5_0();
                    display.__4__this = self;
                    Vector3 pos = MyPlayer.Instance.transform.position;
                    if (self.predictive) pos += MyPlayer.Instance.playerMovement.GetVelocity() * self.__field_specialAttack.attackChargeTime;
                    if (self.grounded)
                    {
                        RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                        pos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                    }
                    display.pos = pos;
                    self.CreateWarningSphere(pos, new Action(display._DoAttack_b__0));
                    this._elapsed_5__3 = 0f;
                    if (!(self.delayBetweenHits > this._elapsed_5__3))
                    {
                        this._i_5__2++;
                        continue;
                    }
                    this._elapsed_5__3 += MyTime.deltaTime;
                    this.__2__current = null;
                    this.__1__state = 1;
                    return true;
                }
            }
            // RVA: 0x48A150 VA: 0x18048A150 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
