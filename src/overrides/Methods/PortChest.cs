using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported chest flow (ChestOpening, ChestWindowUi, InteractableChest, ChestItem, OpenChest).
// Branch structure and every lost constant were checked against the machine code with tools/disasm.py.

public partial class ChestOpening
{
    public void SetChest(EChest chestType)
    {
        this.gameObject.SetActive(true);
        switch (chestType)
        {
            case EChest.Normal:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matNormal;
                break;
            case EChest.Corrupt:
                this.chestRenderer.sharedMesh = this.meshEvil;
                this.chestRenderer.material = this.matEvil;
                break;
            case EChest.Free:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFree;
                break;
            case EChest.FreeCrypt:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFreeCrypt;
                break;
            case EChest.Ghost:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matGhost;
                break;
        }
        this.spinning = false;
        this.opened = false;
        this.itemIcon.transform.localPosition = Vector3.zero;
        this.itemIcon.transform.localScale = Vector3.zero;
        this.fxFinal.SetActive(false);
        this.backgroundParticles.SetActive(false);
        this.itemShine.gameObject.SetActive(false);
        this.chestAnimator.Play("Intro", 0, 0f);
    }

    public void SetRender(EChest chest)
    {
        switch (chest)
        {
            case EChest.Normal:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matNormal;
                return;
            case EChest.Corrupt:
                this.chestRenderer.sharedMesh = this.meshEvil;
                this.chestRenderer.material = this.matEvil;
                return;
            case EChest.Free:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFree;
                return;
            case EChest.FreeCrypt:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFreeCrypt;
                return;
            case EChest.Ghost:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matGhost;
                return;
        }
    }

    public void OpenChest(ItemData itemData)
    {
        this.canSkip = false;
        this.skipped = false;
        this.itemData = itemData;
        this.chestAnimator.Play("Open");
        this.StartCoroutine(this.AnimateOpening(itemData));
        this.rollingItems = RunUnlockables.availableItems[itemData.rarity].ToList();
        if (this.rollingItems.Count > 2)
        {
            this.rollingItems.Remove(itemData);
        }
        this.rollingItems = this.rollingItems.OrderBy(x => MyRandom.random.Next()).ToList();
    }

    public void Update()
    {
        if (this.canSkip && SaveManager.__field_Instance != null && SaveManager.__field_Instance.config != null)
        {
            if (MyInputManager.GetButtonDown(MyInputManager.Interact) || Input.GetMouseButtonDown(0))
            {
                this.skipped = true;
            }
        }
        if (this.opened)
        {
            float speed = this.itemData.rarity == EItemRarity.Common ? 2f
                : this.itemData.rarity == EItemRarity.Rare ? 1.4f : 1f;
            float t = Mathf.Clamp01(Time.deltaTime * speed);
            this.itemIcon.transform.localPosition = Vector3.Lerp(this.itemIcon.transform.localPosition, this.desiredPosition, t);
            this.itemIcon.transform.localScale = Vector3.Lerp(this.itemIcon.transform.localScale, Vector3.one, t);
        }
        if (this.spinning && Time.time > this.nextIconUpdate)
        {
            int idx;
            if (this.rollingItems.Count == 1)
            {
                idx = 0;
            }
            else
            {
                int old = this.index;
                this.index = old + 1;
                this.nextIconUpdate = Time.time + 0.06f;
                idx = old % this.rollingItems.Count;
            }
            this.itemIcon.texture = this.rollingItems[idx].GetIcon();
        }
        this.desiredFov = Mathf.Lerp(this.desiredFov, this.defaultFov, Mathf.Clamp01(Time.deltaTime * 14f));
        this.cam.fieldOfView = Mathf.Lerp(this.cam.fieldOfView, this.desiredFov, Mathf.Clamp01(Time.deltaTime * 15f));
    }
}

public partial class ChestWindowUi
{
    public void Awake()
    {
        ChestOpening.A_ChestFinished += this.OpeningFinished;
    }

    public void OnDestroy()
    {
        ChestOpening.A_ChestFinished -= this.OpeningFinished;
    }

