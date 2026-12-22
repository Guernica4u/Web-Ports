using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;

// Hand-ported UI members. Lost constants were recovered from the machine code.
public partial class CharacterStatsUI
{
    public void OnValidate()
    {
        this.statContainers = new List<StatContainer>();
        this.statContainers.AddRange(this.GetComponentsInChildren<StatContainer>());
    }
}

public partial class ChestOpening
{
    // iterator state machine for AnimateEffects: reveal the chest fx tier by tier, then the
    // item-shine / audio buildup, with a short wait between tiers.
    public sealed partial class _AnimateEffects_d__54
    {
        bool IEnumerator.MoveNext()
        {
            ChestOpening chest = this.__4__this;
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    chest.sfxOpen.Play();
                    this.__2__current = new WaitForSeconds(0.4f);
                    this.__1__state = 1;
                    return true;

                case 1:
                    this.__1__state = -1;
                    if (this.itemData.rarity == EItemRarity.Corrupted)
                    {
                        chest.fxCorrupted.SetActive(true);
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                        chest.desiredFov = 35f;
                        return this.UiC_Buildup(chest);
                    }
                    chest.fxCommon.SetActive(true);
                    chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                    chest.desiredFov = 35f;
                    if (this.itemData.rarity != EItemRarity.Common)
                    {
                        this.__2__current = new WaitForSeconds(chest.timeBetweenTiers);
                        this.__1__state = 2;
                        return true;
                    }
                    goto case 2;

                case 2:
                    this.__1__state = -1;
                    if (this.itemData.rarity > EItemRarity.Common)
                    {
                        chest.fxCommon.SetActive(false);
                        chest.fxRare.SetActive(true);
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                        chest.desiredFov = 35f;
                        if (this.itemData.rarity != EItemRarity.Rare)
                        {
                            this.__2__current = new WaitForSeconds(chest.timeBetweenTiers);
                            this.__1__state = 3;
                            return true;
                        }
                    }
                    goto case 3;

                case 3:
                    this.__1__state = -1;
                    if (this.itemData.rarity > EItemRarity.Rare)
                    {
                        chest.fxRare.SetActive(false);
                        chest.fxEpic.SetActive(true);
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                        chest.desiredFov = 35f;
                        if (this.itemData.rarity != EItemRarity.Epic)
                        {
                            this.__2__current = new WaitForSeconds(chest.timeBetweenTiers);
                            this.__1__state = 4;
                            return true;
                        }
                    }
                    goto case 4;

                case 4:
                    this.__1__state = -1;
                    if (this.itemData.rarity > EItemRarity.Epic)
                    {
                        chest.fxEpic.SetActive(false);
                        chest.fxLegendary.SetActive(true);
                        chest.desiredFov = 35f;
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                    }
                    return this.UiC_Buildup(chest);

                default:
                    this.__1__state = -1;
                    return false;
            }
        }

