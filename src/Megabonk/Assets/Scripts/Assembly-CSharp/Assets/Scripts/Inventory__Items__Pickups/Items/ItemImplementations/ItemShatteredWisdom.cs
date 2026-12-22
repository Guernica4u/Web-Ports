// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5670

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemShatteredWisdom : ItemBase
    {
        public static float damage; // static @0x0
        public static float procCoefficient; // static @0x4
        // RVA: 0x464010 VA: 0x180464010 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.amount;
            float real1 = myPlayer1.baseDamage;
            RuntimeHelpers.RunClassConstructor(typeof(ItemShatteredWisdom).TypeHandle);
            ItemShatteredWisdom.damage = (float)(num1) * real1;
        }
        // RVA: 0x463FC0 VA: 0x180463FC0
        public static float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ItemShatteredWisdom).TypeHandle);
            return ItemShatteredWisdom.damage;
        }
        // RVA: 0x438590 VA: 0x180438590
        public ItemShatteredWisdom(ItemInventory itemInventoryRef) : base(itemInventoryRef)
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
        // RVA: 0x4640D0 VA: 0x1804640D0
        static ItemShatteredWisdom()
        {
            ItemShatteredWisdom.procCoefficient = 0.5f;
        }
    }
}
