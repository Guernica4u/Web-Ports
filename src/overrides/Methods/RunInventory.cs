using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors;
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
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public static partial class RunUnlockables
    {
        public static void AddItemToPool(ItemData item)
        {
            if (!availableItems.TryGetValue(item.rarity, out List<ItemData> list))
                availableItems[item.rarity] = list = new List<ItemData>();
            list.Add(item);
        }

        public static void OnNewRunStarted()
        {
            banishedItems = new HashSet<ItemData>();
            banishedUpgradables = new HashSet<UnlockableBase>();
            numItemsPickedupThisRun = new Dictionary<EItem, int>();
            availableItems = new Dictionary<EItemRarity, List<ItemData>>();
            foreach (EItemRarity rarity in Enum.GetValues(typeof(EItemRarity)))
                availableItems[rarity] = new List<ItemData>();
            foreach (ItemData item in DataManager.Instance.unsortedItems)
                if (MyAchievements.IsAvailable(item) && item.inItemPool)
                    AddItemToPool(item);
            A_Inited?.Invoke();
        }
    }

    public partial class TomeInventory
    {
        public void AddTome(TomeData tomeData, List<StatModifier> upgradeOffer, ERarity rarity)
        {
            ETome tome = tomeData.eTome;
            EStat stat = tomeData.statModifier.stat;
            if (!this.tomeLevels.ContainsKey(tome)) this.tomeLevels.Add(tome, 0);
            if (this.tomeLevels[tome] < tomeData.GetMaxLevel()) this.tomeLevels[tome]++;
            if (!this.statToTomes.ContainsKey(stat)) this.statToTomes.Add(stat, new HashSet<ETome>());
            if (!this.tomeUpgrade.ContainsKey(tome))
                this.tomeUpgrade.Add(tome, new StatModifier
                {
                    stat = stat,
                    modifyType = tomeData.statModifier.modifyType,
                    modification = tomeData.statModifier.modifyType == EStatModifyType.Multiplication ? 1f : 0f,
                });
            foreach (StatModifier offer in upgradeOffer)
                this.tomeUpgrade[tome].modification += offer.modification;
            this.statToTomes[stat].Add(tome);
            this.CheckMaxed();
            TomeUtility.CheckSpecialTomes(tomeData, rarity);
            A_TomeUpgrade?.Invoke(tome, stat);
        }

        private bool AllMaxed()
        {
            foreach (ETome tome in this.tomeLevels.Keys)
                if (!this.IsMaxLevel(tome)) return false;
            return true;
        }

        public void CheckMaxed() => this.isMaxed = this.AllMaxed();

        public bool IsMaxed()
            => this.tomeLevels.Count >= InventoryUtility.GetNumAvailableTomeSlots() && this.AllMaxed();
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponInventory
    {
        private bool AllMaxed()
        {
            foreach (EWeapon weapon in this.weapons.Keys)
                if (!this.IsMaxLevel(weapon)) return false;
            return true;
        }

        public void CheckMaxed() => this.isMaxed = this.AllMaxed();

        public bool IsMaxed()
            => this.weapons.Count >= InventoryUtility.GetNumAvailableWeaponSlots() && this.AllMaxed();

        public bool IsMaxLevel(EWeapon eWeapon)
            => this.weapons.TryGetValue(eWeapon, out WeaponBase weapon) && weapon.level >= weapon.weaponData.GetMaxLevel();

        public void Cleanup()
        {
            foreach (WeaponBase weapon in this.weapons.Values) weapon.passive?.Cleanup();
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
    public abstract partial class ItemBase
    {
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
    }

    // The original walks live lists; index loops / copies keep that safe when an item changes the inventory.
    public partial class ItemInventory
    {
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

        public void Tick()
        {
            if (MyTime.paused) return;
            for (int i = 0; i < this.itemsSorted.Count; i++)
                if (this.items.TryGetValue(this.itemsSorted[i], out ItemBase item)) item.Tick();
        }

        public void OnLateFixedUpdate()
        {
            if (MyTime.paused) return;
            for (int i = 0; i < this.itemsSorted.Count; i++)
                if (this.items.TryGetValue(this.itemsSorted[i], out ItemBase item)) item.LateFixedUpdate();
        }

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
    }

    public static partial class ItemFactory
    {
        public static ItemBase CreateItem(EItem eItem, ItemInventory inventory)
        {
            switch (eItem)
            {
                case EItem.Key: return new ItemKey(inventory);
                case EItem.Beer: return new ItemBeer(inventory);
                case EItem.SpikyShield: return new ItemSpikyShield(inventory);
                case EItem.Bonker: return new ItemBonker(inventory);
                case EItem.SlipperyRing: return new ItemSlipperyRing(inventory);
                case EItem.CowardsCloak: return new ItemCowardsCloak(inventory);
                case EItem.GymSauce: return new ItemGymSauce(inventory);
                case EItem.Battery: return new ItemBattery(inventory);
                case EItem.PhantomShroud: return new ItemPhantomShroud(inventory);
                case EItem.ForbiddenJuice: return new ItemForbiddenJuice(inventory);
                case EItem.DemonBlade: return new ItemDemonBlade(inventory);
                case EItem.GrandmasSecretTonic: return new ItemGrandmasSecretTonic(inventory);
                case EItem.GiantFork: return new ItemGiantFork(inventory);
                case EItem.MoldyCheese: return new ItemMoldyCheese(inventory);
                case EItem.GoldenSneakers: return new ItemGoldenSneakers(inventory);
                case EItem.SpicyMeatball: return new ItemSpicyMeatball(inventory);
                case EItem.Chonkplate: return new ItemChonkplate(inventory);
                case EItem.LightningOrb: return new ItemLightningOrb(inventory);
                case EItem.IceCube: return new ItemIceCube(inventory);
                case EItem.DemonicBlood: return new ItemDemonicBlood(inventory);
                case EItem.DemonicSoul: return new ItemDemonicSoul(inventory);
                case EItem.BeefyRing: return new ItemBeefyRing(inventory);
                case EItem.Dragonfire: return new ItemDragonfire(inventory);
                case EItem.GoldenGlove: return new ItemGoldenGlove(inventory);
                case EItem.GoldenShield: return new ItemGoldenShield(inventory);
                case EItem.ZaWarudo: return new ItemZaWarudo(inventory);
                case EItem.OverpoweredLamp: return new ItemOverpoweredLamp(inventory);
                case EItem.Feathers: return new ItemFlappyFeathers(inventory);
                case EItem.Ghost: return new ItemGhost(inventory);
                case EItem.SluttyCannon: return new ItemSluttyCannon(inventory);
                case EItem.TurboSocks: return new ItemTurboSocks(inventory);
                case EItem.ShatteredWisdom: return new ItemShatteredWisdom(inventory);
                case EItem.EchoShard: return new ItemEchoShard(inventory);
                case EItem.SuckyMagnet: return new ItemSuckyHoof(inventory);
                case EItem.Backpack: return new ItemBackpack(inventory);
                case EItem.Clover: return new ItemClover(inventory);
                case EItem.Campfire: return new ItemCampfire(inventory);
                case EItem.Rollerblades: return new ItemRollerblades(inventory);
                case EItem.Skuleg: return new ItemSkuleg(inventory);
                case EItem.EagleClaw: return new ItemEagleClaw(inventory);
                case EItem.Scarf: return new ItemScarf(inventory);
                case EItem.Anvil: return new ItemAnvil(inventory);
                case EItem.Oats: return new ItemOats(inventory);
                case EItem.CursedDoll: return new ItemCursedDoll(inventory);
                case EItem.EnergyCore: return new ItemEnergyCore(inventory);
                case EItem.ElectricPlug: return new ItemElectricPlug(inventory);
                case EItem.BobDead: return new ItemBobDead(inventory);
                case EItem.SoulHarvester: return new ItemSoulHarvester(inventory);
                case EItem.Mirror: return new ItemMirror(inventory);
                case EItem.JoesDagger: return new ItemJoesDagger(inventory);
                case EItem.WeebHeadset: return new ItemWeebHeadset(inventory);
                case EItem.SpeedBoi: return new ItemSpeedBoi(inventory);
                case EItem.Gasmask: return new ItemGasmask(inventory);
                case EItem.ToxicBarrel: return new ItemToxicBarrel(inventory);
                case EItem.HolyBook: return new ItemHolyBook(inventory);
                case EItem.BrassKnuckles: return new ItemBrassKnuckles(inventory);
                case EItem.IdleJuice: return new ItemIdleJuice(inventory);
                case EItem.Kevin: return new ItemKevin(inventory);
                case EItem.Borgar: return new ItemBorgor(inventory);
                case EItem.Medkit: return new ItemMedkit(inventory);
                case EItem.GamerGoggles: return new ItemGamerGoggles(inventory);
                case EItem.UnstableTransfusion: return new ItemUnstableTransfusion(inventory);
                case EItem.BloodyCleaver: return new ItemBloodyCleaver(inventory);
                case EItem.CreditCardRed: return new ItemCreditCardRed(inventory);
                case EItem.CreditCardGreen: return new ItemCreditCardGreen(inventory);
                case EItem.BossBuster: return new ItemBossBuster(inventory);
                case EItem.LeechingCrystal: return new ItemLeechingCrystal(inventory);
                case EItem.TacticalGlasses: return new ItemTacticalGlasses(inventory);
                case EItem.Cactus: return new ItemCactus(inventory);
                case EItem.CageKey:
                case EItem.GoldenRing:
                case EItem.CryptKey: return new ItemNoImplementation(inventory);
                case EItem.IceCrystal: return new ItemIceCrystal(inventory);
                case EItem.TimeBracelet: return new ItemTimeBracelet(inventory);
                case EItem.GloveLightning: return new ItemGlovesLightning(inventory);
                case EItem.GlovePoison: return new ItemGlovesPoison(inventory);
                case EItem.GloveBlood: return new ItemGlovesBlood(inventory);
                case EItem.GloveCurse: return new ItemGlovesCursed(inventory);
                case EItem.GlovePower: return new ItemGlovesPower(inventory);
                case EItem.Wrench: return new ItemWrench(inventory);
                case EItem.Beacon: return new ItemBeacon(inventory);
                case EItem.QuinsMask: return new ItemQuinsMask(inventory);
                case EItem.OldMask: return new ItemOldMask(inventory);
                case EItem.Snek: return new ItemSnek(inventory);
                case EItem.Pot: return new ItemPotSteel(inventory);
                case EItem.BobsLantern: return new ItemBobLantern(inventory);
                case EItem.Pumpkin: return new ItemPumpkin(inventory);
                case EItem.WizardsHat: return new ItemWizardsHat(inventory);
                default: throw new ArgumentException("Unknown item type: " + eItem);
            }
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class PlayerStatusEffects
    {
        public void Tick()
        {
            if (this.statusEffects.Count > 0)
                foreach (StatusEffect effect in this.statusEffects.Values.ToArray())
                    if (MyTime.time >= effect.expirationTime) this.RemoveStatusEffect(effect.eStatusEffect);
            this.TickEffects();
        }

        public void AddNewEffect(StatusEffect statusEffect, float statusLengthTime)
        {
            EStatusEffect key = statusEffect.eStatusEffect;
            bool isNew = !this.statusEffects.TryGetValue(key, out StatusEffect existing);
            if (isNew) this.statusEffects.Add(key, statusEffect);
            else existing.expirationTime = statusLengthTime + MyTime.time;
            if (statusEffect.modifiers != null)
                foreach (StatModifier m in statusEffect.modifiers) A_StatusModifiedStat?.Invoke(m.stat);
            A_StatusEffectAdded?.Invoke(key, isNew);
        }

        public void RemoveStatusEffect(EStatusEffect eStatusEffect)
        {
            if (!this.statusEffects.TryGetValue(eStatusEffect, out StatusEffect effect)) return;
            this.statusEffects.Remove(eStatusEffect);
            if (effect.modifiers != null)
                foreach (StatModifier m in effect.modifiers) A_StatusModifiedStat?.Invoke(m.stat);
            A_StatusEffectRemoved?.Invoke(eStatusEffect);
        }

        public void OnPickupTriggered(EPickup ePickup)
        {
            float b = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            StatModifier Mult(EStat stat, float v)
                => new StatModifier { stat = stat, modifyType = EStatModifyType.Multiplication, modification = v };
            switch (ePickup)
            {
                case EPickup.Time: Add(EStatusEffect.TimeFreeze, 12f); break;
                case EPickup.Shield:
                    Add(EStatusEffect.Shield, 15f, new StatModifier
                    {
                        stat = EStat.DamageReductionMultiplier, modifyType = EStatModifyType.Flat, modification = 1f,
                    });
                    break;
                case EPickup.Rage:
                    Add(EStatusEffect.Rage, 15f, Mult(EStat.DamageMultiplier, b * 1.5f), Mult(EStat.AttackSpeed, b * 2f));
                    break;
                case EPickup.Haste: Add(EStatusEffect.Haste, 20f, Mult(EStat.MoveSpeedMultiplier, b * 1.75f)); break;
                case EPickup.Stonks: Add(EStatusEffect.Stonks, 15f); break;
            }

            void Add(EStatusEffect type, float seconds, params StatModifier[] modifiers)
                => this.AddNewEffect(new StatusEffect(type, MyTime.time + b * seconds, modifiers), b * seconds);
        }
    }

    public static partial class StatUtility
    {
        private static bool IsPercentStat(EStat stat)
            => stat is EStat.Armor or EStat.Evasion or EStat.Lifesteal or EStat.CritChance or EStat.CritDamage
                or EStat.FallDamageReduction or EStat.Luck or EStat.Difficulty;

        public static string GetModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true, bool usePrefix = true)
        {
            string prefix = "", suffix = "";
            if (modifyType == EStatModifyType.Flat)
            {
                if (IsPercentStat(stat)) { value *= 100f; suffix = "%"; }
                else if (value >= 0f) prefix = "+";
            }
            else if (modifyType == EStatModifyType.Multiplication)
            {
                suffix = "x";
                if (addOneToMultiplication) value += 1f;
            }
            else if ((int)modifyType == 0) { value *= 100f; suffix = "%"; }

            if (!usePrefix) prefix = "";
            double rounded = Math.Round(value, 2);
            if (suffix == "x") return prefix + MyStringUtil.ShowOnlyDecimals((float)rounded) + suffix;
            double oneDecimal = Math.Round(rounded, 1);
            return string.Format(oneDecimal == Math.Floor(oneDecimal) ? "{0}{1:N0}{2}" : "{0}{1:N1}{2}", prefix, rounded, suffix);
        }

        public static EStatCategory GetStatCategory(EStat eStat)
        {
            int s = (int)eStat;
            if (s <= 8) return (EStatCategory)1;
            if (s == 13 || s == 14 || s == 44 || s > 46) return (EStatCategory)6;
            if (s <= 24 || s == 42 || s == 43 || s == 45) return (EStatCategory)0;
            if (s <= 28 || s == 46) return (EStatCategory)2;
            return (EStatCategory)3;
        }

        public static string GetUpgradeDescriptionTomeModifier(StatModifier modifier, TomeData tomeData, string color = "#ffffff")
        {
            TomeInventory tomes = GameManager.Instance.GetPlayerInventory()?.tomeInventory;
            float before = 0f, after = modifier.modification;
            bool addOne = true;
            if (tomeData != null && tomes != null && tomes.HasTome(tomeData.eTome))
            {
                before = tomes.tomeUpgrade[tomeData.eTome].modification;
                after = before + modifier.modification;
                addOne = false;
            }
            return Tooltip.GetTooltipString(modifier.stat, "#ffe88a") + ": "
                + GetModificationString(modifier.modifyType, modifier.stat, before, addOne, false)
                + " <sprite name=arrow> <color=green>"
                + GetModificationString(modifier.modifyType, modifier.stat, after, addOne, false) + "</color>";
        }
    }
}

namespace Assets.Scripts.Objects.Pooling
{
    public partial class PoolManager
    {
        private static T Cached<T>(Dictionary<GameObject, T> cache, GameObject go) where T : Component
        {
            if (!cache.TryGetValue(go, out T c)) cache[go] = c = go.GetComponent<T>();
            return c;
        }

        public DamageNumbers GetDamageNumber()
        {
            GameObject go = this.damageNumbersPool.Get();
            if (go == null) return null;
            if (go.transform.parent == null) go.transform.SetParent(this.damageNumbersParent);
            return Cached(this.damageNumbersDict, go);
        }

        public WeaponAttack GetAttack(WeaponBase weaponBase)
        {
            EWeapon w = weaponBase.weaponData.eWeapon;
            if (!this.weaponAttackPools.ContainsKey(w))
                this.weaponAttackPools.Add(w, this.CreateObjectPool(weaponBase.weaponData.attack, WeaponUtility.GetMaxAttacksPoolSize(w)));
            GameObject go = this.weaponAttackPools[w].Get();
            return go == null ? null : Cached(this.weaponAttacksDict, go);
        }

        public ProjectileBase GetProjectile(WeaponAttack weaponAttack)
        {
            EWeapon w = weaponAttack.weaponBase.weaponData.eWeapon;
            if (!this.projectilePools.ContainsKey(w))
                this.projectilePools.Add(w, this.CreateObjectPool(weaponAttack.prefabProjectile, WeaponUtility.GetMaxProjectilesPoolSize(w)));
            GameObject go = this.projectilePools[w].Get();
            return go == null ? null : Cached(this.projectileDict, go);
        }

        public AttackHit GetProjectileHit(string source, GameObject hitPrefab)
        {
            if (!this.projectileHitPools.ContainsKey(source))
                this.projectileHitPools.Add(source, this.CreateObjectPool(hitPrefab != null ? hitPrefab : this.defaultHitPrefab, 20));
            GameObject go = this.projectileHitPools[source].Get();
            return go == null ? null : Cached(this.attackHitsDict, go);
        }

        public GameObject GetProjectileDoneFx(EWeapon eWeapon, GameObject hitPrefab)
        {
            if (!this.weaponStrings.TryGetValue(eWeapon, out string name))
                this.weaponStrings.Add(eWeapon, name = eWeapon.ToString());
            return this.GetProjectileDoneFx(name, hitPrefab);
        }

        public GameObject GetEnemyAttack(EnemySpecialAttack specialAttack)
        {
            string key = specialAttack.attackName;
            if (!this.enemyAttacksPools.ContainsKey(key))
                this.enemyAttacksPools.Add(key, this.CreateObjectPool(specialAttack.attackPrefab, 1024));
            GameObject go = this.enemyAttacksPools[key].Get();
            if (go == null) return null;
            go.SetActive(true);
            return go;
        }

        public GameObject GetEnemyAttackFx(EnemySpecialAttackPrefab enemyAttackPrefab)
        {
            EEnemyAttack key = enemyAttackPrefab.eAttack;
            if (!this.enemyAttacksFxPools.ContainsKey(key))
                this.enemyAttacksFxPools.Add(key, this.CreateObjectPool(enemyAttackPrefab.attackEffectPrefab, 256));
            GameObject go = this.enemyAttacksFxPools[key].Get();
            if (go == null) return null;
            go.SetActive(true);
            return go;
        }
    }
}