        private bool UiC_Buildup(ChestOpening chest)
        {
            AudioClip clip;
            switch (this.itemData.rarity)
            {
                case EItemRarity.Common: clip = chest.buildupCommon; break;
                case EItemRarity.Rare: clip = chest.buildupRare; break;
                case EItemRarity.Epic: clip = chest.buildupEpic; break;
                default: clip = chest.buildupLegendary; break;
            }
            chest.sfxBuildup.clip = clip;
            if (this.itemData.rarity == EItemRarity.Corrupted)
            {
                chest.sfxBuildup.clip = chest.buildupLegendary;
            }
            chest.sfxBuildup.Play();
            chest.backgroundParticles.SetActive(true);
            chest.spinning = true;
            chest.opened = true;
            chest.backgroundGlow.enableEmission = true;
            this.__2__current = null;
            this.__1__state = 5;
            return true;
        }
    }

    // iterator state machine for AnimateOpening: run the effects, then shake and wait while the
    // chest spins (skippable), then freeze on the final item and notify listeners.
    public sealed partial class _AnimateOpening_d__48
    {
        bool IEnumerator.MoveNext()
        {
            ChestOpening chest = this.__4__this;
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    ChestOpening._AnimateEffects_d__54 effects = new ChestOpening._AnimateEffects_d__54(0);
                    effects.__4__this = chest;
                    effects.itemData = this.itemData;
                    this.__2__current = effects;
                    this.__1__state = 1;
                    return true;

                case 1:
                    this.__1__state = -1;
                    chest.particlesCoinsParent.SetActive(true);
                    foreach (ParticleSystem ps in chest.psChestEmission)
                    {
                        ps.enableEmission = true;
                    }
                    if (SaveManager.__field_Instance != null && SaveManager.__field_Instance.progression != null)
                    {
                        if (MyStats.GetStat(EMyStat.chestsOpened.ToString()) > 10f)
                        {
                            chest.canSkip = true;
                        }
                    }
                    this._timer_5__2 = 0f;
                    this._waitTime_5__3 = 1.5f;
                    switch (this.itemData.rarity)
                    {
                        case EItemRarity.Rare: this._waitTime_5__3 = 2.26f; break;
                        case EItemRarity.Epic:
                        case EItemRarity.Legendary:
                        case EItemRarity.Corrupted: this._waitTime_5__3 = 3.005f; break;
                    }
                    ControllerShaker.Shake(1, 0.15f, this._waitTime_5__3);
                    goto case 2;

                case 2:
                    this.__1__state = -1;
                    if (this._waitTime_5__3 > this._timer_5__2)
                    {
                        if (!chest.skipped)
                        {
                            this._timer_5__2 += Time.deltaTime;
                            this.__2__current = null;
                            this.__1__state = 2;
                            return true;
                        }
                        chest.sfxBuildup.Stop();
                        switch (this.itemData.rarity)
                        {
                            case EItemRarity.Common: chest.sfxBuildup.clip = chest.skipCommon; break;
                            case EItemRarity.Rare: chest.sfxBuildup.clip = chest.skipRare; break;
                            case EItemRarity.Epic: chest.sfxBuildup.clip = chest.skipEpic; break;
                            case EItemRarity.Legendary: chest.sfxBuildup.clip = chest.skipLegendary; break;
                        }
                        chest.sfxBuildup.Play();
                    }
                    chest.canSkip = false;
                    chest.fxFinal.SetActive(true);
                    chest.spinning = false;
                    chest.itemShine.startColor = MyColorUtility.GetItemRarityColor(this.itemData.rarity);
                    chest.itemShine.gameObject.SetActive(true);
                    chest.fxCommon.SetActive(false);
                    chest.itemIcon.texture = this.itemData.icon;
                    foreach (ParticleSystem ps in chest.psChestEmission)
                    {
                        ps.enableEmission = false;
                    }
                    this.__2__current = new WaitForSeconds(0.1f);
                    this.__1__state = 3;
                    return true;

                case 3:
                    this.__1__state = -1;
                    chest.itemIcon.transform.localScale = Vector3.one * 1.75f;
                    chest.fxCommon.SetActive(false);
                    chest.fxRare.SetActive(false);
                    chest.fxEpic.SetActive(false);
                    chest.fxLegendary.SetActive(false);
                    chest.fxCorrupted.SetActive(false);
                    chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                    chest.backgroundGlow.enableEmission = false;
                    chest.desiredFov = 10f;
                    if (ChestOpening.A_ChestFinished != null)
                    {
                        ChestOpening.A_ChestFinished(this.itemData);
                    }
                    this.__2__current = new WaitForSeconds(1f);
                    this.__1__state = 4;
                    return true;

                default:
                    this.__1__state = -1;
                    return false;
            }
        }
    }
}

public partial class ItemsHud
{
    public unsafe void Start()
    {
        if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
        {
            foreach (EItem item in MyPlayer.Instance.inventory.itemInventory.items.Keys)
            {
                this.OnItemAdded(item);
            }
        }
        ItemInventory.A_ItemAdded += this.OnItemAdded;
        ItemInventory.A_ItemRemoved += this.OnItemRemoved;
    }
}

public partial class KillsAndGoldCounter
{
    public void OnSilverChange(int delta)
    {
        if (SaveManager.__field_Instance == null)
        {
            this.t_silver.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", 0);
            return;
        }
        int silver = (int)Math.Floor((float)SaveManager.__field_Instance.progression.silver);
        this.t_silver.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", silver);
    }
}

