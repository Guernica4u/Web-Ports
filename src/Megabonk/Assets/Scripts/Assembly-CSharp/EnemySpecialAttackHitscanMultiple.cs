using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4701

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EnemySpecialAttackHitscanMultiple : EnemySpecialAttackPrefab
{
    public float delayBetweenAttacks; // 0x50
    public int numToSpawn; // 0x54
    [global::System.NonSerialized] public int numSpawned; // 0x58
    public float maxRange; // 0x5c
    public Vector3 attackOffset; // 0x60
    public float randomPositionRadius; // 0x6c
    // RVA: 0x48E1B0 VA: 0x18048E1B0 Slot: 4
    public override void Init()
    {
        this.numSpawned = 0;
        EnemySpecialAttackHitscanMultiple._DoAttack_d__7 obj3 = (global::EnemySpecialAttackHitscanMultiple._DoAttack_d__7)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EnemySpecialAttackHitscanMultiple._DoAttack_d__7));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)); return;
    }
    // RVA: 0x48E140 VA: 0x18048E140
    public IEnumerator DoAttack()
    {
        EnemySpecialAttackHitscanMultiple._DoAttack_d__7 obj3 = (global::EnemySpecialAttackHitscanMultiple._DoAttack_d__7)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::EnemySpecialAttackHitscanMultiple._DoAttack_d__7));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x48E230 VA: 0x18048E230
    public void SpawnHitEffect(Vector3 pos, Vector3 dir)
    {
        GameObject effect = this.GetEffectPrefab();
        if (effect != null)
        {
            effect.SetActive(true);
            effect.transform.position = pos;
            effect.transform.rotation = Quaternion.LookRotation(dir);
        }
        if (Physics.SphereCast(new Ray(pos, dir.normalized), this.__field_specialAttack.attackRadius, out RaycastHit hit, this.maxRange, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 5f, dir, false, "Enemy", (DcFlags)3, EDamageEffect.None, null);
            if (this.eAttack == EEnemyAttack.PoisonSpikeProjectiles)
                MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numToSpawn) this.ReturnToPool();
    }
    // RVA: 0x48E5A0 VA: 0x18048E5A0
    public EnemySpecialAttackHitscanMultiple() : base()
    {
        this.delayBetweenAttacks = 0.08f;
        this.numToSpawn = 20;
        this.maxRange = 999.0f;
        this.randomPositionRadius = 25.0f;
    }

    public sealed partial class __c__DisplayClass7_0
    {
        public Vector3 startPos; // 0x10
        public Vector3 dir; // 0x1c
        public EnemySpecialAttackHitscanMultiple __4__this; // 0x28
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass7_0() : base()
        {
        }
        // RVA: 0x4A4230 VA: 0x1804A4230
        public void _DoAttack_b__0()
        {
            unsafe
            {
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                var obj1 = this.dir.x;
                float real1 = this.dir.z;
                var obj2 = this.startPos.x;
                float real2 = this.startPos.z;
                float real3 = this.dir.x;
                float real4 = this.dir.y;
                float real5 = this.startPos.x;
                float real6 = this.startPos.y;
                float real7 = this.dir.x;
                float real8 = this.dir.y;
                float real9 = this.startPos.x;
                float real10 = this.startPos.y;
                (this.__4__this).SpawnHitEffect(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 });
                return;
            }
        }
    }

    // iterator state machine for DoAttack (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoAttack_d__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public EnemySpecialAttackHitscanMultiple __4__this; // 0x20
        public int _i_5__2; // 0x28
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
        // RVA: 0x4A10E0 VA: 0x1804A10E0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            unsafe
            {
                int num4;
                int num1 = this.__1__state;
                if (num1 == 0)
                {
                    goto L_1804a159e;
                }
                if (num1 == 1)
                {
                    goto L_1804a15a0;
                }
                object obj15 = num1;
                goto L_1804a15a1;
                L_1804a15a0:
                this._i_5__2 = this._i_5__2 + 1;
                L_1804a1182:
                this.__1__state = -1;
                if (this.__4__this != null)
                {
                    goto L_1804a15a2;
                }
                EnemySpecialAttackHitscanMultiple enemySpecialAttackHitscanMultiple1 = this.__4__this;
                L_1804a159d:
                throw new NullReferenceException();
                L_1804a15a2:
                int num2 = (this.__4__this).numToSpawn;
                if (this._i_5__2 >= num2)
                {
                    EnemySpecialAttackHitscanMultiple enemySpecialAttackHitscanMultiple2 = this.__4__this;
                    obj15 = num2;
                }
                else
                {
                    object obj29;
                    float real19;
                    float real20;
                    float real21;
                    float real22;
                    float real23;
                    float real24;
                    float real25;
                    EnemySpecialAttackHitscanMultiple enemySpecialAttackHitscanMultiple3 = this.__4__this;
                    EnemySpecialAttackHitscanMultiple.__c__DisplayClass7_0 obj19 = new EnemySpecialAttackHitscanMultiple.__c__DisplayClass7_0();
                    if (obj19 == null)
                    {
                        throw new NullReferenceException();
                    }
                    obj19.__4__this = enemySpecialAttackHitscanMultiple3;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform1 = myPlayer1.transform;
                    if (transform1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.z;
                    float real3 = vector31.z;
                    float real4 = vector31.y;
                    float real5 = vector31.x;
                    float real6 = vector31.x;
                    float real7 = vector31.y;
                    RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                    if (MyRandom.random == null)
                    {
                        throw new NullReferenceException();
                    }
                    double real8 = MyRandom.random.NextDouble();
                    if ((0.4f >= (float)(real8)) == true)
                    {
                        float real9;
                        float real10;
                        float real11;
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Transform transform2 = myPlayer2.transform;
                        if (transform2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        vector31 = transform2.position;
                        EnemySpecialAttack enemySpecialAttack1 = enemySpecialAttackHitscanMultiple3.__field_specialAttack;
                        if (enemySpecialAttack1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer3.playerMovement == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real12 = vector31.z;
                        float real13 = vector31.y;
                        float real14 = vector31.x;
                        float real15 = enemySpecialAttack1.attackChargeTime;
                        vector31 = myPlayer3.playerMovement.GetVelocity();
                        real19 = real15;
                        real20 = vector31.z;
                        real21 = vector31.y;
                        real22 = vector31.x;
                        real23 = real15 * vector31.x + real14;
                        real24 = real15 * vector31.y + real13;
                        real25 = real15 * vector31.z + real12;
                    }
                    else if (((0.8f) >= ((float)(real8))) == false)
                    {
                        real23 = real5;
                        float real26 = (float)(real8);
                        real24 = real4;
                        real25 = real3;
                    }
                    else
                    {
                        MyPlayer myPlayer4 = MyPlayer.Instance;
                        if (myPlayer4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Transform transform3 = myPlayer4.transform;
                        if (transform3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        vector31 = transform3.position;
                        float real27 = vector31.x;
                        float real28 = vector31.y;
                        float real29 = vector31.z;
                        vector31 = UnityEngine.Random.insideUnitSphere;
                        real19 = enemySpecialAttackHitscanMultiple3.randomPositionRadius;
                        real20 = vector31.z;
                        real21 = vector31.y;
                        real22 = vector31.x;
                        real23 = real19 * vector31.x + real27;
                        real24 = real19 * vector31.y + real28;
                        real25 = real19 * vector31.z + real29;
                    }
                    if (enemySpecialAttackHitscanMultiple3.enemy == null)
                    {
                        throw new NullReferenceException();
                    }
                    vector31 = enemySpecialAttackHitscanMultiple3.enemy.GetHeadPosition();
                    float real30 = vector31.x;
                    float real31 = vector31.x + enemySpecialAttackHitscanMultiple3.attackOffset.x;
                    obj19.startPos.x = real31;
                    float real32 = vector31.y;
                    float real33 = vector31.y + enemySpecialAttackHitscanMultiple3.attackOffset.y;
                    obj19.startPos.y = real33;
                    float real34 = vector31.z;
                    float real35 = vector31.z + enemySpecialAttackHitscanMultiple3.attackOffset.z;
                    obj19.startPos.z = real35;
                    real1 = real25 - real35;
                    Vector3 vector32 = new Vector3 { x = real23 - real31, y = real24 - real33, z = real25 - real35 };
                    vector31 = vector32.normalized;
                    float real37 = obj19.startPos.x;
                    float real38 = vector31.x;
                    float real39 = vector31.x;
                    float real40 = obj19.startPos.y;
                    float real41 = vector31.y;
                    float real42 = vector31.y;
                    obj19.dir.x = real38;
                    obj19.dir.y = real41;
                    float real43 = obj19.startPos.z;
                    float real44 = vector31.z;
                    obj19.dir.z = real44;
                    float real45 = enemySpecialAttackHitscanMultiple3.maxRange;
                    Action action1 = new Action(obj19._DoAttack_b__0);
                    real1 = real44;
                    var obj23 = obj19.startPos.x;
                    bool flag1 = (enemySpecialAttackHitscanMultiple3).CreateWarningHitscan(new Vector3 { x = real37, y = real40, z = real43 }, new Vector3 { x = real38, y = real41, z = real44 }, real45, action1);
                    if (!flag1)
                    {
                        obj15 = flag1;
                        var obj41 = obj19.startPos.x;
                    }
                    else
                    {
                        IEnumerator enumerator1 = enemySpecialAttackHitscanMultiple3.WaitForSecondsCustom(enemySpecialAttackHitscanMultiple3.delayBetweenAttacks);
                        this.__2__current = enumerator1;
                        this.__1__state = 1;
                        num4 = 1;
                        var obj43 = obj19.startPos.x;
                        return unchecked((byte)(num4)) != 0;
                    }
                }
                L_1804a15a1:
                num4 = 0;
                return unchecked((byte)(num4)) != 0;
                L_1804a159e:
                this._i_5__2 = num1;
                goto L_1804a1182;
            }
        }
        // RVA: 0x4A15B0 VA: 0x1804A15B0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