    public override void Open(EEncounter encounterType)
    {
        this.chestOpening.gameObject.SetActive(true);
        this.gameObject.SetActive(true);
        this.chestType = ChestUtility.EncounterToChestType(encounterType);
        this.chestOpening.SetChest(this.chestType);
        this.b_take.gameObject.SetActive(false);
        this.b_leave.gameObject.SetActive(false);
        this.b_open.gameObject.SetActive(false);
        this.b_banish.gameObject.SetActive(false);
        this.t_itemName.CrossFadeAlpha(0f, 0f, true);
        this.t_itemDesc.CrossFadeAlpha(0f, 0f, true);
        this.t_itemRarity.CrossFadeAlpha(0f, 0f, true);
        ControllerShaker.Shake(0, 0.4f, 0.35f);
        this.Invoke("ShowOpenButton", 0.35f);
        if (ChestWindowUi.A_Open != null)
        {
            ChestWindowUi.A_Open();
        }
    }

    public void ShowOpenButton()
    {
        this.b_open.gameObject.SetActive(true);
    }

    public override void OnClose()
    {
        this.gameObject.SetActive(false);
        MyInputManager.RefreshHorizontalNavigationForChests(false);
        if (ChestWindowUi.A_Close != null)
        {
            ChestWindowUi.A_Close();
        }
    }

    public void OpeningFinished(ItemData unused)
    {
        this.b_take.gameObject.SetActive(true);
        this.b_banish.gameObject.SetActive(true);
        if (this.levelupScreen != null)
        {
            this.b_banish.SetAmount(MyPlayer.Instance.inventory.banishes,
                this.levelupScreen.GetShopToolPrice(MyPlayer.Instance.inventory.banishesUsed));
            ButtonManager.ForceHoverButton(this.b_take.GetComponent<MyButton>());
            ControllerShaker.StopShakes();
            ControllerShaker.Shake(0, 0.7f, 0.25f);
            this.StartCoroutine(this.AnimateText());
        }
    }

    public void TakeButton()
    {
        MyPlayer.Instance.inventory.itemInventory.AddItem(this.itemData.eItem);
        UiManager.Instance.encounterWindows.RewardFinished();
    }

    public void DiscardButton()
    {
        UnityEngine.Object.Instantiate(EffectManager.Instance.chestDiscard,
            MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f,
            Quaternion.identity);
        UiManager.Instance.encounterWindows.RewardFinished();
    }

    public void BanishButton()
    {
        if (MyPlayer.Instance.inventory.banishes > 0)
        {
            int price = this.levelupScreen.GetShopToolPrice(this.levelupScreen.GetBanishesUsed());
            if ((float)price <= MyPlayer.Instance.inventory.__field_gold)
            {
                MyPlayer.Instance.inventory.ChangeGold(-price);
                RunUnlockables.BanishItem(this.itemData);
                this.levelupScreen.DecrementBanishes();
                UiManager.Instance.encounterWindows.RewardFinished();
                EffectManager.Instance.BanishItem(this.itemData);
                return;
            }
        }
        AlwaysUi.Instance.UiTextPopup.SetText(
            LocalizationUtility.GetLocalizedString("PopupText", "NO_BANISHES"),
            this.b_banish.transform.position, Color.white, 1f);
    }

    public sealed partial class _AnimateText_d__21
    {
        bool IEnumerator.MoveNext()
        {
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    this.__4__this.t_itemName.text = this.__4__this.itemData.GetName();
                    this.__4__this.t_itemDesc.text = this.__4__this.itemData.GetDescription();
                    this.__4__this.t_itemRarity.text = LocalizationUtility.GetRarity(this.__4__this.itemData.rarity);
                    this.__4__this.t_itemRarity.color = MyColorUtility.GetItemRarityColor(this.__4__this.itemData.rarity);
                    this.__4__this.StartCoroutine(this.__4__this.AnimateSingleTextObject(this.__4__this.t_itemRarity, 0.35f));
                    this.__4__this.StartCoroutine(this.__4__this.AnimateSingleTextObject(this.__4__this.t_itemName, 0.35f));
                    this.__2__current = new WaitForSeconds(0.25f);
                    this.__1__state = 1;
                    return true;
                case 1:
                    this.__1__state = -1;
                    this.__2__current = this.__4__this.StartCoroutine(this.__4__this.AnimateSingleTextObject(this.__4__this.t_itemDesc, 0.35f));
                    this.__1__state = 2;
                    return true;
                default:
                    this.__1__state = -1;
                    return false;
            }
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Chests
{
    public partial class InteractableChest
    {
        public void Awake()
        {
            ChestWindowUi.A_Close += this.OnChestWindowClose;
        }

        public void OnDestroy()
        {
            base.OnDestroy();
            ChestWindowUi.A_Close -= this.OnChestWindowClose;
        }

        public override bool Interact()
        {
            if (!this.CanAfford())
            {
                AlwaysUi.Instance.UiTextPopup.SetText(
                    LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"),
                    new Vector3(UnityEngine.Device.Screen.width * 0.55f, UnityEngine.Device.Screen.height * 0.55f, 0f),
                    MyColorUtility.interactDisabledOutlineColor, 0.75f);
                return false;
            }
            this.opening = true;
            if (SaveManager.__field_Instance.config.cfGameSettings.skip_chest_animation == 1)
            {
                ChestUtility.OpenChestNoAnimation(this.chestType);
                this.OnChestWindowClose();
            }
            else
            {
                UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(this.chestType));
            }
            if (this.chestType != EChest.Free && this.chestType != EChest.FreeCrypt)
            {
                if (InteractableChest.A_ChestBought != null)
                {
                    InteractableChest.A_ChestBought();
                }
            }
            if (InteractableChest.A_ChestOpened != null)
            {
                InteractableChest.A_ChestOpened();
            }
            return true;
        }

        public void OpenChestImplementation()
        {
            if (SaveManager.__field_Instance.config.cfGameSettings.skip_chest_animation == 1)
            {
                ChestUtility.OpenChestNoAnimation(this.chestType);
                this.OnChestWindowClose();
                return;
            }
            UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(this.chestType));
        }