public partial class MicrowaveUi
{
    public override unsafe void Open(EEncounter encounterType)
    {
        this.gameObject.SetActive(true);
        EItemRarity rarity = InteractableMicrowave.currentlyInteracting.__field_rarity;
        if (this.itemPrefabs == null)
        {
            this.itemPrefabs = new List<MicrowaveItemButton>();
            this.itemPrefabs.Add(this.itemPrefab.GetComponent<MicrowaveItemButton>());
        }
        List<EItem> items = new List<EItem>();
        foreach (EItem item in MyPlayer.Instance.inventory.itemInventory.items.Keys)
        {
            if (DataManager.Instance.GetItem(item).rarity == rarity)
            {
                items.Add(item);
            }
        }
        foreach (MicrowaveItemButton button in this.itemPrefabs)
        {
            button.gameObject.SetActive(false);
        }
        for (int i = 0; i < items.Count; i++)
        {
            if (this.itemPrefabs.Count <= i)
            {
                GameObject go = UnityEngine.Object.Instantiate<GameObject>(this.itemPrefab, this.itemPrefab.transform.parent);
                this.itemPrefabs.Add(go.GetComponent<MicrowaveItemButton>());
            }
            MicrowaveItemButton button = this.itemPrefabs[i];
            button.gameObject.SetActive(true);
            button.Set(this, items[i]);
        }
        this.t_price.text = string.Format("<size=110%><sprite name=gold></size> {0}", InteractableMicrowave.currentlyInteracting.GetPrice());
    }
}

public partial class MinimapArrow
{
    public void UpdateBossArrow()
    {
        Vector3 playerPos = VectorExtensions.XZVector(MyPlayer.Instance.transform.position);
        Vector3 targetPos = VectorExtensions.XZVector(this.target.position);
        float distance = (playerPos - targetPos).magnitude;

        if (!this.meshRenderer.enabled)
        {
            if (distance > MyPlayer.Instance.minimapCamera.orthographicSize * 0.95f)
            {
                this.meshRenderer.enabled = true;
            }
            return;
        }
        if (MyPlayer.Instance.minimapCamera.orthographicSize * 0.95f > distance)
        {
            this.meshRenderer.enabled = false;
            return;
        }

        Vector3 dir = VectorExtensions.XZVector(this.target.position - MyPlayer.Instance.transform.position);
        float angle = -Mathf.Atan2(dir.z, dir.x) * Mathf.Rad2Deg + 90f;
        this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, angle * Mathf.Deg2Rad, 0f));

        Vector3 cameraPos = MyPlayer.Instance.minimapCamera.transform.position;
        Vector3 normalized = dir.normalized;
        float orthoSize = MyPlayer.Instance.minimapCamera.orthographicSize;
        this.transform.position = cameraPos + normalized * orthoSize * 0.8f + Vector3.down * 20f;
    }
}

public partial class MinimapPlayerIcon
{
    public void Update()
    {
        if (MyPlayer.Instance == null) return;
        Transform transform = this.transform;
        Vector3 euler = MyPlayer.Instance.playerMovement.orientation.rotation.eulerAngles;
        transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, euler.y * Mathf.Deg2Rad, 0f));
    }
}

public partial class NewRecordUI
{
    public void Animate()
    {
        float real2 = Mathf.Clamp01(this.animatorTime * 0.85f);
        float real4 = Mathf.Clamp01(this.animatorTime * 0.5f);
        float real5 = (this.animatorTime - 0.1f) * 0.5f;
        float real6 = Mathf.Clamp01(real5);
        float real9 = Mathf.Clamp01(this.animatorTime - 0.5f);

        float real10 = Easing.OutElastic(real2);
        float real11 = Easing.OutElastic(real4);

        this.itemDisplay.transform.localScale = real10 * Vector3.one;
        this.itemDisplay.transform.localRotation = Quaternion.Euler(0f, 0f, (real11 - 1f) * 10f);
        this.yRotation = (0f - this.yRotation) * Mathf.Clamp01(Time.deltaTime * 3f) + this.yRotation;

        float real34 = Easing.OutPower(Mathf.Clamp01(real5), 20);
        float real35 = Easing.OutElastic(real6);
        this.itemNameText.transform.localScale = real34 * Vector3.one;
        this.itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (real35 - 1f) * 5f);

