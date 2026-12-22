using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4705

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EnemySpecialAttackManyRandom : EnemySpecialAttackPrefab
{
    public bool grounded; // 0x50
    public bool predictive = true; // 0x51
    public int circles = 4; // 0x54
    [global::System.NonSerialized] public int numToSpawn; // 0x58
    [global::System.NonSerialized] public int numSpawned; // 0x5c
    public float delayBetweenCircles; // 0x60
    public float margin; // 0x64
    // RVA: 0x48E640 VA: 0x18048E640 Slot: 4
    public override void Init()
    {
        this.numToSpawn = 0;
        this.numSpawned = 0;
        EnemySpecialAttackManyRandom._DoAttack_d__8 obj3 = (global::EnemySpecialAttackManyRandom._DoAttack_d__8)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EnemySpecialAttackManyRandom._DoAttack_d__8));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)); return;
    }
    // RVA: 0x48E5D0 VA: 0x18048E5D0
    public IEnumerator DoAttack()
    {
        EnemySpecialAttackManyRandom._DoAttack_d__8 obj3 = (global::EnemySpecialAttackManyRandom._DoAttack_d__8)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EnemySpecialAttackManyRandom._DoAttack_d__8));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x48E6C0 VA: 0x18048E6C0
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
            if (this.eAttack == EEnemyAttack.PoisonSpikes)
                MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numToSpawn) this.ReturnToPool();
    }
    // RVA: 0x48EA40 VA: 0x18048EA40
    public EnemySpecialAttackManyRandom() : base()
    {
        this.delayBetweenCircles = 0.2f;
        this.margin = 1.0f;
    }

    public sealed partial class __c__DisplayClass8_0
    {
        public EnemySpecialAttackManyRandom __4__this; // 0x10
        public Vector3 playerPos; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass8_0() : base()
        {
        }
        // RVA: 0x4A4290 VA: 0x1804A4290
        public void _DoAttack_b__0()
        {
            unsafe
            {
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                var obj1 = this.playerPos.x;
                float real1 = this.playerPos.z;
                float real2 = this.playerPos.x;
                float real3 = this.playerPos.y;
                float real4 = this.playerPos.x;
                float real5 = this.playerPos.y;
                (this.__4__this).SpawnHitEffect(new Vector3 { x = real2, y = real3, z = real1 });
                return;
            }
        }
    }

    public sealed partial class __c__DisplayClass8_1
    {
        public Vector3 pos; // 0x10
        public EnemySpecialAttackManyRandom.__c__DisplayClass8_0 CS___8__locals1; // 0x20
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass8_1() : base()
        {
        }
        // RVA: 0x4A42D0 VA: 0x1804A42D0
        public void _DoAttack_b__1()
        {
            unsafe
            {
                if (this.CS___8__locals1 != null)
                {
                    EnemySpecialAttackManyRandom enemySpecialAttackManyRandom1 = (this.CS___8__locals1).__4__this;
                    if (enemySpecialAttackManyRandom1 != null)
                    {
                        var obj2 = this.pos.x;
                        float real1 = this.pos.z;
                        float real2 = this.pos.x;
                        float real3 = this.pos.y;
                        float real4 = this.pos.x;
                        float real5 = this.pos.y;
                        enemySpecialAttackManyRandom1.SpawnHitEffect(new Vector3 { x = real2, y = real3, z = real1 });
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
    }

    // iterator state machine for DoAttack (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoAttack_d__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public EnemySpecialAttackManyRandom __4__this; // 0x20
        public EnemySpecialAttackManyRandom.__c__DisplayClass8_0 __8__1; // 0x28
        public float _step_5__2; // 0x30
        public int _i_5__3; // 0x34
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
        public _DoAttack_d__8(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4A1630 VA: 0x1804A1630 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                EnemySpecialAttackManyRandom self = this.__4__this;
                EnemySpecialAttackManyRandom.__c__DisplayClass8_0 display = new EnemySpecialAttackManyRandom.__c__DisplayClass8_0();
                this.__8__1 = display;
                display.__4__this = self;
                display.playerPos = MyPlayer.Instance.transform.position;
                if (self.predictive) display.playerPos += MyPlayer.Instance.playerMovement.GetVelocity() * self.__field_specialAttack.attackChargeTime;
                if (self.grounded)
                {
                    RaycastHit[] hits = Physics.RaycastAll(display.playerPos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                    if (hits.Length != 0) display.playerPos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                }
                self.CreateWarningSphere(display.playerPos, display._DoAttack_b__0);
                self.numToSpawn++;
                this.__2__current = self.WaitForSecondsCustom(self.delayBetweenCircles);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                EnemySpecialAttackManyRandom self = this.__4__this;
                this._step_5__2 = self.__field_specialAttack.attackRadius * 2f + self.margin;
                this._i_5__3 = 1;
            }
            else if (state == 2)
            {
                this._i_5__3++;
                this.__1__state = -1;
            }
            else
            {
                return false;
            }
            EnemySpecialAttackManyRandom owner = this.__4__this;
            if (this._i_5__3 > owner.circles) return false;
            float radius = (float)this._i_5__3 * this._step_5__2;
            int count = Math.Max(1, (int)Math.Ceiling((double)(radius * 6.2831855f / this._step_5__2)));
            for (int i = 0; i < count; i++)
            {
                EnemySpecialAttackManyRandom.__c__DisplayClass8_1 display2 = new EnemySpecialAttackManyRandom.__c__DisplayClass8_1();
                display2.CS___8__locals1 = this.__8__1;
                float angle = ((float)i / (float)count + (float)i / (float)count) * Mathf.PI;
                display2.pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius + display2.CS___8__locals1.playerPos;
                if (owner.grounded)
                {
                    RaycastHit[] hits = Physics.RaycastAll(display2.pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                    if (hits.Length != 0) display2.pos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                }
                owner.CreateWarningSphere(display2.pos, display2._DoAttack_b__1);
                owner.numToSpawn++;
            }
            this.__2__current = owner.WaitForSecondsCustom(owner.delayBetweenCircles);
            this.__1__state = 2;
            return true;
        }
        // RVA: 0x4A2020 VA: 0x1804A2020 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
