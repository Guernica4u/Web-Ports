using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5594

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public abstract partial class ItemBase
    {
        [global::System.NonSerialized] public string damageSource; // 0x10
        public int amount; // 0x18
        [global::System.NonSerialized] public ItemInventory itemInventoryRef; // 0x20
        public Dictionary<EStat, StatModifiersContainer> statModifiers; // 0x28
        public static Action<ItemBase> A_ItemAdded; // static @0x0
        public static Action<ItemBase> A_ItemRemoved; // static @0x8
        // RVA: 0x438BB0 VA: 0x180438BB0
        public ItemBase(ItemInventory itemInventoryRef) : base()
        {
            Dictionary<EStat, StatModifiersContainer> dictionary21 = new Dictionary<EStat, StatModifiersContainer>();
            this.statModifiers = dictionary21;
            this.itemInventoryRef = itemInventoryRef;
        }
        // RVA: 0x4389B0 VA: 0x1804389B0
        public void SetStat(StatModifier statModifier)
        {
            if (this.itemInventoryRef == null) return;
            if (!this.statModifiers.TryGetValue(statModifier.stat, out StatModifiersContainer container))
            {
                container = new StatModifiersContainer();
                container.statContainers ??= new Dictionary<EStatModifyType, StatModifier>();
                this.statModifiers.Add(statModifier.stat, container);
            }
            container.statContainers[statModifier.modifyType] = statModifier;
            ItemInventory.A_StatsChanged?.Invoke(statModifier.stat);
        }
        // RVA: 0x4387C0 VA: 0x1804387C0
        public void AddAmount()
        {
            unsafe
            {
                int num1 = unchecked((int)(this.amount));
                int num2 = unchecked((int)(num1 + 1));
                this.amount = num2;
                this.OnInitOrAmountChanged();
                Action<ItemBase> action11 = ItemBase.A_ItemAdded;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(this);
                return;
            }
        }
        // RVA: 0x438940 VA: 0x180438940
        public void RemoveAmount()
        {
            unsafe
            {
                int num1 = unchecked((int)(this.amount));
                int num2 = unchecked((int)(num1 - 1));
                this.amount = num2;
                this.OnInitOrAmountChanged();
                Action<ItemBase> action11 = ItemBase.A_ItemRemoved;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(this);
                return;
            }
        }
        public abstract void Init();
        public abstract void Cleanup();
        public abstract void OnInitOrAmountChanged();
        public abstract void Tick();
        public abstract void PreAttack(DamageContainer dc, StatComponents itemAttackModifier);
        public abstract void ProcOnHitEffects(DamageContainer dc);
        public abstract bool HasOnHitEffectProc();
        public abstract bool HasPreAttackProc();
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
        public virtual void LateFixedUpdate()
        {
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 13
        public virtual Dictionary<string, object> GetLocalizationKeys()
        {
            return null;
        }
        // RVA: 0x438830 VA: 0x180438830 Slot: 14
        public virtual string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = this.GetLocalizationKeys();
                if (dictionary21 != null)
                {
                    int num1 = dictionary21.Count;
                    if (num1 != 0)
                    {
                        object[] objectArray1 = new object[1];
                        if (objectArray1 != null)
                        {
                            var obj7 = dictionary21;
                            if (obj7 == null)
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
                    else if (localizedString != null)
                    {
                        return localizedString.GetLocalizedString(); /* tail */
                    }
                }
                else if (localizedString != null)
                {
                    return localizedString.GetLocalizedString(); /* tail */
                }
                throw new NullReferenceException();
            }
        }
    }
}