        public override string GetInteractString()
        {
            bool canAfford = this.CanAfford();
            int price = this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt
                ? 0 : MoneyUtility.GetChestPrice();
            if (canAfford)
            {
                return string.Format("{0}<sprite name=gold></color>", price);
            }
            return string.Format("<color=red>{0}<sprite name=gold></color>", price);
        }

        public void FixedUpdate()
        {
            if (this.detectInteractables == null) return;
            if (!this.CanAfford())
            {
                this.isHoveringAndCantAfford = true;
            }
            if (this.isHoveringAndCantAfford && this.CanAfford())
            {
                this.isHoveringAndCantAfford = false;
                this.RefreshInteractable();
            }
        }

        public override Color GetColor()
        {
            return this.CanAfford() ? MyColorUtility.interactOutlineColor : MyColorUtility.interactDisabledOutlineColor;
        }

        public int GetPrice()
        {
            if (this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt)
            {
                return 0;
            }
            return MoneyUtility.GetChestPrice();
        }

        public bool CanAfford()
        {
            int price = this.chestType == EChest.Free || this.chestType == EChest.FreeCrypt
                ? 0 : MoneyUtility.GetChestPrice();
            return MyPlayer.Instance.inventory.__field_gold >= (float)price;
        }

        public override bool ShowInDebug()
        {
            return this.isShownInDebug;
        }

        public override string GetDebugName()
        {
            return this.isInCrypt ? InteractableChest.debugNameCrypt : InteractableChest.debugName;
        }

        public void OnDisable()
        {
            if (this.ShowInDebug() && !this.opening)
            {
                if (BaseInteractable.A_DebugDisable != null)
                {
                    BaseInteractable.A_DebugDisable(this.GetDebugName());
                }
            }
        }

        public override bool CanInteract()
        {
            if (ChallengesTracker.HasChallengeModifier("no_items"))
            {
                return false;
            }
            return base.CanInteract();
        }
    }
}

public partial class ChestItem
{
    public void Set(ItemData itemData, int amount)
    {
        this.icon.texture = itemData.icon;
        this.t_amountText.color = Color.white;
        if (amount < 0)
        {
            this.t_amountText.color = Color.red;
        }
        this.t_amountText.text = amount.ToString();
        this.audioSource.clip = amount > 0 ? this.clipPositive : this.clipNegative;
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
    public partial class OpenChest
    {
        public void Awake()
        {
            this.readyForPickupTime = MyTime.time + this.delay;
        }

        public void OnTriggerStay(Collider other)
        {
            if (this.pickedup) return;
            if (MyTime.time <= this.readyForPickupTime) return;
            if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;
            if (SaveManager.__field_Instance.config.cfGameSettings.skip_chest_animation == 1)
            {
                ChestUtility.OpenChestNoAnimation(this.chestType);
            }
            else
            {
                UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(this.chestType));
            }
            this.gameObject.SetActive(false);
            if (OpenChest.A_Open != null)
            {
                OpenChest.A_Open();
            }
        }

        public bool CanPickup()
        {
            if (this.pickedup) return false;
            return MyTime.time > this.readyForPickupTime;
        }
    }
}
