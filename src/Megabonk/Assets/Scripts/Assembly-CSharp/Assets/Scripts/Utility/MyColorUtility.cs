using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5406

using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts._Data.Progression;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Utility
{

    public static partial class MyColorUtility
    {
        public const string white = "#ffffff";
        public static string positiveColorString; // static @0x0
        public static string negativeColorString; // static @0x8
        public static Color aegisColor; // static @0x10
        public static Color weakAegisColor; // static @0x20
        public static Color bleedColor; // static @0x30
        public static Color tier1Color; // static @0x40
        public static Color tier2Color; // static @0x50
        public static Color tier3Color; // static @0x60
        public static Dictionary<EStatCategory, Color> statCategoryColors; // static @0x70
        public static Color hasteColor; // static @0x78
        public static Color magnetColor; // static @0x88
        public static Color shieldColor; // static @0x98
        public static Color timeFreezeColor; // static @0xa8
        public static Color healthColor; // static @0xb8
        public static Color rageColor; // static @0xc8
        public static Color stonksColor; // static @0xd8
        public static Color newColor; // static @0xe8
        public static Color commonColor; // static @0xf8
        public static Color uncommonColor; // static @0x108
        public static Color rareColor; // static @0x118
        public static Color epicColor; // static @0x128
        public static Color legendaryColor; // static @0x138
        public static Color interactOutlineColor; // static @0x148
        public static Color interactDisabledOutlineColor; // static @0x158
        public static string requirementCompletedColor; // static @0x168
        public static string requirementMissingColor; // static @0x170
        public static Color evadeColor; // static @0x178
        public static Color evadePhantomColor; // static @0x188
        public static Color critMegaColor; // static @0x198
        public static Color bonkColor; // static @0x1a8
        public static Color poisonColor; // static @0x1b8
        public static Color fireColor; // static @0x1c8
        public static Color executeColor; // static @0x1d8
        public static Color echoColor; // static @0x1e8
        public static Color bloodmarkColor; // static @0x1f8
        public static Color warningRed; // static @0x208
        public static Color warningBlue; // static @0x218
        public static Color warningMagenta; // static @0x228
        public static Color warningWhite; // static @0x238
        public static Color warningYellow; // static @0x248
        public static Color easyColor; // static @0x258
        public static Color mediumColor; // static @0x268
        public static Color hardColor; // static @0x278
        public static Color cookedColor; // static @0x288
        public static Color rankTier1Color; // static @0x298
        public static Color rankTier2Color; // static @0x2a8
        public static Color rankTier3Color; // static @0x2b8
        public static Color rankTier4Color; // static @0x2c8
        public static Color rankTier5Color; // static @0x2d8
        public static Color rankTier6Color; // static @0x2e8
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void Init()
        {
        }
        // RVA: 0x3C34A0 VA: 0x1803C34A0
        public static Color GetStatCategoryColor(EStatCategory statCategory) => statCategoryColors[statCategory];
        // RVA: 0x3C2B50 VA: 0x1803C2B50
        public static Color StringToColor(string s)
        {
            Color __ret = default;
            __ret = default;
            bool flag1 = ColorUtility.TryParseHtmlString(s, out __ret);
            return __ret;
        }
        // RVA: 0x3C37E0 VA: 0x1803C37E0
        public static Color PickupToColor(EPickup ePickup)
        {
            Color c = Color.white;
            switch (ePickup)
            {
                case EPickup.Health: c = healthColor; break;
                case EPickup.Nuke: c = Color.black; break;
                case EPickup.Time: c = timeFreezeColor; break;
                case EPickup.Shield: c = shieldColor; break;
                case EPickup.Rage: c = rageColor; break;
                case EPickup.Haste: c = hasteColor; break;
                case EPickup.Stonks: c = stonksColor; break;
                case EPickup.Magnet: c = magnetColor; break;
            }
            return Color.Lerp(c, Color.white, 0.2f);
        }
        // RVA: 0x3C3AE0 VA: 0x1803C3AE0
        public static Color RarityToColor(ERarity rarity)
        {
            Color __ret = default;
            if (!(unchecked((uint)(unchecked((int)(unchecked((long)(int)(rarity)))))) > 5))
            {
                goto L_1803c3c6f;
            }
            L_1803c3c6e:
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            __ret = MyColorUtility.commonColor;
            return __ret;
            L_1803c3c6f:
            switch (unchecked((long)(int)(rarity)))
            {
                case 0:
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.newColor;
                    return __ret;
                }
                case 1:
                {
                    goto L_1803c3c6e;
                }
                case 2:
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.uncommonColor;
                    return __ret;
                }
                case 3:
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.rareColor;
                    return __ret;
                }
                case 4:
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.epicColor;
                    return __ret;
                }
                case 5:
                default:
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.legendaryColor;
                    return __ret;
                }
            }
        }
        // RVA: 0x3C3180 VA: 0x1803C3180
        public static Color GetRarityColorBackground(ERarity rarity)
        {
            Color c;
            switch ((int)rarity)
            {
                case 0: c = newColor; break;
                case 2: c = uncommonColor; break;
                case 3: c = rareColor; break;
                case 4: c = epicColor; break;
                case 5: c = legendaryColor; break;
                default: c = commonColor; break;
            }
            return Color.Lerp(c, Color.black, 0.8f);
        }
        // RVA: 0x3C2F20 VA: 0x1803C2F20
        public static Color GetRarityColorBackground(EItemRarity rarity)
        {
            Color c;
            switch (rarity)
            {
                case EItemRarity.Common: c = commonColor; break;
                case EItemRarity.Rare: c = uncommonColor; break;
                case EItemRarity.Epic: c = rareColor; break;
                case EItemRarity.Legendary: c = legendaryColor; break;
                case EItemRarity.Corrupted: c = Color.red; break;
                case EItemRarity.Quest: c = Color.white; break;
                default: c = new Color(0.5f, 0.5f, 0.5f, 1f); break;
            }
            return Color.Lerp(c, Color.black, 0.8f);
        }
        // RVA: 0x3C2B80 VA: 0x1803C2B80
        public static Color GetItemRarityColor(EItemRarity rarity)
        {
            switch ((int)rarity)
            {
                case 0: return MyColorUtility.commonColor;
                case 1: return MyColorUtility.uncommonColor;
                case 2: return MyColorUtility.rareColor;
                case 3: return MyColorUtility.legendaryColor;
                case 4: return new Color(1f, 0f, 0f, 1f);
                case 5: return new Color(1f, 1f, 1f, 1f);
                default: return new Color(0.5f, 0.5f, 0.5f, 1f);
            }
        }
        // RVA: 0x3C27E0 VA: 0x1803C27E0
        public static unsafe Color GetDamageEffectColor(EDamageEffect effect)
        {
            switch (effect)
            {
                case EDamageEffect.Bonk: return bonkColor;
                case EDamageEffect.Megacrit: return critMegaColor;
                case EDamageEffect.Poison: return poisonColor;
                case EDamageEffect.Fire: return fireColor;
                case EDamageEffect.Execute: return executeColor;
                case EDamageEffect.Cursed: return new Color(0.5f, 0.5f, 0.5f, 1f);
                case EDamageEffect.Echo: return echoColor;
                case EDamageEffect.Bloodmark: return bloodmarkColor;
                default: throw new ArgumentException("Color not implemented for effect: " + effect);
            }
        }
        // RVA: 0x3C3540 VA: 0x1803C3540
        public static string GetStatTextColor(bool isPositive)
        {
            return (((isPositive)) ? "#24ff36" : "#ff3224");
        }
        // RVA: 0x3C3430 VA: 0x1803C3430
        public static Color GetRedToGreenGradient(float t)
        {
            float real1 = (0f > t) == true ? 0f : ((t) > (1.0f)) == false ? t : 1.0f;
            float real2 = (0f > real1) == true ? 0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
            Color color1 = Color.HSVToRGB(real2 * 0.33333334f + 0f, 1.0f, 1.0f, true);
            return color1;
        }
        // RVA: 0x3C2AC0 VA: 0x1803C2AC0
        public static Color GetHealthBarColor(EHpBarColor color)
        {
            switch (color)
            {
                case EHpBarColor.White: return Color.white;
                case EHpBarColor.Yellow: return new Color(1f, 0.92156863f, 0.015686275f, 1f);
                case EHpBarColor.Blue: return new Color(0f, 0f, 1f, 1f);
                case EHpBarColor.Magenta: return new Color(1f, 0f, 1f, 1f);
                default: return new Color(1f, 0f, 0f, 1f);
            }
        }
        // RVA: 0x3C3670 VA: 0x1803C3670
        public static Color GetWarningColor(EHpBarColor color)
        {
            Color __ret = default;
            if (unchecked((int)(color)) != 0)
            {
                int num1 = unchecked((int)(color)) - 1;
                if (num1 == 0)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.warningWhite;
                    return __ret;
                }
                if (num1 == 1)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.warningYellow;
                    return __ret;
                }
                if (num1 == 2)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.warningBlue;
                    return __ret;
                }
                if (num1 == 3)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.warningMagenta;
                    return __ret;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            __ret = MyColorUtility.warningRed;
            return __ret;
        }
        // RVA: 0x3C3590 VA: 0x1803C3590
        public static Color GetTierColor(int tier)
        {
            Color __ret = default;
            if (tier != 0)
            {
                if (tier - 1 == 0)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.tier2Color;
                    return __ret;
                }
                if (tier - 1 == 1)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    __ret = MyColorUtility.tier3Color;
                    return __ret;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            __ret = MyColorUtility.tier1Color;
            return __ret;
        }
        // RVA: 0x3C2D30 VA: 0x1803C2D30
        public static Color GetRankColor(int rank)
        {
            switch (rank / 40)
            {
                case 1: return rankTier2Color;
                case 2: return rankTier3Color;
                case 3: return rankTier4Color;
                case 4: return rankTier5Color;
                default: return rank >= 200 ? rankTier6Color : rankTier1Color;
            }
        }
        // RVA: 0x3C2680 VA: 0x1803C2680
        public static Color DifficultyToColor(EAchievementDifficulty difficulty)
        {
            Color __ret = default;
            if (unchecked((int)(difficulty)) == 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                __ret = MyColorUtility.easyColor;
                return __ret;
            }
            int num1 = unchecked((int)(difficulty)) - 1;
            if (num1 == 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                __ret = MyColorUtility.mediumColor;
                return __ret;
            }
            if (num1 == 1)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                __ret = MyColorUtility.hardColor;
                return __ret;
            }
            if (num1 == 2)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                __ret = MyColorUtility.cookedColor;
                return __ret;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            __ret = MyColorUtility.uncommonColor;
            return __ret;
        }
        // RVA: 0x3C2B50 VA: 0x1803C2B50
        public static Color GetHexToColor(string hex)
        {
            Color __ret = default;
            __ret = default;
            bool flag1 = ColorUtility.TryParseHtmlString(hex, out __ret);
            return __ret;
        }
        // RVA: 0x3C2660 VA: 0x1803C2660
        public static string ColorToHex(Color color)
        {
            Color color1 = color;
            string text1 = ColorUtility.ToHtmlStringRGBA(color1);
            return text1;
        }
        // RVA: 0x3C3CC0 VA: 0x1803C3CC0
        static MyColorUtility()
        {
            Color obj3;
            MyColorUtility.positiveColorString = "#30e363";
            MyColorUtility.negativeColorString = "#e33030";
            obj3.r = 0f;
            bool flag1 = ColorUtility.TryParseHtmlString("#ffcd29", out obj3);
            MyColorUtility.aegisColor = obj3;
            obj3.r = 0f;
            bool flag2 = ColorUtility.TryParseHtmlString("#ffe694", out obj3);
            MyColorUtility.weakAegisColor = obj3;
            obj3.r = 0f;
            bool flag3 = ColorUtility.TryParseHtmlString("#a6001e", out obj3);
            MyColorUtility.bleedColor = obj3;
            obj3.r = 0f;
            bool flag4 = ColorUtility.TryParseHtmlString("#3EBE71", out obj3);
            MyColorUtility.tier1Color = obj3;
            obj3.r = 0f;
            bool flag5 = ColorUtility.TryParseHtmlString("#177FFF", out obj3);
            MyColorUtility.tier2Color = obj3;
            obj3.r = 0f;
            bool flag6 = ColorUtility.TryParseHtmlString("#FF8100", out obj3);
            MyColorUtility.tier3Color = obj3;
            Dictionary<EStatCategory, Color> dictionary21 = new Dictionary<EStatCategory, Color>();
            obj3.r = 0f;
            bool flag7 = ColorUtility.TryParseHtmlString("#FF4500", out obj3);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = obj3;
            obj3 = color1;
            dictionary21.Add((int)(0), color1);
            obj3.r = 0f;
            bool flag8 = ColorUtility.TryParseHtmlString("#00CED1", out obj3);
            Color color2 = obj3;
            obj3 = color2;
            dictionary21.Add(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatCategory)((int)(1))), color2);
            obj3.r = 0f;
            bool flag9 = ColorUtility.TryParseHtmlString("#32CD32", out obj3);
            Color color3 = obj3;
            obj3 = color3;
            dictionary21.Add(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatCategory)((int)(2))), color3);
            obj3.r = 0f;
            bool flag10 = ColorUtility.TryParseHtmlString("#FFD700", out obj3);
            Color color4 = obj3;
            obj3 = color4;
            dictionary21.Add(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatCategory)((int)(3))), color4);
            obj3.r = 0f;
            bool flag11 = ColorUtility.TryParseHtmlString("#E50069", out obj3);
            Color color5 = obj3;
            obj3 = color5;
            dictionary21.Add(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatCategory)((int)(5))), color5);
            obj3.r = 0f;
            bool flag12 = ColorUtility.TryParseHtmlString("#4008FF", out obj3);
            Color color6 = obj3;
            obj3 = color6;
            dictionary21.Add(((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatCategory)((int)(4))), color6);
            MyColorUtility.statCategoryColors = dictionary21;
            obj3.r = 0f;
            bool flag13 = ColorUtility.TryParseHtmlString("#00B4FF", out obj3);
            MyColorUtility.hasteColor = obj3;
            obj3.r = 0f;
            bool flag14 = ColorUtility.TryParseHtmlString("#FF7F19", out obj3);
            MyColorUtility.magnetColor = obj3;
            obj3.r = 0f;
            bool flag15 = ColorUtility.TryParseHtmlString("#00FF41", out obj3);
            MyColorUtility.shieldColor = obj3;
            obj3.r = 0f;
            bool flag16 = ColorUtility.TryParseHtmlString("#00FF97", out obj3);
            MyColorUtility.timeFreezeColor = obj3;
            obj3.r = 0f;
            bool flag17 = ColorUtility.TryParseHtmlString("#FF1800", out obj3);
            MyColorUtility.healthColor = obj3;
            obj3.r = 0f;
            bool flag18 = ColorUtility.TryParseHtmlString("#FF42F0", out obj3);
            MyColorUtility.rageColor = obj3;
            obj3.r = 0f;
            bool flag19 = ColorUtility.TryParseHtmlString("#FFF814", out obj3);
            MyColorUtility.stonksColor = obj3;
            obj3.r = 0f;
            bool flag20 = ColorUtility.TryParseHtmlString("#FFFFFF", out obj3);
            MyColorUtility.newColor = obj3;
            obj3.r = 0f;
            bool flag21 = ColorUtility.TryParseHtmlString("#4dff97", out obj3);
            MyColorUtility.commonColor = obj3;
            obj3.r = 0f;
            bool flag22 = ColorUtility.TryParseHtmlString("#0ca7fa", out obj3);
            MyColorUtility.uncommonColor = obj3;
            obj3.r = 0f;
            bool flag23 = ColorUtility.TryParseHtmlString("#FF00F4", out obj3);
            MyColorUtility.rareColor = obj3;
            obj3.r = 0f;
            bool flag24 = ColorUtility.TryParseHtmlString("#ff2929", out obj3);
            MyColorUtility.epicColor = obj3;
            obj3.r = 0f;
            bool flag25 = ColorUtility.TryParseHtmlString("#FFE300", out obj3);
            MyColorUtility.legendaryColor = obj3;
            obj3.r = 0f;
            bool flag26 = ColorUtility.TryParseHtmlString("#ffd745", out obj3);
            MyColorUtility.interactOutlineColor = obj3;
            obj3.r = 0f;
            bool flag27 = ColorUtility.TryParseHtmlString("#bd2222", out obj3);
            MyColorUtility.interactDisabledOutlineColor = obj3;
            MyColorUtility.requirementCompletedColor = "#0ceb2d";
            MyColorUtility.requirementMissingColor = "#ff6a38";
            obj3.r = 0f;
            MyColorUtility.evadeColor.r = 0;
            MyColorUtility.evadeColor.g = 1.0f;
            MyColorUtility.evadeColor.b = 1.0f;
            MyColorUtility.evadeColor.a = 1.0f;
            bool flag28 = ColorUtility.TryParseHtmlString("#f06bff", out obj3);
            MyColorUtility.evadePhantomColor = obj3;
            obj3.r = 0f;
            bool flag29 = ColorUtility.TryParseHtmlString("#ff6d12", out obj3);
            MyColorUtility.critMegaColor = obj3;
            obj3.r = 0f;
            bool flag30 = ColorUtility.TryParseHtmlString("#ff0055", out obj3);
            MyColorUtility.bonkColor = obj3;
            obj3.r = 0f;
            bool flag31 = ColorUtility.TryParseHtmlString("#d063ff", out obj3);
            MyColorUtility.poisonColor = obj3;
            obj3.r = 0f;
            bool flag32 = ColorUtility.TryParseHtmlString("#fc9d3d", out obj3);
            MyColorUtility.fireColor = obj3;
            obj3.r = 0f;
            bool flag33 = ColorUtility.TryParseHtmlString("#b50000", out obj3);
            MyColorUtility.executeColor = obj3;
            obj3.r = 0f;
            bool flag34 = ColorUtility.TryParseHtmlString("#42ff91", out obj3);
            MyColorUtility.echoColor = obj3;
            obj3.r = 0f;
            bool flag35 = ColorUtility.TryParseHtmlString("#ff0000", out obj3);
            MyColorUtility.bloodmarkColor = obj3;
            obj3.r = 0f;
            bool flag36 = ColorUtility.TryParseHtmlString("#FF0C00", out obj3);
            MyColorUtility.warningRed = obj3;
            obj3.r = 0f;
            bool flag37 = ColorUtility.TryParseHtmlString("#4275f5", out obj3);
            MyColorUtility.warningBlue = obj3;
            obj3.r = 0f;
            bool flag38 = ColorUtility.TryParseHtmlString("#d91cff", out obj3);
            MyColorUtility.warningMagenta = obj3;
            obj3.r = 0f;
            bool flag39 = ColorUtility.TryParseHtmlString("#ffffff", out obj3);
            MyColorUtility.warningWhite = obj3;
            obj3.r = 0f;
            bool flag40 = ColorUtility.TryParseHtmlString("#fff82b", out obj3);
            MyColorUtility.warningYellow = obj3;
            obj3.r = 0f;
            bool flag41 = ColorUtility.TryParseHtmlString("#CCFFD0", out obj3);
            MyColorUtility.easyColor = obj3;
            obj3.r = 0f;
            bool flag42 = ColorUtility.TryParseHtmlString("#009DFF", out obj3);
            MyColorUtility.mediumColor = obj3;
            obj3.r = 0f;
            bool flag43 = ColorUtility.TryParseHtmlString("#FF1027", out obj3);
            MyColorUtility.hardColor = obj3;
            obj3.r = 0f;
            bool flag44 = ColorUtility.TryParseHtmlString("#FFE000", out obj3);
            MyColorUtility.cookedColor = obj3;
            obj3.r = 0f;
            bool flag45 = ColorUtility.TryParseHtmlString("#E7E7E7", out obj3);
            MyColorUtility.rankTier1Color = obj3;
            obj3.r = 0f;
            bool flag46 = ColorUtility.TryParseHtmlString("#31FF6C", out obj3);
            MyColorUtility.rankTier2Color = obj3;
            obj3.r = 0f;
            bool flag47 = ColorUtility.TryParseHtmlString("#2AC8FF", out obj3);
            MyColorUtility.rankTier3Color = obj3;
            obj3.r = 0f;
            bool flag48 = ColorUtility.TryParseHtmlString("#FF25B5", out obj3);
            MyColorUtility.rankTier4Color = obj3;
            obj3.r = 0f;
            bool flag49 = ColorUtility.TryParseHtmlString("#FF3928", out obj3);
            MyColorUtility.rankTier5Color = obj3;
            obj3.r = 0f;
            bool flag50 = ColorUtility.TryParseHtmlString("#FFED28", out obj3);
            MyColorUtility.rankTier6Color = obj3;
        }
    }
}
