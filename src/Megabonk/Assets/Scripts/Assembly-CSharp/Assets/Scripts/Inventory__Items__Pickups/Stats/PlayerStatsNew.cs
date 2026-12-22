using UnityEngine;
using Assets.Scripts._Data;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5576

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class PlayerStatsNew
    {
        public Dictionary<EStat, float> stats; // 0x10
        public Dictionary<EStat, float> rawStats; // 0x18
        public Dictionary<EStat, StatComponents> statValuesMap; // 0x20
        [global::System.NonSerialized] public PlayerInventory playerInventory; // 0x28
        public static Action<EStat> A_StatUpdate; // static @0x0
        [global::System.NonSerialized] public HashSet<EStat> queuedUpdateStats; // 0x30
        [global::System.NonSerialized] public Dictionary<EStat, HashSet<EShopItem>> statToShopItems; // 0x38
        [global::System.NonSerialized] public bool ignoreShopItems; // 0x40
        [global::System.NonSerialized] public List<EStat> statsToUpdateBuffer; // 0x48
        // RVA: 0x4477B0 VA: 0x1804477B0
        public PlayerStatsNew(PlayerInventory inventory, bool ignoreShopItems = false)
        {
            this.queuedUpdateStats = new HashSet<EStat>();
            this.statsToUpdateBuffer = new List<EStat>();
            this.ignoreShopItems = ignoreShopItems;
            this.playerInventory = inventory;
            this.stats = new Dictionary<EStat, float>();
            this.rawStats = new Dictionary<EStat, float>();
            this.statValuesMap = new Dictionary<EStat, StatComponents>();
            this.statToShopItems = new Dictionary<EStat, HashSet<EShopItem>>();
            foreach (EStat s in Enum.GetValues(typeof(EStat)))
            {
                this.stats.Add(s, GetBaseValue(s));
                this.rawStats.Add(s, GetBaseValue(s));
                this.statToShopItems[s] = new HashSet<EShopItem>();
                this.statValuesMap[s] = new StatComponents();
            }
            foreach (EStat s in Enum.GetValues(typeof(EStat))) this.UpdateStat(s);
            PlayerStatusEffects.A_StatusModifiedStat += this.QueueUpdateStat;
            TomeInventory.A_TomeUpgrade += this.QueueUpdateStatTome;
            StatInventory.A_StatsChanged += this.QueueUpdateStat;
            ItemInventory.A_StatsChanged += this.QueueUpdateStat;
            PassiveAbility.A_StatModified += this.QueueUpdateStat;
        }
        // RVA: 0x445B80 VA: 0x180445B80
        public void OnDestroy()
        {
            Action<EStat> action11 = PlayerStatusEffects.A_StatusModifiedStat;
            Action<EStat> action12 = new Action<EStat>(this.QueueUpdateStat);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<EStat> action13 = delegate1 as Action<EStat>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatusEffects.A_StatusModifiedStat = action13;
                Action<EStat> action14 = delegate1 as Action<EStat>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatusEffects.A_StatusModifiedStat = null;
            }
            Action<ETome, EStat> action21 = TomeInventory.A_TomeUpgrade;
            Action<ETome, EStat> action22 = new Action<ETome, EStat>(this.QueueUpdateStatTome);
            Delegate delegate2 = Delegate.Remove(action21, action22);
            if (delegate2 != null)
            {
                Action<ETome, EStat> action23 = delegate2 as Action<ETome, EStat>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                TomeInventory.A_TomeUpgrade = action23;
                Action<ETome, EStat> action24 = delegate2 as Action<ETome, EStat>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TomeInventory.A_TomeUpgrade = null;
            }
            Action<EStat> action15 = StatInventory.A_StatsChanged;
            Action<EStat> action16 = new Action<EStat>(this.QueueUpdateStat);
            Delegate delegate3 = Delegate.Remove(action15, action16);
            if (delegate3 != null)
            {
                Action<EStat> action17 = delegate3 as Action<EStat>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                StatInventory.A_StatsChanged = action17;
                Action<EStat> action18 = delegate3 as Action<EStat>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                StatInventory.A_StatsChanged = null;
            }
            Action<EStat> action19 = ItemInventory.A_StatsChanged;
            Action<EStat> action110 = new Action<EStat>(this.QueueUpdateStat);
            Delegate delegate4 = Delegate.Remove(action19, action110);
            if (delegate4 != null)
            {
                Action<EStat> action111 = delegate4 as Action<EStat>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_StatsChanged = action111;
                Action<EStat> action112 = delegate4 as Action<EStat>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_StatsChanged = null;
            }
            Action<EStat> action113 = PassiveAbility.A_StatModified;
            Action<EStat> action114 = new Action<EStat>(this.QueueUpdateStat);
            Delegate delegate5 = Delegate.Remove(action113, action114);
            if (delegate5 != null)
            {
                Action<EStat> action115 = delegate5 as Action<EStat>;
                if (action115 == null)
                {
                    throw new InvalidCastException();
                }
                PassiveAbility.A_StatModified = action115;
                Action<EStat> action116 = delegate5 as Action<EStat>;
                if (action116 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PassiveAbility.A_StatModified = null;
            }
        }
        // RVA: 0x445910 VA: 0x180445910
        public void Tick()
        {
            this.TryPopStatUpdatesQueue(); return;
        }
        // RVA: 0x446100 VA: 0x180446100
        public void TryPopStatUpdatesQueue()
        {
            HashSet<EStat> hashSet11;
            if (this.queuedUpdateStats == null)
            {
                hashSet11 = this.queuedUpdateStats;
            }
            else
            {
                if (this.queuedUpdateStats.Count <= 0)
                {
                    HashSet<EStat> hashSet12 = this.queuedUpdateStats;
                    return;
                }
                List<EStat> list11 = this.statsToUpdateBuffer;
                if (list11 == null)
                {
                    hashSet11 = this.queuedUpdateStats;
                }
                else
                {
                    global::WebPort.Raw.L(list11)._version += 1;
                    global::WebPort.Raw.L(list11)._size = 0;
                    List<EStat> list12 = this.statsToUpdateBuffer;
                    if (list12 == null)
                    {
                        hashSet11 = this.queuedUpdateStats;
                    }
                    else
                    {
                        list12.AddRange(this.queuedUpdateStats);
                        if (this.queuedUpdateStats == null)
                        {
                            var obj7 = this.queuedUpdateStats;
                        }
                        else
                        {
                            this.queuedUpdateStats.Clear();
                            List<EStat> list13 = this.statsToUpdateBuffer;
                            if (list13 != null)
                            {
                                long num1;
                                var __e9569_0 = list13.GetEnumerator();
                                ;
                                ;
                                num1 = 0;
                                object obj13 = null;
                                try
                                {
                                    while (true)
                                    {
                                        if (!((bool)__e9569_0.MoveNext()))
                                        {
                                            break;
                                        }
                                        this.UpdateStat(__e9569_0.Current);
                                    }
                                }
                                catch (System.Exception __ex)
                                {
                                    object obj14 = null;
                                    throw;
                                }
                                object obj15 = null;
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x445910 VA: 0x180445910
        public void ForceUpdateStats()
        {
            this.TryPopStatUpdatesQueue(); return;
        }
        // RVA: 0x446040 VA: 0x180446040
        public void QueueUpdateStatTome(ETome eTome, EStat stat)
        {
            if (this.queuedUpdateStats == null)
            {
                throw new NullReferenceException();
            }
            this.queuedUpdateStats.Add(stat); return;
        }
        // RVA: 0x4460A0 VA: 0x1804460A0
        public void QueueUpdateStat(EStat stat)
        {
            if (this.queuedUpdateStats == null)
            {
                throw new NullReferenceException();
            }
            this.queuedUpdateStats.Add(stat); return;
        }
        // RVA: 0x446290 VA: 0x180446290
        public void UpdateStat(EStat stat)
        {
            float start = GetBaseValue(stat), flat = 0f, add = 0f, mult = 1f;
            PlayerInventory inv = this.playerInventory;
            foreach (StatModifier m in inv.characterData.statModifiers) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.tomeInventory.statToTomes.TryGetValue(stat, out HashSet<ETome> tomes))
                foreach (ETome t in tomes) Apply(inv.tomeInventory.tomeUpgrade[t], stat, ref flat, ref add, ref mult);
            foreach (ItemBase item in inv.itemInventory.items.Values)
                if (item.statModifiers.TryGetValue(stat, out StatModifiersContainer c)) foreach (StatModifier m in c.GetModifiers()) Apply(m, stat, ref flat, ref add, ref mult);
            foreach (StatusEffect effect in inv.statusEffects.statusEffects.Values)
                foreach (StatModifier m in effect.modifiers) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.statInventory.permanentChanges.TryGetValue(stat, out List<StatModifier> permanent)) foreach (StatModifier m in permanent) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.statInventory.temporaryChanges.TryGetValue(stat, out List<TemporaryStat> temporary)) foreach (TemporaryStat t in temporary) Apply(t.modifier, stat, ref flat, ref add, ref mult);
            foreach (StatModifier m in inv.statInventory.movingStats.Values) Apply(m, stat, ref flat, ref add, ref mult);
            if (inv.passiveAbility != null && inv.passiveAbility.statModifiers.TryGetValue(stat, out StatModifiersContainer p)) foreach (StatModifier m in p.GetModifiers()) Apply(m, stat, ref flat, ref add, ref mult);

            float v = (start + flat) * (1f + add) * mult;
            this.rawStats[stat] = v;
            if (stat == EStat.MaxHealth) v = Mathf.Clamp(v, 1f, 2.1474836e9f);
            else if (stat == EStat.Armor) v = v / (v + 0.75f) * 0.999f;
            else if (stat == EStat.Evasion) v = v / (v + 1f) * 0.999f;
            this.stats[stat] = v;
            StatComponents parts = this.statValuesMap[stat];
            parts.__field_baseValue = start + flat;
            parts.__field_additiveValue = 1f + add;
            parts.__field_multiplicativeValue = mult;
            PlayerStatsNew.A_StatUpdate?.Invoke(stat);
        }
        // RVA: 0x445810 VA: 0x180445810
        public void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
        {
            if (modifier == null)
            {
                throw new NullReferenceException();
            }
            if (modifier.modifyType == EStatModifyType.Flat)
            {
                float real1 = modifier.GetModificationTotal(amount);
                float real2 = real1 + flatValues;
                flatValues = real2;
                return;
            }
            if (modifier.modifyType == EStatModifyType.Addition)
            {
                float real3 = modifier.GetModificationTotal(amount);
                float real4 = real3 + additionValues;
                additionValues = real4;
                return;
            }
            if (modifier.modifyType == EStatModifyType.Multiplication)
            {
                float real5 = modifier.GetModificationTotal(amount);
                float real6 = real5 * multiplicationValues;
                multiplicationValues = real6;
            }
        }
        // RVA: 0x4458A0 VA: 0x1804458A0
        public float CheckFinalValue(EStat stat, float value)
        {
            float real2;
            if (unchecked((int)(stat)) != 0)
            {
                if (stat != EStat.Armor)
                {
                    float real1 = stat != EStat.Evasion ? value : value / (value + 1.0f) * 0.999f;
                    real2 = real1;
                    return real1;
                }
                return value / (value + 0.75f) * 0.999f;
            }
            if ((1.0f > value) == true)
            {
                real2 = 1.0f;
                return real2;
            }
            if ((value > 2.1474836e+09f) == true)
            {
                real2 = 2.1474836e+09f;
                return real2;
            }
            return value;
        }
        // RVA: 0x445920 VA: 0x180445920
        public static float GetBaseValue(EStat stat)
        {
            switch ((int)stat)
            {
                case 0: return 100f;
                case 1: return 10f;
                case 5: case 18: return 0.01f;
                case 26: return 7f;
                case 29: return 5f;
                case 8: case 9: case 10: case 11: case 12: case 15: case 19: case 20: case 21: case 22: case 23: case 24: case 25:
                case 31: case 32: case 33: case 34: case 39: case 40: case 41:
                case 48: case 49: case 50: case 51: case 52: case 53: case 54: case 55: case 56: return 1f;
                default: return 0f;
            }
        }
        // RVA: 0x445A40 VA: 0x180445A40
        public float GetStat(EStat stat)
        {
            float real2;
            if (this.stats == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.stats[stat];
            if (unchecked((int)(stat)) != 0)
            {
                if (stat != EStat.Projectiles)
                {
                    if (stat != EStat.ProjectileBounces)
                    {
                        real2 = real1;
                        return real1;
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                double real3 = Math.Floor((double)(real1));
                return (float)((real3 >= -2147483648d && real3 < 2147483648d ? unchecked((int)real3) : int.MinValue));
            }
            real2 = (real1 > 1.0f ? real1 : 1.0f);
            return real2;
        }
        // RVA: 0x4459E0 VA: 0x1804459E0
        public float GetRawStat(EStat stat)
        {
            if (this.rawStats == null)
            {
                throw new NullReferenceException();
            }
            return this.rawStats[stat];
        }
        // RVA: 0x445B20 VA: 0x180445B20
        public float GetUnclampedStat(EStat stat)
        {
            if (this.stats == null)
            {
                throw new NullReferenceException();
            }
            return this.stats[stat];
        }
    }
}
