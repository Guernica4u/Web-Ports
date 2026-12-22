using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5596

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public static partial class ItemFactory
    {
        // RVA: 0x440C40 VA: 0x180440C40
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
