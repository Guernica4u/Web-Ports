// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5774

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{

    public partial class DebuffFire : EnemyDebuff
    {
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer dc; // 0x20
        [global::System.NonSerialized] public bool canDamage; // 0x28
        // RVA: 0x384720 VA: 0x180384720 Slot: 6
        public override int GetStacks()
        {
            return 0;
        }
        // RVA: 0x4A7E80 VA: 0x1804A7E80 Slot: 7
        public override void MyTick()
        {
            bool flag1 = this.canDamage;
            this.canDamage = !flag1;
            if (flag1)
            {
                return;
            }
            DamageContainer damageContainer1 = this.dc;
            RuntimeHelpers.RunClassConstructor(typeof(DebuffFire).TypeHandle);
            if (damageContainer1 != null)
            {
                damageContainer1.Reuse(0f, DebuffFire.damageSource);
                DamageContainer damageContainer2 = this.dc;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    float real1 = myPlayer1.baseDamage;
                    float real2 = PlayerStats.GetStat(EStat.DamageMultiplier);
                    float real3 = real2 * (real1 * 0.85f);
                    if (damageContainer2 != null)
                    {
                        object obj8;
                        damageContainer2.damage = real3;
                        if (this.dc == null)
                        {
                            obj8 = this.dc;
                        }
                        else
                        {
                            object obj10;
                            Enemy enemy1 = this.enemy;
                            this.dc.enemy = enemy1;
                            if (this.dc == null)
                            {
                                obj10 = this.dc;
                            }
                            else
                            {
                                this.dc.damageEffect = EDamageEffect.Fire;
                                if (this.dc == null)
                                {
                                    obj10 = this.dc;
                                }
                                else
                                {
                                    this.dc.element = EElement.Fire;
                                    if (this.enemy == null)
                                    {
                                        obj10 = this.dc;
                                        obj8 = this.enemy;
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
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A7DF0 VA: 0x1804A7DF0
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = myPlayer1.baseDamage;
            float real2 = PlayerStats.GetStat(EStat.DamageMultiplier);
            return real2 * (real1 * 0.85f);
        }
        // RVA: 0x4A7FF0 VA: 0x1804A7FF0 Slot: 12
        public override void OnResetState()
        {
            this.canDamage = false;
        }
        // RVA: 0x4203C0 VA: 0x1804203C0 Slot: 8
        public override EDebuff GetDebuffType()
        {
            return unchecked((EDebuff)(4));
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void OnRemove(bool fromDeath)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 10
        public override void OnAdded()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 11
        public override void OnRefresh()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void AddStacks(int numStacks)
        {
        }
        // RVA: 0x4A8090 VA: 0x1804A8090
        public DebuffFire() : base()
        {
            unsafe
            {
                string text1 = DebuffFire.damageSource;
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
            }
        }
        // RVA: 0x4A8000 VA: 0x1804A8000
        static DebuffFire()
        {
            Type type1 = typeof(EDebuff);
            string text1 = (EDebuff.Burn).ToString();
            DebuffFire.damageSource = text1;
        }
    }
}
