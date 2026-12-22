using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.Utility;
using System.Linq;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5572

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{

    public partial class UpgradeData : ScriptableObject
    {
        public List<StatModifier> upgradeModifiers; // 0x18
        // RVA: 0x44FB40 VA: 0x18044FB40
        public List<StatModifier> GetUpgradeOffer(ERarity rarity, EWeapon eWeapon)
        {
            List<StatModifier> result = new List<StatModifier>();
            float multiplier = Rarity.GetMultiplier(rarity);
            List<StatModifier> pool = new List<StatModifier>(this.upgradeModifiers);

            // The original looks the equipped weapon up here but never uses the result;
            // kept so a missing dictionary entry behaves the same.
            if (MyPlayer.Instance.inventory.weaponInventory.weapons.ContainsKey(eWeapon))
            {
                _ = MyPlayer.Instance.inventory.weaponInventory.weapons[eWeapon];
            }

            int offerCount;
            if (rarity == ERarity.Common)
            {
                if (UnityEngine.Random.Range(0, 2) == (int)rarity) offerCount = Math.Min(pool.Count, 1) + 1;
                else offerCount = (int)rarity;
            }
            else
            {
                offerCount = Math.Min(pool.Count, 1) + 1;
            }

            // one extra offer per copy of the "+1 choice" item, capped by the pool size
            int extra = 0;
            while (true)
            {
                int amount = MyPlayer.Instance.inventory.itemInventory.items.ContainsKey((EItem)41)
                    ? MyPlayer.Instance.inventory.itemInventory.items[(EItem)41].amount
                    : 0;
                if (extra >= amount) break;
                if (offerCount >= pool.Count) break;
                offerCount++;
                extra++;
            }

            for (int i = 0; i < offerCount; i++)
            {
                int index = MyRandom.random.Next(0, pool.Count);
                StatModifier source = pool[index];
                StatModifier statModifier = new StatModifier();
                statModifier.stat = source.stat;
                statModifier.modification = (float)Math.Round(source.modification * multiplier, 2, MidpointRounding.ToEven);
                statModifier.modifyType = source.modifyType;
                result.Add(statModifier);
                pool.RemoveAt(index);
            }
            return result;
        }
        // RVA: 0x44FA30 VA: 0x18044FA30
        public StatModifier GetRandomModifier(StatModifier randomModifier, float multiplier)
        {
            StatModifier statModifier = new StatModifier();
            statModifier.stat = randomModifier.stat;
            statModifier.modification = (float)Math.Round(randomModifier.modification * multiplier, 2, MidpointRounding.ToEven);
            statModifier.modifyType = randomModifier.modifyType;
            return statModifier;
        }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public UpgradeData() : base()
        {
        }
    }
}
