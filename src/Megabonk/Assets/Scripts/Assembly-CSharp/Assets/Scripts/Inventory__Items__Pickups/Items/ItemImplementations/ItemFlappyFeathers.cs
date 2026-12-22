// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5632

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemFlappyFeathers : ItemBase
    {
        [global::System.NonSerialized] public float speedBoostPerAmount; // 0x30
        [global::System.NonSerialized] public float jumpHeightAdditionPerAmount; // 0x34
        [global::System.NonSerialized] public float speedBoost; // 0x38
        [global::System.NonSerialized] public int extraJumpsPerAmount; // 0x3c
        // RVA: 0x456B80 VA: 0x180456B80 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.stat = EStat.JumpHeight;
                statModifier1.modifyType = EStatModifyType.Addition;
                float real1 = (float)(this.amount) * this.jumpHeightAdditionPerAmount;
                statModifier1.modification = real1;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.modifyType = EStatModifyType.Flat;
                    statModifier2.stat = EStat.ExtraJumps;
                    int num1 = this.extraJumpsPerAmount;
                    int num2 = this.amount;
                    float real2 = (float)(num1 * num2);
                    statModifier2.modification = real2;
                    this.SetStat(statModifier2);
                    float real3 = (float)(this.amount) * this.speedBoostPerAmount;
                    this.speedBoost = real3;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x456C70 VA: 0x180456C70
        public void OnJumped(PlayerMovement pm)
        {
            if (pm != null)
            {
                Vector3 vector31 = pm.GetWishDir();
                float real1 = vector31.x;
                float real2 = vector31.z;
                float real3 = vector31.x;
                float real4 = vector31.y;
                float real5 = vector31.z;
                float real6 = vector31.x;
                float real7 = vector31.y;
                vector31 = VectorExtensions.XZVector(new Vector3 { x = real3, y = real4, z = real5 });
                real1 = vector31.x;
                real2 = vector31.z;
                float real8 = vector31.x;
                float real9 = vector31.y;
                float real10 = vector31.z;
                float real11 = vector31.x;
                float real12 = vector31.y;
                Vector3 vector32 = new Vector3 { x = real8, y = real9, z = real10 };
                vector31 = vector32.normalized;
                if (pm.rb == null)
                {
                    float real13 = vector31.z;
                    float real14 = vector31.y;
                    float real15 = vector31.x;
                    var obj12 = pm.rb;
                    float real16 = this.speedBoost * vector31.z;
                    float real17 = this.speedBoost * vector31.x;
                    float real18 = this.speedBoost * vector31.y;
                }
                else
                {
                    float real19 = vector31.z;
                    float real20 = vector31.y;
                    float real21 = vector31.x;
                    Rigidbody rigidbody1 = pm.rb;
                    float real22 = this.speedBoost * vector31.z;
                    float real23 = this.speedBoost * vector31.x;
                    float real24 = this.speedBoost * vector31.y;
                    vector31 = pm.rb.velocity;
                    real1 = real23 + vector31.x;
                    float real25 = real24 + vector31.y;
                    real2 = real22 + vector31.z;
                    float real26 = real22 + vector31.z;
                    float real27 = real23 + vector31.x;
                    float real28 = real24 + vector31.y;
                    float real29 = vector31.x;
                    float real30 = vector31.y;
                    float real31 = vector31.z;
                    rigidbody1.velocity = new Vector3 { x = real1, y = real25, z = real2 };
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x456A50 VA: 0x180456A50 Slot: 4
        public override void Init()
        {
            Action<PlayerMovement> action11 = PlayerMovement.A_Jumped;
            Action<PlayerMovement> action12 = new Action<PlayerMovement>(this.OnJumped);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<PlayerMovement> action13 = delegate1 as Action<PlayerMovement>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_Jumped = action13;
                Action<PlayerMovement> action14 = delegate1 as Action<PlayerMovement>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_Jumped = null;
            }
        }
        // RVA: 0x4567E0 VA: 0x1804567E0 Slot: 5
        public override void Cleanup()
        {
            Action<PlayerMovement> action11 = PlayerMovement.A_Jumped;
            Action<PlayerMovement> action12 = new Action<PlayerMovement>(this.OnJumped);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<PlayerMovement> action13 = delegate1 as Action<PlayerMovement>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_Jumped = action13;
                Action<PlayerMovement> action14 = delegate1 as Action<PlayerMovement>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_Jumped = null;
            }
        }
        // RVA: 0x456D80 VA: 0x180456D80
        public ItemFlappyFeathers(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.speedBoostPerAmount = 2.2f;
            this.jumpHeightAdditionPerAmount = 0.15f;
            this.extraJumpsPerAmount = 1;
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
        // RVA: 0x456910 VA: 0x180456910 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.ExtraJumps);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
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
                            return localizedString.GetLocalizedString(objectArray1); /* tail */
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
