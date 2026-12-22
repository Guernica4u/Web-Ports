// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5773

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{

    public partial class DebuffBloodmark : EnemyDebuff
    {
        public const float defaultDuration = 4.0f;
        [global::System.NonSerialized] public int stacks; // 0x20
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer dc; // 0x28
        [global::System.NonSerialized] public float baseDamageMultiplier; // 0x30
        [global::System.NonSerialized] public float damage; // 0x34
        [global::System.NonSerialized] public bool isDone; // 0x38
        [global::System.NonSerialized] public bool isSubscribed; // 0x39
        // RVA: 0x38CFE0 VA: 0x18038CFE0 Slot: 6
        public override int GetStacks()
        {
            return this.stacks;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void MyTick()
        {
        }
        // RVA: 0x38CFF0 VA: 0x18038CFF0
        public float GetDamage()
        {
            return this.damage;
        }
        // RVA: 0x4A65F0 VA: 0x1804A65F0 Slot: 5
        public override void AddStacks(int numStacks)
        {
            this.stacks = this.stacks + numStacks;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj8;
                int num1 = this.stacks;
                float real1 = myPlayer1.baseDamage;
                float real2 = this.baseDamageMultiplier;
                float real3 = PlayerStats.GetStat(EStat.DamageMultiplier);
                float real4 = real3 * (real2 * real1 * (float)(num1));
                this.damage = real4;
                if (this.enemy == null)
                {
                    obj8 = this.enemy;
                    float real5 = (float)(num1);
                }
                else
                {
                    if (((real4) >= (this.enemy.__field_hp)) == false)
                    {
                        Enemy enemy1 = this.enemy;
                        float real6 = (float)(num1);
                        return;
                    }
                    this.__field_ticksLeft = 0;
                    this.isDone = true;
                    DamageContainer damageContainer1 = this.dc;
                    RuntimeHelpers.RunClassConstructor(typeof(DebuffBloodmark).TypeHandle);
                    if (damageContainer1 != null)
                    {
                        object obj11;
                        damageContainer1.Reuse(0f, DebuffBloodmark.damageSource);
                        if (this.dc == null)
                        {
                            obj11 = this.dc;
                        }
                        else
                        {
                            float real7 = this.damage;
                            this.dc.damage = real7;
                            if (this.dc == null)
                            {
                                obj11 = this.dc;
                            }
                            else
                            {
                                Enemy enemy2 = this.enemy;
                                this.dc.enemy = enemy2;
                                if (this.dc == null)
                                {
                                    obj8 = this.dc;
                                }
                                else
                                {
                                    this.dc.damageEffect = EDamageEffect.Bloodmark;
                                    if (this.enemy == null)
                                    {
                                        obj8 = this.dc;
                                        obj11 = this.enemy;
                                    }
                                    else
                                    {
                                        this.enemy.DamageFromPlayerOther(this.dc);
                                        this.stacks = 0;
                                        this.damage = 0.0f;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A6780 VA: 0x1804A6780 Slot: 8
        public override EDebuff GetDebuffType()
        {
            return unchecked((EDebuff)(64));
        }
        // RVA: 0x4A69A0 VA: 0x1804A69A0 Slot: 9
        public override void OnRemove(bool fromDeath)
        {
            int num1;
            object obj11;
            object obj9;
            if (this.isSubscribed)
            {
                goto L_1804a6a9b;
            }
            L_1804a6a9a:
            if (!(this.stacks > 0))
            {
                num1 = 1;
                int num3 = (fromDeath ? 1 : 0) | num1;
                if ((num3) != 0)
                {
                    return;
                }
                if (this.dc == null)
                {
                    obj11 = this.dc;
                }
                else
                {
                    float real2 = this.damage;
                    this.dc.damage = real2;
                    if (this.dc == null)
                    {
                        obj11 = this.dc;
                    }
                    else
                    {
                        Enemy enemy1 = this.enemy;
                        this.dc.enemy = enemy1;
                        if (this.dc == null)
                        {
                            obj9 = this.dc;
                        }
                        else
                        {
                            this.dc.damageEffect = EDamageEffect.Bloodmark;
                            if (this.enemy == null)
                            {
                                obj9 = this.dc;
                                obj11 = this.enemy;
                            }
                            else
                            {
                                this.enemy.DamageFromPlayerOther(this.dc);
                                return;
                            }
                        }
                    }
                }
            }
            else if (this.enemy == null)
            {
                obj9 = this.enemy;
            }
            else
            {
                Enemy enemy2 = this.enemy;
                num1 = ((0f >= this.enemy.__field_hp) == true ? 1 : 0);
                int num2 = (fromDeath ? 1 : 0) | num1;
                if ((num2) != 0)
                {
                    return;
                }
                if (this.dc == null)
                {
                    obj11 = this.dc;
                }
                else
                {
                    float real1 = this.damage;
                    this.dc.damage = real1;
                    if (this.dc == null)
                    {
                        obj11 = this.dc;
                    }
                    else
                    {
                        Enemy enemy3 = this.enemy;
                        this.dc.enemy = enemy3;
                        if (this.dc == null)
                        {
                            obj9 = this.dc;
                        }
                        else
                        {
                            this.dc.damageEffect = EDamageEffect.Bloodmark;
                            if (this.enemy == null)
                            {
                                obj9 = this.dc;
                                obj11 = this.enemy;
                            }
                            else
                            {
                                this.enemy.DamageFromPlayerOther(this.dc);
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_1804a6a9b:
            if (this.enemy == null)
            {
                Enemy enemy4 = this.enemy;
            }
            else
            {
                Enemy enemy5 = this.enemy;
                Action<Enemy, DamageContainer> action21 = this.enemy.A_DamageNonStatic;
                Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
                Delegate delegate1 = Delegate.Remove(action21, action22);
                if (delegate1 != null)
                {
                    Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                    if (action23 == null)
                    {
                        throw new InvalidCastException();
                    }
                    enemy5.A_DamageNonStatic = action23;
                    Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                    if (action24 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    enemy5.A_DamageNonStatic = null;
                }
                this.isSubscribed = false;
                goto L_1804a6a9a;
            }
            L_1804a6a9c:
            throw new NullReferenceException();
        }
        // RVA: 0x4A6790 VA: 0x1804A6790 Slot: 10
        public override void OnAdded()
        {
            if (this.isSubscribed)
            {
                return;
            }
            this.isDone = false;
            this.isSubscribed = true;
            if (this.enemy == null)
            {
                throw new NullReferenceException();
            }
            Enemy enemy1 = this.enemy;
            Action<Enemy, DamageContainer> action21 = enemy1.A_DamageNonStatic;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                enemy1.A_DamageNonStatic = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                enemy1.A_DamageNonStatic = null;
            }
        }
        // RVA: 0x4A68B0 VA: 0x1804A68B0
        public void OnEnemyDamaged(Enemy e, DamageContainer dc)
        {
            object obj6;
            Enemy enemy1 = this.enemy;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (e != enemy1)
            {
                return;
            }
            if (this.enemy == null)
            {
                obj6 = this.enemy;
            }
            else
            {
                Enemy enemy2;
                bool flag2 = (0f >= this.enemy.__field_hp) == false;
                if ((0f >= this.enemy.__field_hp) != false)
                {
                    enemy2 = this.enemy;
                    return;
                }
                if (this.enemy.isDyingNextFrame)
                {
                    enemy2 = this.enemy;
                    return;
                }
                if (e == null)
                {
                    obj6 = this.enemy;
                }
                else
                {
                    if (((this.damage) >= (e.__field_hp)) == false)
                    {
                        enemy2 = this.enemy;
                        float real1 = this.damage;
                        return;
                    }
                    if (e.debuffsToRemove == null)
                    {
                        obj6 = e.debuffsToRemove;
                        float real2 = this.damage;
                    }
                    else
                    {
                        var obj8 = (e.debuffsToRemove.Add((global::Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff)(64)));
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A6990 VA: 0x1804A6990 Slot: 11
        public override void OnRefresh()
        {
            if (this.isDone)
            {
                this.__field_ticksLeft = 0;
            }
        }
        // RVA: 0x4A6B50 VA: 0x1804A6B50 Slot: 12
        public override void OnResetState()
        {
            this.stacks = 0;
            this.damage = 0.0f;
            this.isDone = false;
        }
        // RVA: 0x4A6BF0 VA: 0x1804A6BF0
        public DebuffBloodmark() : base()
        {
            unsafe
            {
                string text1 = DebuffBloodmark.damageSource;
                DamageContainer damageContainer1 = (global::Assets.Scripts.Actors.DamageContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.DamageContainer));
                damageContainer1.damageSource = text1;
                damageContainer1.procCoefficient = 0.0f;
                damageContainer1.direction.x = default;
                damageContainer1.direction.y = default;
                { damageContainer1.direction.z = default; damageContainer1.damage = default; }
                damageContainer1.crit = false;
                damageContainer1.knockback = 0.0f;
                damageContainer1.enemy = null;
                damageContainer1.damageEffect = EDamageEffect.None;
                damageContainer1.element = EElement.Neutral;
                damageContainer1.damageBlockedByArmor = 0;
                damageContainer1.isExecute = false;
                damageContainer1.canProcJoe = false;
                this.dc = damageContainer1;
                this.baseDamageMultiplier = 0.75f;
            }
        }
        // RVA: 0x4A6B60 VA: 0x1804A6B60
        static DebuffBloodmark()
        {
            Type type1 = typeof(EDebuff);
            string text1 = (EDebuff.Bloodmark).ToString();
            DebuffBloodmark.damageSource = text1;
        }
    }
}
