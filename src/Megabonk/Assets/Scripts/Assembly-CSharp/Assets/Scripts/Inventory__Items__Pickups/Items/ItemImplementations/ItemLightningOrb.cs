// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5656

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemLightningOrb : ItemBase
    {
        public float procChancePerAmount; // 0x30
        [global::System.NonSerialized] public float procChance; // 0x34
        [global::System.NonSerialized] public float stunChancePerAmount; // 0x38
        [global::System.NonSerialized] public float stunChance; // 0x3c
        [global::System.NonSerialized] public float baseRadius; // 0x40
        public float damageRatio; // 0x44
        public float damageRatioPerAmount; // 0x48
        [global::System.NonSerialized] public float foundEnemiesAtTime; // 0x4c
        [global::System.NonSerialized] public string damageSource; // 0x50
        [global::System.NonSerialized] public DamageContainer yepDc; // 0x58
        [global::System.NonSerialized] public List<int> availableIndexes; // 0x60
        [global::System.NonSerialized] public int numEnemies; // 0x68
        [global::System.NonSerialized] public Collider[] enemies; // 0x70
        // RVA: 0x460650 VA: 0x180460650
        public ItemLightningOrb(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.25f;
            this.stunChancePerAmount = 0.25f;
            this.baseRadius = 40.0f;
            this.damageRatio = 0.4f;
            this.damageRatioPerAmount = 0.4f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.LightningOrb).ToString();
            this.damageSource = text1;
            DamageContainer damageContainer1 = new DamageContainer(0f, "");
            this.yepDc = damageContainer1;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            int num3 = EnemyManager.maxNumEnemiesPooled;
            List<int> list11 = new List<int>(num3);
            this.availableIndexes = list11;
            Collider[] colliderArray1 = new Collider[0];
            this.enemies = colliderArray1;
        }
        // RVA: 0x460040 VA: 0x180460040 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 0.9f, 0.6f);
            this.procChance = real1;
            float real2 = StatScaling.HyperbolicScaling((float)(this.amount) * this.stunChancePerAmount, 0.9f, 0.6f);
            this.stunChance = real2;
            float real3 = (float)(this.amount) * this.damageRatioPerAmount;
            this.damageRatio = real3;
        }
        // RVA: 0x460580 VA: 0x180460580 Slot: 7
        public override void Tick()
        {
            if (this.availableIndexes == null)
            {
                throw new NullReferenceException();
            }
            global::WebPort.Raw.L(this.availableIndexes)._version += 1;
            global::WebPort.Raw.L(this.availableIndexes)._size = 0;
            this.numEnemies = -1;
        }
        // RVA: 0x4600C0 VA: 0x1804600C0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            object obj12;
            int num6;
            float real3;
            float real6;
            Assets.Scripts.Actors.Enemies.Enemy num1 = default;
            if (dc != null)
            {
                goto L_18046057a;
            }
            L_180460573:
            throw new NullReferenceException();
            L_18046057a:
            if (dc.element == EElement.Lightning)
            {
                goto L_18046057c;
            }
            L_1804601d0:
            if (!(ItemUtility.TryProc(dc.procCoefficient, this.procChance)))
            {
                return;
            }
            if (this.numEnemies == -1)
            {
                goto L_18046057e;
            }
            L_180460313:
            if (this.numEnemies != 0)
            {
                goto L_180460580;
            }
            return;
            L_180460580:
            if (this.availableIndexes != null)
            {
                goto L_180460582;
            }
            var obj9 = this.availableIndexes;
            throw new NullReferenceException();
            L_180460582:
            if (!(global::WebPort.Raw.L(this.availableIndexes)._size <= 0))
            {
                goto L_180460584;
            }
            var obj10 = this.availableIndexes;
            return;
            L_180460584:
            int num2 = global::WebPort.Raw.L(this.availableIndexes)._size;
            List<int> list11 = this.availableIndexes;
            int num3 = UnityEngine.Random.Range(0, num2) /* shared icall */;
            int num4 = list11[num3];
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            if (this.enemies != null)
            {
                goto L_180460586;
            }
            obj12 = this.enemies;
            throw new NullReferenceException();
            L_180460586:
            if (!(unchecked((uint)(unchecked((int)(unchecked((long)(int)(num4)))))) >= unchecked((uint)(this.enemies.Length))))
            {
                goto L_180460588;
            }
            object obj13 = this.enemies;
            L_180460579:
            throw new IndexOutOfRangeException();
            L_180460588:
            EnemyManager enemyManager1 = EnemyManager.Instance;
            if (enemyManager1 == null)
            {
                throw new NullReferenceException();
            }
            Collider collider1 = this.enemies[unchecked((long)(int)(num4))];
            if (!(enemyManager1.GetEnemy(collider1, out num1)))
            {
                return;
            }
            float real1 = PlayerStats.GetStat(EStat.SizeMultiplier);
            if (this.yepDc == null)
            {
                throw new NullReferenceException();
            }
            this.yepDc.Reuse(0f, this.damageSource);
            if (this.yepDc == null)
            {
                throw new NullReferenceException();
            }
            float real2 = this.damageRatio * dc.damage;
            this.yepDc.damage = real2;
            if (this.yepDc == null)
            {
                throw new NullReferenceException();
            }
            this.yepDc.element = EElement.Lightning;
            if (this.yepDc == null)
            {
                throw new NullReferenceException();
            }
            this.yepDc.enemy = num1;
            DamageContainer obj16;
            if (1 != 0)
            {
                obj16 = this.yepDc;
            }
            else
            {
                DamageContainer damageContainer1 = this.yepDc;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                obj16 = damageContainer1;
            }
            num6 = default;
            WeaponUtility.LightningStrike(num1, 0, obj16, real1 * 8.0f, num6);
            DamageContainer damageContainer2 = this.yepDc;
            if (ItemUtility.TryProc(1.0f, this.stunChance))
            {
                if (damageContainer2 == null)
                {
                    throw new NullReferenceException();
                }
                if (damageContainer2.enemy == null)
                {
                    throw new NullReferenceException();
                }
                num6 = 1;
                damageContainer2.enemy.AddDebuff(EDebuff.Stun, damageContainer2, 3.0f, 1);
            }
            if (num1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(num1.IsDeadOrDyingNextFrame()))
            {
                return;
            }
            if (this.availableIndexes == null)
            {
                throw new NullReferenceException();
            }
            int num7 = global::WebPort.Raw.L(this.availableIndexes)._size;
            if (num7 <= 0)
            {
                return;
            }
            if (unchecked((int)(unchecked((long)(int)(num4)))) >= num7)
            {
                return;
            }
            if (unchecked((int)(unchecked((long)(int)(num4)))) != (num7 - 0x1))
            {
                List<int> list12 = this.availableIndexes;
                int num8 = this.availableIndexes[(num7 - 0x1)];
                list12[unchecked((int)(unchecked((long)(int)(num4))))] = num8;
            }
            if (this.availableIndexes == null)
            {
                throw new NullReferenceException();
            }
            this.availableIndexes.RemoveAt((num7 - 0x1));
            return;
            goto L_18046057f;
            L_18046057e:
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
            float real7;
            if (1 != 0)
            {
                real3 = vector31.z;
                float real4 = vector31.y;
                float real5 = vector31.x;
                real6 = vector31.x;
                real7 = this.baseRadius;
            }
            else
            {
                float real8 = vector31.z;
                float real9 = vector31.y;
                float real10 = vector31.x;
                float real11 = vector31.x;
                float real12 = vector31.y;
                float real13 = this.baseRadius;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                real3 = real8;
                real6 = real11;
                real7 = real13;
            }
            Vector3 vector32 = vector31;
            num6 = 0;
            int num9 = EnemyTargeting.GetEnemiesInRadiusSafe(this, vector32, real7, out this.enemies);
            this.numEnemies = num9;
            if (this.availableIndexes == null)
            {
                throw new NullReferenceException();
            }
            global::WebPort.Raw.L(this.availableIndexes)._version += 1;
            global::WebPort.Raw.L(this.availableIndexes)._size = 0;
            if (this.numEnemies <= 0)
            {
                List<int> list13 = this.availableIndexes;
                goto L_180460313;
            }
            int num10 = 0;
            List<int> list14 = this.availableIndexes;
            while (true)
            {
                if (this.availableIndexes == null)
                {
                    obj12 = this.availableIndexes;
                    break;
                }
                object obj26 = null;
                int[] intArray1 = global::WebPort.Raw.L(this.availableIndexes)._items;
                global::WebPort.Raw.L(this.availableIndexes)._version += 1;
                if (intArray1 == null)
                {
                    obj12 = this.availableIndexes;
                    break;
                }
                int num11 = global::WebPort.Raw.L(this.availableIndexes)._size;
                long num12 = unchecked((long)(int)(num11));
                if (unchecked((uint)(unchecked((int)(num12)))) < unchecked((uint)(global::WebPort.Raw.L(this.availableIndexes)._items.Length)))
                {
                    int num13 = unchecked((int)(unchecked((long)(int)(num11)))) + 0x1;
                    global::WebPort.Raw.L(this.availableIndexes)._size = unchecked((int)(num12)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num12)))) >= unchecked((uint)(global::WebPort.Raw.L(this.availableIndexes)._items.Length)))
                    {
                        obj13 = this.availableIndexes;
                        throw new IndexOutOfRangeException();
                    }
                    intArray1[num12] = num10;
                    List<int> list15 = this.availableIndexes;
                }
                else
                {
                    this.availableIndexes.Add(num10);
                }
                if (!(num10 + 1 < this.numEnemies))
                {
                    goto L_180460313;
                }
                num10 += 1;
            }
            throw new NullReferenceException();
            L_18046057f:
            goto L_18046057d;
            L_18046057c:
            if (!(ItemUtility.TryProc(dc.procCoefficient, this.stunChance)))
            {
                goto L_1804601d0;
            }
            if (dc.enemy == null)
            {
                throw new NullReferenceException();
            }
            num6 = 1;
            dc.enemy.AddDebuff(EDebuff.Stun, dc, 3.0f, 1);
            goto L_1804601d0;
            L_18046057d: ;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x4605D0 VA: 0x1804605D0
        public void TryProcStun(DamageContainer dc, float overrideProcCoefficient = -1.0f)
        {
            float real1;
            object obj1;
            if (float.IsNaN(overrideProcCoefficient))
            {
                real1 = overrideProcCoefficient;
                if (!(ItemUtility.TryProc(real1, this.stunChance)))
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.enemy == null)
                    {
                        obj1 = dc.enemy;
                    }
                    else
                    {
                        dc.enemy.AddDebuff(EDebuff.Stun, dc, 3.0f, 1);
                        return;
                    }
                }
            }
            else if (!(overrideProcCoefficient == -1.0f || float.IsNaN(overrideProcCoefficient)))
            {
                real1 = overrideProcCoefficient;
                if (!(ItemUtility.TryProc(real1, this.stunChance)))
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.enemy == null)
                    {
                        obj1 = dc.enemy;
                    }
                    else
                    {
                        dc.enemy.AddDebuff(EDebuff.Stun, dc, 3.0f, 1);
                        return;
                    }
                }
            }
            else if (dc == null)
            {
            }
            else
            {
                real1 = dc.procCoefficient;
                if (!(ItemUtility.TryProc(real1, this.stunChance)))
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.enemy == null)
                    {
                        obj1 = dc.enemy;
                    }
                    else
                    {
                        dc.enemy.AddDebuff(EDebuff.Stun, dc, 3.0f, 1);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x45FF60 VA: 0x18045FF60 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.procChancePerAmount * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value1", text1);
            return dictionary21;
        }
    }
}
