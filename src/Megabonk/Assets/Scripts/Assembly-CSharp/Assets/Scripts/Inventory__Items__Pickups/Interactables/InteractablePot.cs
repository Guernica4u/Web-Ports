using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5694

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.HUD;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{

    public partial class InteractablePot : BaseInteractable
    {
        public GameObject goldPrefab; // 0x58
        public GameObject xpPrefab; // 0x60
        public GameObject hpPrefab; // 0x68
        public GameObject silverPrefab; // 0x70
        public GameObject potBreakFx; // 0x78
        [global::System.NonSerialized] public bool broken; // 0x80
        public bool isBig; // 0x81
        public bool isSilver; // 0x82
        public LocalizedString localizedString; // 0x88
        [global::System.NonSerialized] public string potLuckMovingStatName; // 0x90
        [global::System.NonSerialized] public float luckPerPot; // 0x98
        public bool isInCrypt; // 0x9c
        public static string debugName; // static @0x0
        public static string debugNameSilver; // static @0x8
        public static string debugNameCrypt; // static @0x10
        public static string debugGraveyardName; // static @0x18
        // RVA: 0x472340 VA: 0x180472340 Slot: 4
        public override bool Interact()
        {
            if (this.broken) return false;
            this.broken = true;
            UnityEngine.Object.Destroy(this.gameObject);
            UnityEngine.Object.Instantiate(this.potBreakFx, this.transform.position + Vector3.up, Quaternion.identity);
            if (this.isSilver)
            {
                UnityEngine.Object.Instantiate(this.silverPrefab, this.transform.position + Vector3.up, Quaternion.identity);
                MoneyUtility.SpawnSilverNoTimerImpact(this.isBig ? 2 : 1, this.transform.position);
                return true;
            }
            double roll = MyRandom.random.NextDouble();
            bool noXp = ChallengesTracker.HasChallengeModifier("no_xp");
            if (roll <= 0.45 && !noXp)
            {
                int xp = MyPlayer.Instance.inventory.playerXp.xp;
                int nextTotal = XpUtility.XpToNextLevelTotal(xp);
                int baseXp = Mathf.RoundToInt((float)nextTotal * 0.075f);
                float mult = this.isBig ? 2f : 1f;
                ItemBase pumpkinItem = MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Pumpkin);
                if (pumpkinItem is ItemPumpkin pumpkin)
                    mult *= pumpkin.GetRewardMultiplier();
                int totalXp = Mathf.RoundToInt((float)(baseXp + 3) * mult);
                int count = totalXp < 10 ? totalXp : 10;
                int perPickup = Mathf.RoundToInt((float)totalXp / (float)count);
                UnityEngine.Object.Instantiate(this.xpPrefab, this.transform.position + Vector3.up, Quaternion.identity);
                for (int i = 0; i < count; i++)
                {
                    Pickup pickup = PickupManager.Instance.SpawnPickup(EPickup.Xp, this.transform.position + Vector3.up, perPickup, true, 0.25f);
                    if (pickup != null)
                    {
                        pickup.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
                    }
                }
            }
            else if (roll <= 0.9 || noXp)
            {
                UnityEngine.Object.Instantiate(this.goldPrefab, this.transform.position + Vector3.up, Quaternion.identity);
                MoneyUtility.SpawnMoney(MoneyUtility.GetPotMoney(this.isBig), this.transform.position);
            }
            else
            {
                UnityEngine.Object.Instantiate(this.hpPrefab, this.transform.position + Vector3.up, Quaternion.identity);
                this.SpawnStuff(EPickup.Health, 1, 0.5f, 1);
            }
            float luck = (MapController.index * 0.5f + 0.5f) * this.luckPerPot * (this.isBig ? 1.5f : 1f);
            StatModifier sm = new StatModifier
            {
                modification = luck,
                stat = EStat.Luck,
                modifyType = EStatModifyType.Flat
            };
            MyPlayer.Instance.inventory.statInventory.ChangeStat(sm, true, 0f, false);
            UiManager.Instance.scoreUi.AddScore(sm, true, false, 0.8f);
            return true;
        }
        // RVA: 0x472170 VA: 0x180472170
        public void GiveLuck()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            bool flag1 = this.isBig;
            float real1 = ((float)(MapController.index) * 0.5f + 0.5f) * this.luckPerPot;
            float real2 = !flag1 ? real1 : ((float)(MapController.index) * 0.5f + 0.5f) * this.luckPerPot * 1.5f;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.modification = real2;
                statModifier1.stat = EStat.Luck;
                statModifier1.modifyType = EStatModifyType.Flat;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj5;
                    if (myPlayer1.inventory == null)
                    {
                        obj5 = myPlayer1.inventory;
                    }
                    else
                    {
                        StatInventory statInventory1 = myPlayer1.inventory.statInventory;
                        if (statInventory1 == null)
                        {
                            obj5 = myPlayer1.inventory;
                        }
                        else
                        {
                            byte num2 = 0;
                            statInventory1.ChangeStat(statModifier1, true, 0f, false);
                            if (UiManager.Instance == null)
                            {
                                var obj7 = UiManager.Instance;
                            }
                            else
                            {
                                ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                                if (scoreUi1 != null)
                                {
                                    num2 = ((byte)(0.8f));
                                    scoreUi1.AddScore(statModifier1, true, false, num2);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x471FC0 VA: 0x180471FC0
        public int GetXp()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj6;
                    if (myPlayer1.inventory == null)
                    {
                        obj6 = myPlayer1.inventory;
                    }
                    else
                    {
                        PlayerXp playerXp1 = myPlayer1.inventory.playerXp;
                        if (playerXp1 == null)
                        {
                            obj6 = myPlayer1.inventory;
                        }
                        else
                        {
                            int num1 = playerXp1.xp;
                            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
                            int num2 = XpUtility.XpToNextLevelTotal(num1);
                            int num3 = Mathf.RoundToInt((float)(num2) * 0.075f);
                            float real1 = this.isBig ? 2.0f : 1.0f;
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                if (myPlayer2.inventory == null)
                                {
                                    obj6 = myPlayer2.inventory;
                                }
                                else
                                {
                                    ItemInventory itemInventory1 = myPlayer2.inventory.itemInventory;
                                    if (itemInventory1 == null)
                                    {
                                        obj6 = myPlayer2.inventory;
                                    }
                                    else
                                    {
                                        float real2;
                                        ItemBase itemBase1 = itemInventory1.GetItem(EItem.Pumpkin);
                                        if (itemBase1 == null)
                                        {
                                            real2 = real1;
                                        }
                                        else
                                        {
                                            object obj12;
                                            Type type1 = itemBase1.GetType();
                                            if (unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(ItemPumpkin)))))))
                                            {
                                                obj12 = global::WebPort.Raw.Depth(typeof(ItemPumpkin));
                                                real2 = real1;
                                            }
                                            else
                                            {
                                                int num4 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(ItemPumpkin))));
                                                System.Type num5 = global::WebPort.Raw.HierAt((System.Type)(object)(type1), typeof(ItemPumpkin));
                                                if (num5 != typeof(ItemPumpkin))
                                                {
                                                    obj12 = itemBase1.GetType();
                                                    real2 = real1;
                                                }
                                                else
                                                {
                                                    float real3 = (float)((object)(itemBase1) is global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemPumpkin __p11772 ? __p11772.GetRewardMultiplier() : ((global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemWrench)(object)(itemBase1)).GetChargeRewardMultiplier());
                                                    real2 = real1 * real3;
                                                }
                                            }
                                        }
                                        return Mathf.RoundToInt((float)((num3 + 0x3)) * real2); /* tail */
                                    }
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x473010 VA: 0x180473010
        public void SpawnStuff(EPickup ePickup, int value, float pickupDelay, int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            int num1 = 0;
            while (true)
            {
                if (unchecked((int)(ePickup)) == 0)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
                    PickupManager pickupManager1 = PickupManager.Instance;
                    Transform transform1 = this.transform;
                    if (transform1 == null)
                    {
                        break;
                    }
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x + Vector3.up.x;
                    float real2 = vector31.y + Vector3.up.y;
                    float real3 = vector31.z + Vector3.up.z;
                    if (pickupManager1 == null)
                    {
                        float real4 = vector31.z;
                        float real5 = vector31.y;
                        float real6 = vector31.x;
                        break;
                    }
                    float real11 = vector31.z;
                    float real12 = vector31.y;
                    float real13 = vector31.x;
                    float real14 = vector31.x + Vector3.up.x;
                    float real15 = vector31.y + Vector3.up.y;
                    float real16 = vector31.z + Vector3.up.z;
                    Pickup pickup1 = (pickupManager1).SpawnPickup(EPickup.Xp, new Vector3 { x = real1, y = real2, z = real3 }, value, true, pickupDelay);
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (pickup1 != null)
                    {
                        if (GameManager.Instance == null)
                        {
                            var obj15 = GameManager.Instance;
                            break;
                        }
                        MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
                        if (myPlayer1 == null)
                        {
                            break;
                        }
                        Transform transform2 = myPlayer1.transform;
                        if (pickup1 == null)
                        {
                            break;
                        }
                        pickup1.StartFollowingPlayer(transform2);
                    }
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                    EffectManager effectManager1 = EffectManager.Instance;
                    Transform transform3 = this.transform;
                    if (transform3 == null)
                    {
                        break;
                    }
                    Vector3 vector32 = transform3.position;
                    float real17 = vector32.x + Vector3.up.x;
                    float real18 = vector32.y + Vector3.up.y;
                    float real19 = vector32.z + Vector3.up.z;
                    if (effectManager1 == null)
                    {
                        float real20 = vector32.z;
                        float real21 = vector32.y;
                        float real22 = vector32.x;
                        break;
                    }
                    float real26 = vector32.z;
                    float real27 = vector32.y;
                    float real28 = vector32.x;
                    float real29 = vector32.x + Vector3.up.x;
                    float real30 = vector32.y + Vector3.up.y;
                    float real31 = vector32.z + Vector3.up.z;
                    effectManager1.SpawnPickupOrb(ePickup, new Vector3 { x = real17, y = real18, z = real19 });
                }
                if (!(num1 + 1 < amount))
                {
                    return;
                }
                num1 += 1;
            }
            throw new NullReferenceException();
        }
        // RVA: 0x471F90 VA: 0x180471F90 Slot: 5
        public override string GetInteractString()
        {
            if (this.localizedString == null)
            {
                throw new NullReferenceException();
            }
            return this.localizedString.GetLocalizedString(); /* tail */
        }
        // RVA: 0x473000 VA: 0x180473000 Slot: 8
        public override bool ShowInDebug()
        {
            return !this.isSilver;
        }
        // RVA: 0x471DC0 VA: 0x180471DC0 Slot: 9
        public override string GetDebugName()
        {
            unsafe
            {
                if (this.isSilver)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                    return InteractablePot.debugNameSilver;
                }
                if (this.isInCrypt)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                    return InteractablePot.debugNameCrypt;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapData mapData1 = MapController.__field_currentMap;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (mapData1 != null)
                {
                    var obj2 = (global::Assets.Scripts.Managers.MapController.__field_currentMap);
                    if (obj2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = ((int)obj2.eMap);
                    if (num1 == 8)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                        return InteractablePot.debugGraveyardName;
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                return InteractablePot.debugName;
            }
        }
        // RVA: 0x472F70 VA: 0x180472F70
        public void OnDisable()
        {
            unsafe
            {
                if (this.ShowInDebug())
                {
                    if (!(this.broken))
                    {
                        Action<string> action11 = BaseInteractable.A_DebugDisable;
                        if (action11 != null)
                        {
                            Action<string> action12 = BaseInteractable.A_DebugDisable;
                            string text1 = this.GetDebugName();
                            action12.Invoke(text1);
                        }
                    }
                }
                return;
            }
        }
        // RVA: 0x473440 VA: 0x180473440
        public InteractablePot() : base()
        {
            this.potLuckMovingStatName = "PotLuck";
            this.luckPerPot = 0.005f;
        }
        // RVA: 0x473310 VA: 0x180473310
        static InteractablePot()
        {
            InteractablePot.debugName = "Pots";
            InteractablePot.debugNameSilver = "Silver Pots";
            InteractablePot.debugNameCrypt = "Crypt Pots";
            InteractablePot.debugGraveyardName = "Pumpkin";
        }
    }
}
