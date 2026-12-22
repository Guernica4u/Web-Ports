using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
    public partial class ChestUtility
    {
        public static EEncounter ChestTypeToEncounter(EChest chestType)
        {
            switch (chestType)
            {
                case EChest.Normal: return (EEncounter)3;
                case EChest.Corrupt: return (EEncounter)5;
                case EChest.Free: return (EEncounter)4;
                case EChest.FreeCrypt: return (EEncounter)10;
                case EChest.Ghost: return (EEncounter)11;
                default: throw new Exception("Chest type not implemented: " + chestType.ToString());
            }
        }

        public static EChest EncounterToChestType(EEncounter encounter)
        {
            int n = (int)encounter - 3;
            if (n > 8) throw new Exception("Chest type not implemented: " + encounter.ToString());
            switch (n)
            {
                case 0: return (EChest)0;
                case 1: return (EChest)2;
                case 2: return (EChest)1;
                case 3:
                case 4:
                case 5:
                case 6:
                    throw new Exception("Chest type not implemented: " + encounter.ToString());
                case 7: return (EChest)3;
                default: return (EChest)4;
            }
        }

        public static void OpenChestNoAnimation(EChest chestType)
        {
            ItemData item;
            try
            {
                item = ItemUtility.GetRandomChestItem(chestType, PlayerStats.GetStat(EStat.Luck));
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
                item = DataManager.Instance.unsortedItems[0];
            }
            if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null
                && MyPlayer.Instance.inventory.itemInventory != null && item != null)
            {
                MyPlayer.Instance.inventory.itemInventory.AddItem(item.eItem);
            }
        }
    }

    public partial class InteractablePot
    {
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
    }

    public partial class DetectInteractables
    {
        public void Update()
        {
            if (this.animateOverTime > this.animationTime)
            {
                this.animationTime = Mathf.Clamp(this.animationTime + MyTime.deltaTime, 0f, this.animateOverTime);
                if (this.animationTime >= this.animateOverTime && this.currentInteractable == null)
                {
                    this.uiParent.gameObject.SetActive(false);
                    return;
                }
            }
            if (this.uiParent == null) return;
            if (this.currentInteractable == null)
            {
                float k = Mathf.Clamp01(Easing.InOutCirc(this.animationTime / this.animateOverTime));
                this.uiParent.transform.localScale = new Vector3(
                    (this.toScale.x - this.fromScale.x) * k + this.fromScale.x,
                    (this.toScale.y - this.fromScale.y) * k + this.fromScale.y,
                    (this.toScale.z - this.fromScale.z) * k + this.fromScale.z);
                return;
            }
            BaseInteractable ci = this.currentInteractable;
            if (ci != null)
            {
                this.uiParent.transform.position = ci.transform.position + ci.textOffsetCalculated + new Vector3(0f, 3f, 0f);
                float k = Mathf.Clamp01(Easing.InOutCirc(this.animationTime / this.animateOverTime));
                this.uiParent.transform.localScale = new Vector3(
                    (this.toScale.x - this.fromScale.x) * k + this.fromScale.x,
                    (this.toScale.y - this.fromScale.y) * k + this.fromScale.y,
                    (this.toScale.z - this.fromScale.z) * k + this.fromScale.z);
            }
        }

        public void FixedUpdate()
        {
            Collider[] colliders = Physics.OverlapSphere(this.transform.position, this.interactableRange, (int)this.whatIsInteractable);
            if (this.currentInteractable != null && !this.currentInteractable.CompareTag(this.tagInteractable))
            {
                this.StopHovering();
            }
            GameObject best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                if (!collider.gameObject.CompareTag(this.tagInteractable)) continue;
                Vector3 closest = collider.ClosestPoint(this.transform.position);
                float dist = Vector3.Distance(this.transform.position, closest);
                if (bestDist > dist)
                {
                    BaseInteractable candidate = collider.gameObject.GetComponent<BaseInteractable>();
                    if (candidate != null && candidate.CanInteract())
                    {
                        best = collider.gameObject;
                        bestDist = dist;
                    }
                }
            }
            if (this.currentInteractable != null && best != this.currentInteractable.gameObject)
            {
                this.StopHovering();
            }
            if (best != null)
            {
                if (this.currentInteractable != null && this.currentInteractable.gameObject == best) return;
                this.currentInteractable = best.GetComponent<BaseInteractable>();
                this.currentInteractable.StartHover(this);
                this.animationTime = 0f;
                this.RefreshGlyphContainer();
                this.uiParent.gameObject.SetActive(true);
                this.uiParent.transform.localScale = Vector3.zero;
                this.fromScale = this.uiParent.transform.localScale;
                this.toScale = Vector3.one;
                return;
            }
            this.currentInteractable = null;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Chests
{
    public partial class InteractableChest
    {
        public void Start()
        {
            base.Start();
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                this.gameObject.SetActive(false);
            }
            if (this.chestType == EChest.FreeCrypt) return;
            this.transform.Rotate(new Vector3(0f, 0f, (float)UnityEngine.Random.Range(0, 360)), Space.Self);
            this.transform.Rotate(new Vector3(
                UnityEngine.Random.Range(-this.rotation, this.rotation),
                UnityEngine.Random.Range(-this.rotation, this.rotation),
                UnityEngine.Random.Range(-this.rotation, this.rotation)), Space.Self);
            this.icon.rotation = Quaternion.LookRotation(Vector3.up);
        }

        public void OnChestWindowClose()
        {
            if (!this.opening) return;
            bool freeOpen = false;
            ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;
            if (itemInventory.items.ContainsKey(EItem.Key))
            {
                ItemKey itemKey = (ItemKey)itemInventory.items[EItem.Key];
                if (itemKey.currentChance > MyRandom.random.NextDouble())
                {
                    UnityEngine.Object.Instantiate(EffectManager.Instance.wuiFreeChest,
                        this.transform.position + Vector3.up * 1.5f, Quaternion.identity);
                    freeOpen = true;
                }
            }
            if (!freeOpen)
            {
                int price = (this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt) ? 0 : MoneyUtility.GetChestPrice();
                MyPlayer.Instance.inventory.ChangeGold(-price);
            }
            if (this.chestType != EChest.Free && this.chestType != EChest.FreeCrypt && !freeOpen)
            {
                MoneyUtility.chestsPurchased++;
                Action a = MoneyUtility.A_ChestPriceIncreased;
                if (a != null) a();
            }
            UnityEngine.Object.Destroy(this.gameObject);
        }
    }
}
