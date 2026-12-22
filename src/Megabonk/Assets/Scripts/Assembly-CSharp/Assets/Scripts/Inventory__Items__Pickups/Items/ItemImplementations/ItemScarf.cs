// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5669

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemScarf : ItemBase
    {
        [global::System.NonSerialized] public float damageAddPerAmount; // 0x30
        [global::System.NonSerialized] public float damageAdd; // 0x34
        [global::System.NonSerialized] public float lastValueSet; // 0x38
        // RVA: 0x463E10 VA: 0x180463E10 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.damageAddPerAmount;
            this.damageAdd = real1;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                if (myPlayer2.playerMovement == null)
                {
                    PlayerMovement playerMovement1 = myPlayer2.playerMovement;
                }
                else
                {
                    bool flag2 = myPlayer2.playerMovement.grounded;
                    this.UpdateDamage(flag2);
                    return;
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
        // RVA: 0x463E00 VA: 0x180463E00
        public void OnGroundedChange(bool grounded)
        {
            this.UpdateDamage(grounded); return;
        }
        // RVA: 0x463F10 VA: 0x180463F10
        public void UpdateDamage(bool grounded)
        {
            float real1 = (grounded) ? 0f : this.damageAdd;
            if (!(float.IsNaN(real1) || float.IsNaN(this.lastValueSet)))
            {
                if (real1 == this.lastValueSet || float.IsNaN(real1) || float.IsNaN(this.lastValueSet))
                {
                    return;
                }
            }
            this.lastValueSet = real1;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modification = real1;
            statModifier1.stat = EStat.DamageMultiplier;
            statModifier1.modifyType = EStatModifyType.Addition;
            this.SetStat(statModifier1);
        }
        // RVA: 0x463FB0 VA: 0x180463FB0
        public ItemScarf(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damageAddPerAmount = 0.5f;
        }
        // RVA: 0x463CD0 VA: 0x180463CD0 Slot: 4
        public override void Init()
        {
            Action<bool> action11 = PlayerMovement.A_Grounded;
            Action<bool> action12 = new Action<bool>(this.OnGroundedChange);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_Grounded = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_Grounded = null;
            }
        }
        // RVA: 0x463A70 VA: 0x180463A70 Slot: 5
        public override void Cleanup()
        {
            Action<bool> action11 = PlayerMovement.A_Grounded;
            Action<bool> action12 = new Action<bool>(this.OnGroundedChange);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_Grounded = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_Grounded = null;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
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
        // RVA: 0x463BA0 VA: 0x180463BA0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.damageAddPerAmount * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            return dictionary21;
        }
    }
}