        float real48 = Easing.OutPower(real9, 10);
        this.extraText.transform.localScale = real48 * Vector3.one;
        this.animatorTime += Time.deltaTime * this.animatorSpeed;
    }
}

public partial class ObjectiveArrow
{
    public void TargetFollowItem()
    {
        this.tutorialArrow.gameObject.SetActive(true);
        if (this.__field_target == null) return;
        Vector3 position = this.__field_target.position + this.offset;
        Vector3 world = this.calculateWorldPosition(position, Camera.main);
        Vector3 screen = Camera.main.WorldToScreenPoint(world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this.canvasRect, screen, null, out Vector2 localPoint);
        Vector2 limit = this.canvasRect.sizeDelta * 0.5f * 0.85f;
        localPoint.x = Mathf.Clamp(localPoint.x, -limit.x, limit.x);
        localPoint.y = Mathf.Clamp(localPoint.y, -limit.y, limit.y);
        this.tutorialArrow.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
    }
}

public partial class TimeFreezeUi
{
    public void RefreshTimeFreeze()
    {
        bool wasFrozen = this.isTimeFrozen;
        bool hasTimeFreeze = MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze);
        this.isTimeFrozen = 1f > MyTime.__field_timeScale || hasTimeFreeze;
        if (wasFrozen)
        {
            if (this.isTimeFrozen) return;
            this.vignette.gameObject.SetActive(false);
            this.a_end.Play();
            this.a_loop.Stop();
            return;
        }
        if (!this.isTimeFrozen) return;
        this.vignette.CrossFadeAlpha(0f, 0f, true);
        this.vignette.CrossFadeAlpha(1f, 1f, true);
        this.vignette.gameObject.SetActive(true);
        this.a_start.Play();
        this.a_loop.Play();
    }
}

public partial class StonksText
{
    public void Update()
    {
        if (!this.active) return;

        Transform transform = this.t_gold.transform;
        Vector3 scale = this.t_gold.transform.localScale;
        Vector3 target = Vector3.one * this.scaleOffset;
        float t = Mathf.Clamp01(Time.deltaTime * 5f);
        transform.localScale = new Vector3(
            (target.x - scale.x) * t + scale.x,
            (target.y - scale.y) * t + scale.y,
            (target.z - scale.z) * t + scale.z);

        float time = Time.time;
        float wave1 = Mathf.Clamp(time + time - Mathf.Floor((time + time) * 0.25f) * 4f, 0f, 4f);
        float time2 = Time.time;
        float wave2 = Mathf.Clamp(time2 * 4f - Mathf.Floor(time2 * 4f * 0.25f) * 4f, 0f, 4f);

        float lerp = this.lerp;
        float t2 = Mathf.Clamp01(Time.deltaTime + Time.deltaTime);
        this.lerp = (2f - Mathf.Abs(wave1 - 2f) - 1f - lerp) * t2 + lerp;

        float lerp2 = this.lerp2;
        float t3 = Mathf.Clamp01(Time.deltaTime + Time.deltaTime);
        this.lerp2 = (2f - Mathf.Abs(wave2 - 2f) - 1f - lerp2) * t3 + lerp2;

        this.scaleOffset = this.lerp2 * 0.25f + 1f;
        this.t_gold.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(0f, 0f, this.lerp * 5f * 0.017453292f));
    }
}

public partial class ZapBar
{
    public void FixedUpdate()
    {
        if (this.zapAbility != null)
        {
            this.barFill.transform.localScale = new Vector3(this.zapAbility.accumulatedCharge, 1f, 1f);
            return;
        }
        PassiveAbility passiveAbility = MyPlayer.Instance.inventory.passiveAbility;
        if (passiveAbility == null)
        {
            this.zapAbility = null;
            return;
        }
        this.zapAbility = passiveAbility as PassiveAbilityZooma;
    }
}

public partial class EncounterButton
{
    public override void OnClick()
    {
        if (this.canAccept)
        {
            this.encounterUi.ChooseOffer(this.index);
            return;
        }
        AlwaysUi.Instance.UiTextPopup.SetText(this.cantAcceptReason, this.transform.position, new Color(1f, 0.25f, 0.25f, 1f), 1f);
    }
}
