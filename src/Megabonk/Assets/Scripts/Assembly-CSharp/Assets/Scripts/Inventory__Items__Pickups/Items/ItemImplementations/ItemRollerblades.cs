// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5668

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemRollerblades : ItemBase
    {
        [global::System.NonSerialized] public float cap; // 0x30
        [global::System.NonSerialized] public float maxAttackSpeedPerAmount; // 0x34
        [global::System.NonSerialized] public float updateStatsInterval; // 0x38
        [global::System.NonSerialized] public float nextUpdateTime; // 0x3c
        // RVA: 0x463890 VA: 0x180463890 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.cap = (float)(this.amount) * this.maxAttackSpeedPerAmount;
        }
        // RVA: 0x463A50 VA: 0x180463A50
        public ItemRollerblades(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.maxAttackSpeedPerAmount = 0.4f;
            this.updateStatsInterval = 0.25f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x4638B0 VA: 0x1804638B0 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            this.nextUpdateTime = MyTime.time + this.updateStatsInterval;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.playerMovement == null)
                {
                    var obj8 = myPlayer1.playerMovement;
                }
                else
                {
                    float real2 = myPlayer1.playerMovement.GetSpeedHorizontal();
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        float real5;
                        float real3 = real2 / myPlayer2.__field_baseMovementSpeed - 1.0f;
                        float real4;
                        if ((0f > real3) == true)
                        {
                            real4 = 0.0f;
                        }
                        else if (((real3) > (this.cap)) == false)
                        {
                            real5 = this.cap;
                            real4 = real3;
                        }
                        else
                        {
                            real5 = this.cap;
                            real4 = this.cap;
                        }
                        float real6 = (float)(this.amount);
                        StatModifier statModifier1 = new StatModifier();
                        if (statModifier1 != null)
                        {
                            statModifier1.modifyType = EStatModifyType.Flat;
                            statModifier1.stat = EStat.AttackSpeed;
                            statModifier1.modification = real6 * real4;
                            this.SetStat(statModifier1);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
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
        // RVA: 0x463760 VA: 0x180463760 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.AttackSpeed);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.maxAttackSpeedPerAmount * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            return dictionary21;
        }
    }
}
