using System.Linq;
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
using Assets.Scripts._Data.Tomes;
using Utility;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5598

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public partial class ItemInventory
    {
        public Dictionary<EItem, ItemBase> items; // 0x10
        public static Action<EStat> A_StatsChanged; // static @0x0
        public static Action<EItem> A_ItemAdded; // static @0x8
        public static Action<EItem, bool> A_ItemRemoved; // static @0x10
        [global::System.NonSerialized] public HashSet<EItem> itemsWithOnHitProcs; // 0x18
        [global::System.NonSerialized] public HashSet<EItem> itemsWithPreAttackProcs; // 0x20
        [global::System.NonSerialized] public List<EItem> itemsWithOnHitSorted; // 0x28
        [global::System.NonSerialized] public List<EItem> itemsSorted; // 0x30
        [global::System.NonSerialized] public Dictionary<EItem, string> itemToStringCache; // 0x38
        [global::System.NonSerialized] public DamageContainer postDamageDc; // 0x40
        // RVA: 0x443A90 VA: 0x180443A90
        public ItemInventory() : base()
        {
            Dictionary<EItem, ItemBase> dictionary21 = new Dictionary<EItem, ItemBase>();
            this.items = dictionary21;
            HashSet<EItem> hashSet11 = new HashSet<EItem>();
            this.itemsWithOnHitProcs = hashSet11;
            HashSet<EItem> hashSet12 = new HashSet<EItem>();
            this.itemsWithPreAttackProcs = hashSet12;
            List<EItem> list11 = new List<EItem>();
            this.itemsWithOnHitSorted = list11;
            List<EItem> list12 = new List<EItem>();
            this.itemsSorted = list12;
            Dictionary<EItem, string> dictionary22 = new Dictionary<EItem, string>();
            this.itemToStringCache = dictionary22;
            DamageContainer damageContainer1 = new DamageContainer(0f, "");
            this.postDamageDc = damageContainer1;
            Action action1 = LateFixedUpdate.A_LateUpdate;
            Action action2 = new Action(this.OnLateFixedUpdate);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                LateFixedUpdate.A_LateUpdate = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                LateFixedUpdate.A_LateUpdate = null;
            }
        }
        // RVA: 0x4421C0 VA: 0x1804421C0
        public void AddItem(EItem eItem)
        {
            if (Saves___Serialization.Progression.Challenges.ChallengesTracker.HasChallengeModifier("no_items")
                && eItem != EItem.CageKey && eItem != EItem.CryptKey) return;
            if (!this.items.TryGetValue(eItem, out ItemBase item))
            {
                item = ItemFactory.CreateItem(eItem, this);
                item.Init();
                this.items.Add(eItem, item);
            }
            item.amount++;
            item.OnInitOrAmountChanged();
            ItemBase.A_ItemAdded?.Invoke(item);
            if (!this.itemsSorted.Contains(eItem))
            {
                this.itemsSorted.Add(eItem);
                this.SortItems();
            }
            if (item.HasOnHitEffectProc() && this.itemsWithOnHitProcs.Add(eItem) && !this.itemsWithOnHitSorted.Contains(eItem))
            {
                this.itemsWithOnHitSorted.Add(eItem);
                this.SortOnHitItems();
            }
            if (item.HasPreAttackProc()) this.itemsWithPreAttackProcs.Add(eItem);
            A_ItemAdded?.Invoke(eItem);
        }
        // RVA: 0x442180 VA: 0x180442180
        public void AddItem(EItem eItem, int count) { for (int i = 0; i < count; i++) this.AddItem(eItem); }
        // RVA: 0x442870 VA: 0x180442870
        public ItemBase GetItem(EItem eItem)
        {
            if (this.items != null)
            {
                if (!(this.items.ContainsKey(eItem)))
                {
                    return null;
                }
                if (this.items != null)
                {
                    return this.items[eItem];
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x443000 VA: 0x180443000
        public void RemoveItem(EItem eItem, bool showEffect = true)
        {
            if (!this.items.TryGetValue(eItem, out ItemBase item)) return;
            item.amount--;
            item.OnInitOrAmountChanged();
            ItemBase.A_ItemRemoved?.Invoke(item);
            if (item.amount <= 0)
            {
                if (item.HasOnHitEffectProc() && this.itemsWithOnHitProcs.Remove(eItem) && this.itemsWithOnHitSorted.Remove(eItem))
                    this.SortOnHitItems();
                if (item.HasPreAttackProc()) this.itemsWithPreAttackProcs.Remove(eItem);
                item.Cleanup();
                this.items.Remove(eItem);
                if (this.itemsSorted.Remove(eItem)) this.SortItems();
            }
            A_ItemRemoved?.Invoke(eItem, showEffect);
        }
        // RVA: 0x443360 VA: 0x180443360
        public void SortItems()
        {
            List<EItem> list11 = this.itemsSorted;
            Comparison<EItem> comparison11 = new Comparison<EItem>(this._SortItems_b__13_0);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Sort(); return;
        }
        // RVA: 0x443400 VA: 0x180443400
        public void SortOnHitItems()
        {
            List<EItem> list11 = this.itemsWithOnHitSorted;
            Comparison<EItem> comparison11 = new Comparison<EItem>(this._SortOnHitItems_b__14_0);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Sort(); return;
        }
        // RVA: 0x443500 VA: 0x180443500
        public void Tick()
        {
            if (MyTime.paused) return;
            for (int i = 0; i < this.itemsSorted.Count; i++)
                if (this.items.TryGetValue(this.itemsSorted[i], out ItemBase item)) item.Tick();
        }
        // RVA: 0x442E90 VA: 0x180442E90
        public StatComponents PreAttack(DamageContainer dc, StatComponents itemModifierStatComponents)
        {
            itemModifierStatComponents.__field_baseValue = 0f;
            itemModifierStatComponents.__field_additiveValue = 0f;
            itemModifierStatComponents.__field_multiplicativeValue = 1f;
            itemModifierStatComponents.hasModifications = false;
            foreach (EItem eItem in this.itemsWithPreAttackProcs)
                this.items[eItem].PreAttack(dc, itemModifierStatComponents);
            return itemModifierStatComponents;
        }
        // RVA: 0x442BF0 VA: 0x180442BF0
        public void PostDamage(DamageContainer dc)
        {
            if (dc.procCoefficient <= 0f) return;
            this.postDamageDc.Copy(dc);
            int rounds = this.items.TryGetValue(EItem.OverpoweredLamp, out ItemBase lamp) ? lamp.amount + 1 : 1;
            for (int r = 0; r < rounds; r++)
                for (int i = 0; i < this.itemsWithOnHitSorted.Count; i++)
                    if (this.items.TryGetValue(this.itemsWithOnHitSorted[i], out ItemBase item))
                        item.ProcOnHitEffects(this.postDamageDc);
        }
        // RVA: 0x442A80 VA: 0x180442A80
        public void OnLateFixedUpdate()
        {
            if (MyTime.paused) return;
            for (int i = 0; i < this.itemsSorted.Count; i++)
                if (this.items.TryGetValue(this.itemsSorted[i], out ItemBase item)) item.LateFixedUpdate();
        }
        // RVA: 0x4434A0 VA: 0x1804434A0
        public void StatWasModified(EStat stat)
        {
            unsafe
            {
                Action<EStat> action11 = ItemInventory.A_StatsChanged;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(stat);
                return;
            }
        }
        // RVA: 0x4427E0 VA: 0x1804427E0
        public int GetAmount(EItem eItem)
        {
            unsafe
            {
                Dictionary<EItem, ItemBase> dictionary21;
                if (this.items == null)
                {
                    dictionary21 = this.items;
                }
                else
                {
                    if (!(this.items.ContainsKey(eItem)))
                    {
                        return 0;
                    }
                    if (this.items == null)
                    {
                        dictionary21 = this.items;
                    }
                    else
                    {
                        var obj4 = this.items[eItem];
                        if (obj4 != null)
                        {
                            return obj4.amount;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x442900 VA: 0x180442900
        public int GetUniqueItemsInRarity(EItemRarity itemRarity)
        {
            if (this.items == null)
            {
                Dictionary<EItem, ItemBase> dictionary21 = this.items;
            }
            else
            {
                var obj6 = (this.items.Keys);
                if (obj6 != null)
                {
                    long num2;
                    var __e11616_0 = this.items.Keys.GetEnumerator();
                    ;
                    ;
                    num2 = 0;
                    object obj11 = null;
                    int num3 = 0;
                    try
                    {
                        while (true)
                        {
                            if (!((bool)__e11616_0.MoveNext()))
                            {
                                break;
                            }
                            if (DataManager.Instance == null)
                            {
                                throw new NullReferenceException();
                            }
                            ItemData itemData1 = DataManager.Instance.GetItem(__e11616_0.Current);
                            if (itemData1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (unchecked((int)(itemData1.rarity)) == unchecked((int)(itemRarity)))
                            {
                                num3 += 1;
                            }
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        object obj13 = null;
                        throw;
                    }
                    object obj14 = null;
                    return num3;
                }
            }
            throw new NullReferenceException();
            L_180442a65:
            throw new NullReferenceException();
            L_180442a6b:
            throw new NullReferenceException();
        }
        // RVA: 0x442570 VA: 0x180442570
        public void Cleanup()
        {
            unsafe
            {
                ItemInventory itemInventory1 = this;
                Action action1 = LateFixedUpdate.A_LateUpdate;
                Action action2 = new Action(this.OnLateFixedUpdate);
                Delegate delegate1 = Delegate.Remove(action1, action2);
                if (delegate1 != null)
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        throw new InvalidCastException();
                    }
                    LateFixedUpdate.A_LateUpdate = action;
                    Action action3 = delegate1 as Action;
                    if (action3 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    LateFixedUpdate.A_LateUpdate = null;
                }
                if (this.items == null)
                {
                    var obj11 = this.items;
                }
                else
                {
                    var obj12 = (this.items.Values);
                    if (obj12 != null)
                    {
                        long num1;
                        ItemInventory itemInventory2;
                        var __e14793_0 = this.items.Values.GetEnumerator();
                        ;
                        ;
                        num1 = 0;
                        object obj17 = null;
                        try
                        {
                            while (true)
                            {
                                if (!((bool)__e14793_0.MoveNext()))
                                {
                                    break;
                                }
                                if (__e14793_0.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                __e14793_0.Current.Cleanup();
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            object obj19 = null;
                            throw;
                            itemInventory2 = itemInventory1;
                        }
                        object obj21 = null;
                        itemInventory2 = this;
                        HashSet<EItem> hashSet11 = itemInventory2.itemsWithOnHitProcs;
                        if (hashSet11 != null)
                        {
                            hashSet11.Clear();
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
                L_1804427b6:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x443680 VA: 0x180443680
        public int _SortItems_b__13_0(EItem a, EItem b)
        {
            Type type1;
            if (DataManager.Instance != null)
            {
                goto L_1804438e4;
            }
            var obj9 = DataManager.Instance;
            L_1804438e3:
            throw new NullReferenceException();
            L_1804438e4:
            ItemData itemData1 = DataManager.Instance.GetItem(a);
            if (DataManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            ItemData itemData2 = DataManager.Instance.GetItem(b);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (itemData1 != null)
            {
                if (itemData2 != null)
                {
                    if (itemData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (itemData2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = itemData2.itemTickPriority;
                    int num2 = itemData1.itemTickPriority.CompareTo(num1);
                    if (num2 != 0)
                    {
                        return num2;
                    }
                }
            }
            if (this.itemToStringCache == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.itemToStringCache.ContainsKey(a)))
            {
                type1 = typeof(EItem);
                Dictionary<EItem, string> dictionary21 = this.itemToStringCache;
                string text1 = type1.ToString();
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21[a] = text1;
            }
            if (this.itemToStringCache == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.itemToStringCache.ContainsKey(b)))
            {
                type1 = typeof(EItem);
                Dictionary<EItem, string> dictionary22 = this.itemToStringCache;
                string text2 = type1.ToString();
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary22[b] = text2;
            }
            if (this.itemToStringCache == null)
            {
                throw new NullReferenceException();
            }
            var obj18 = this.itemToStringCache[a];
            if (this.itemToStringCache == null)
            {
                throw new NullReferenceException();
            }
            var obj19 = this.itemToStringCache[b];
            int num5 = string.Compare(obj18, obj19, StringComparison.Ordinal);
            return num5;
        }
        // RVA: 0x443900 VA: 0x180443900
        public int _SortOnHitItems_b__14_0(EItem a, EItem b)
        {
            Dictionary<EItem, string> dictionary21;
            if (this.itemToStringCache == null)
            {
                dictionary21 = this.itemToStringCache;
            }
            else
            {
                Type type1;
                if (!(this.itemToStringCache.ContainsKey(a)))
                {
                    type1 = typeof(EItem);
                    Dictionary<EItem, string> dictionary22 = this.itemToStringCache;
                    string text1 = type1.ToString();
                    if (dictionary22 == null)
                    {
                        throw new NullReferenceException();
                    }
                    dictionary22[a] = text1;
                }
                if (this.itemToStringCache == null)
                {
                    dictionary21 = this.itemToStringCache;
                }
                else
                {
                    if (!(this.itemToStringCache.ContainsKey(b)))
                    {
                        type1 = typeof(EItem);
                        Dictionary<EItem, string> dictionary23 = this.itemToStringCache;
                        string text2 = type1.ToString();
                        if (dictionary23 == null)
                        {
                            throw new NullReferenceException();
                        }
                        dictionary23[b] = text2;
                    }
                    if (this.itemToStringCache == null)
                    {
                        dictionary21 = this.itemToStringCache;
                    }
                    else
                    {
                        var obj14 = this.itemToStringCache[a];
                        if (this.itemToStringCache == null)
                        {
                            dictionary21 = this.itemToStringCache;
                        }
                        else
                        {
                            var obj15 = this.itemToStringCache[b];
                            return string.Compare(obj14, obj15, StringComparison.Ordinal); /* tail */
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
}
