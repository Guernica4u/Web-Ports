// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5676

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemSpeedBoi : ItemBase
    {
        [global::System.NonSerialized] public float damageMultiplierDuringFreeze; // 0x30
        [global::System.NonSerialized] public float duration; // 0x34
        [global::System.NonSerialized] public float durationPerAmount; // 0x38
        [global::System.NonSerialized] public float normalCooldown; // 0x3c
        [global::System.NonSerialized] public float slowdownReadyAtTime; // 0x40
        public static Action A_Slowdown; // static @0x0
        [global::System.NonSerialized] public float slowdownHpRatio; // 0x44
        // RVA: 0x466F90 VA: 0x180466F90
        public ItemSpeedBoi(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damageMultiplierDuringFreeze = 2.0f;
            this.durationPerAmount = 2.0f;
            this.normalCooldown = 10.0f;
            this.slowdownHpRatio = 0.5f;
        }
        // RVA: 0x4667A0 VA: 0x1804667A0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnTakeDamage);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action action1 = MyTime.A_TimeScaleChange;
            Action action2 = new Action(this.RefreshTimeScale);
            Delegate delegate2 = Delegate.Combine(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_TimeScaleChange = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_TimeScaleChange = null;
            }
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(this.ResetStats);
            Delegate delegate3 = Delegate.Combine(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
        }
        // RVA: 0x4662D0 VA: 0x1804662D0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnTakeDamage);
            Delegate delegate1 = Delegate.Remove(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action action1 = MyTime.A_TimeScaleChange;
            Action action2 = new Action(this.RefreshTimeScale);
            Delegate delegate2 = Delegate.Remove(action1, action2);
            if (delegate2 != null)
            {
                Action action = delegate2 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_TimeScaleChange = action;
                Action action3 = delegate2 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_TimeScaleChange = null;
            }
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(this.ResetStats);
            Delegate delegate3 = Delegate.Remove(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
        }
        // RVA: 0x466CA0 VA: 0x180466CA0
        public void RefreshTimeScale()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.__field_timeScale;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            if ((0.01f > (global::WebPort.Raw.Abs(real1 - 1.0f))) == false)
            {
                return;
            }
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.stat = EStat.DamageMultiplier;
            statModifier1.modification = 1.0f;
            statModifier1.modifyType = EStatModifyType.Multiplication;
            this.SetStat(statModifier1);
        }
        // RVA: 0x466AE0 VA: 0x180466AE0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real2;
            float real1 = (float)(this.amount) * this.durationPerAmount + 8.0f;
            if ((1.0f > real1) == true)
            {
                real2 = 1.0f;
            }
            else if ((real1 > 15.0f) == true)
            {
                real2 = 15.0f;
            }
            else
            {
                float real3 = (float)(this.amount) * this.durationPerAmount + 8.0f;
                this.duration = real1;
                return;
            }
            float real4 = (float)(this.amount) * this.durationPerAmount + 8.0f;
            this.duration = real2;
        }
        // RVA: 0x466B20 VA: 0x180466B20
        public void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
        {
            unsafe
            {
                if (ph != null)
                {
                    int num1 = ph.GetCombinedHp();
                    int num2 = ph.GetCombinedMaxHp();
                    float real1 = (float)(num1) / (float)(num2);
                    if ((this.slowdownHpRatio > real1) == false)
                    {
                        float real2 = (float)(num2);
                        float real3 = this.slowdownHpRatio;
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real4 = this.slowdownReadyAtTime;
                    if ((real4 > MyTime.time) == true)
                    {
                        return;
                    }
                    this.slowdownReadyAtTime = MyTime.time + this.duration + this.normalCooldown;
                    MyTime.SetTimeScale(0.3f, this.duration);
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 != null)
                    {
                        statModifier1.stat = EStat.DamageMultiplier;
                        statModifier1.modification = this.damageMultiplierDuringFreeze;
                        statModifier1.modifyType = EStatModifyType.Multiplication;
                        this.SetStat(statModifier1);
                        Action action1 = ItemSpeedBoi.A_Slowdown;
                        if (action1 == null)
                        {
                            return;
                        }
                        action1.Invoke();
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x466E60 VA: 0x180466E60
        public void Slowdown()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = this.slowdownReadyAtTime;
                if ((real1 > MyTime.time) == true)
                {
                    return;
                }
                this.slowdownReadyAtTime = MyTime.time + this.duration + this.normalCooldown;
                MyTime.SetTimeScale(0.3f, this.duration);
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.stat = EStat.DamageMultiplier;
                statModifier1.modification = this.damageMultiplierDuringFreeze;
                statModifier1.modifyType = EStatModifyType.Multiplication;
                this.SetStat(statModifier1);
                Action action1 = ItemSpeedBoi.A_Slowdown;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x466DE0 VA: 0x180466DE0
        public void ResetStats()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.stat = EStat.DamageMultiplier;
            statModifier1.modification = 1.0f;
            statModifier1.modifyType = EStatModifyType.Multiplication;
            this.SetStat(statModifier1); return;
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
        // RVA: 0x466610 VA: 0x180466610 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.MaxHealth);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.slowdownHpRatio * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            float real3 = this.damageMultiplierDuringFreeze;
            object obj8 = (object)(real3);
            string text4 = string.Format("{0}x", obj8);
            dictionary21.Add("value2", text4);
            return dictionary21;
        }
    }
}
