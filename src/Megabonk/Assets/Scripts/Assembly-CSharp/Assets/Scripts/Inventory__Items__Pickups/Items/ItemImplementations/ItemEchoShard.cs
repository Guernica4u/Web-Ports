using UnityEngine;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5629

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemEchoShard : ItemBase
    {
        public static float chancePerAmount; // static @0x0
        public float chance; // 0x30
        // RVA: 0x4557C0 VA: 0x1804557C0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ItemEchoShard).TypeHandle);
            float real1 = (float)(this.amount) * ItemEchoShard.chancePerAmount;
            this.chance = real1;
        }
        // RVA: 0x455740 VA: 0x180455740
        public int GetExtraShards()
        {
            return this.chance > MyRandom.random.NextDouble() ? 1 : 0;
        }
        // RVA: 0x438590 VA: 0x180438590
        public ItemEchoShard(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x4555B0 VA: 0x1804555B0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                RuntimeHelpers.RunClassConstructor(typeof(ItemEchoShard).TypeHandle);
                float real1 = ItemEchoShard.chancePerAmount * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("+{0}%", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj9 = dictionary21;
                        if (obj9 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString != null)
                        {
                            string text2 = localizedString.GetLocalizedString(objectArray1);
                            return text2;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x455830 VA: 0x180455830
        static ItemEchoShard()
        {
            ItemEchoShard.chancePerAmount = 0.12f;
        }
    }
}
