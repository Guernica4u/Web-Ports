using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;

// Hand-ported: level-up and encounter windows, HUD, minimap, charge shrine and coffin.
namespace Assets.Scripts.Camera
{
    public partial class MinimapCamera
    {
        private static Quaternion Flat() => Quaternion.Euler(90f, MyPlayer.Instance.playerInput.cameraRotation.y, 0f);

        public void DynamicOrientation()
        {
            this.transform.rotation = Flat();
            MinimapCamera.A_RotationUpdated?.Invoke(MyPlayer.Instance.playerMovement.orientation.rotation.eulerAngles.y);
        }

        public void StaticOrientation()
        {
            this.transform.rotation = Quaternion.Euler(this.staticRotation);
            MinimapCamera.A_RotationUpdated?.Invoke(this.staticRotation.y);
        }

        public void TryFindBossSpawner()
        {
            if (this.bossSpawner != null) return;
            Component c = UnityEngine.Object.FindAnyObjectByType<InteractableBossSpawner>();
            if (c == null) c = UnityEngine.Object.FindAnyObjectByType<InteractableBossSpawnerFinal>();
            if (c == null) c = UnityEngine.Object.FindAnyObjectByType<InteractableCrypt>();
            if (c != null) this.bossSpawner = c.transform;
        }

        public void Update()
        {
            if (!GameManager.Instance.isPlaying || MyPlayer.Instance == null || MyPlayer.Instance.inventory.playerHealth.IsDead()) return;
            if (this.transform.parent != null) this.transform.parent = null;
            this.playerIcon.rotation = Flat();
            if (SaveManager.__field_Instance.config.cfGameSettings.minimap_rotation == 0) this.StaticOrientation();
            else this.DynamicOrientation();
            this.TrySpotBossSpawner();
            this.UpdateArrows();
            this.UpdateEnemyMinimapIcons();
            this.lastRotation = this.transform.rotation;
        }

        // targets outside the map get an arrow on its rim
        public void UpdateArrows()
        {
            if (this.arrowDict == null) return;
            foreach (MinimapArrow a in this.arrowDict.Values)
            {
                if (a == null || a.target == null) continue;
                float size = this.minimapCamera.orthographicSize;
                float dist = Vector3.Distance(VectorExtensions.XZVector(MyPlayer.Instance.transform.position), VectorExtensions.XZVector(a.target.position));
                if (!a.gameObject.activeInHierarchy)
                {
                    if (dist <= size * 0.95f) continue;
                    a.gameObject.SetActive(true);
                }
                if (size * 0.95f > dist) { a.gameObject.SetActive(false); continue; }
                Vector3 d = VectorExtensions.XZVector(a.target.position - this.transform.position);
                a.transform.rotation = Quaternion.Euler(90f, 90f - Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg, 0f);
                a.transform.position = this.transform.position + d.normalized * size * 0.8f + Vector3.down * 20f;
            }
        }
    }
}

namespace Assets.Scripts.UI.HUD
{
    public partial class ObjectiveUi
    {
        public void OnBossDefeated(bool isOpeningPortal) => this.AddObjective(isOpeningPortal ? this.enterPortal : this.survive, isOpeningPortal, EObjective.Generic);
    }

    public partial class ScoreUi
    {
        public void AddScore(string description, string header, bool isPositive = true, bool useSfx = true, float sizeMultiplier = 1.0f)
        {
            this.scoreQueue.Enqueue(new ScoreContainer(header: header, description: description, isPositive: isPositive, useSfx: useSfx, sizeMultiplier: sizeMultiplier));
            if (MyTime.time >= this.readyTime) this.readyTime = Time.deltaTime + MyTime.time;
        }

        public void AddScore(StatModifier statModifier, bool isPositive, bool useSfx = true, float sizeMultiplier = 1.0f)
        {
            string value = StatUtility.EncapsulateNumber(StatUtility.GetModificationString(statModifier, true), MyColorUtility.GetStatTextColor(isPositive));
            string stat = EnumUtility.EnumToReadable(statModifier.stat) ?? "";
            if (!isPositive) stat = "<color=#" + MyColorUtility.ColorToHex(new Color(1f, 0.9f, 0.9f, 1f)) + ">" + stat;
            this.AddScore(value ?? "", stat, isPositive, useSfx, sizeMultiplier);
        }

        public int GetQueueCount() => this.scoreQueue.Count;

        public void SetScore()
        {
            this.readyTime = MyTime.time + 0.5f;
            ScoreContainer s = this.scoreQueue.Dequeue();
            if (s.useSfx) (s.isPositive ? this.scoreSound : this.negativeSound).Play(0f, 1f);
            ScoreUiPrefab ui = this.prefabs.FirstOrDefault(p => !p.gameObject.activeInHierarchy);
            if (ui == null)
            {
                ui = UnityEngine.Object.Instantiate(this.prefab, this.prefab.transform.parent).GetComponent<ScoreUiPrefab>();
                this.prefabs.Add(ui);
            }
            ui.SetScore(s.description, s.header, s.sizeMultiplier);
        }

        public void Update() { if (MyTime.time >= this.readyTime && this.scoreQueue.Count > 0) this.SetScore(); }
    }
}

namespace Assets.Scripts.UI.InGame.Rewards
{
    public partial class EncounterData
    {
        public EncounterOffer[] GetOffers()
        {
            if (this.encounterType == EEncounter.BalanceShrine) return this.offers = EncounterUtility.GetBalanceShrineOffers(2).ToArray();
            if (this.encounterType != EEncounter.RandomStats) return this.offers;
            EncounterOffer[] res = EncounterUtility.GetRandomStatOffers(3, ChargeShrine.lastRewardShrine.__field_isGolden, true).ToArray();
            if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Wrench) is ItemWrench w)
                foreach (EncounterOffer o in res)
                    foreach (EffectStat e in o.effects)
                        if (e.statModifier != null) e.statModifier.modification *= w.GetChargeRewardMultiplier();
            return this.offers = res;
        }
    }

    public partial class EncounterOffer
    {
        public bool CanAccept(out string reason)
        {
            reason = "";
            bool ok = true;
            foreach (EffectStat e in this.effects)
            {
                if (e.value >= 0f) continue;
                if (e.effectType == EEncounterEffect.EHealth)
                {
                    PlayerHealth h = MyPlayer.Instance.inventory.playerHealth;
                    if (h.hp > h.maxHp * Mathf.Abs(e.value)) continue;
                    reason = "Not enough HP";
                    ok = false;
                }
                else if (e.effectType == EEncounterEffect.EGold && MyPlayer.Instance.inventory.__field_gold < -e.value)
                {
                    reason = "Not enough gold";
                    ok = false;
                }
            }
            return ok;
        }
    }
}

public partial class ChargeShrine
{
    private float ChargeTimeNow()
        => MyPlayer.Instance != null && MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Wrench) is ItemWrench w
            ? Mathf.Clamp(this.chargeTime - w.GetChargeSpeedIncrease() * this.chargeTime, 0.2f, this.chargeTime) : this.chargeTime;

    public void FindChargeTime() { this.currentChargeTime = this.ChargeTimeNow(); }

    public void OnTriggerEnter()
    {
        if (this.completed || this.charging) return;
        this.circleParent.alpha = 1f;
        this.zoneRenderer.enabled = true;
        this.charging = true;
        this.audioLoop.pitch = 1f;
        this.audioLoop.volume = 1f;
        this.audioStart.Play();
        this.audioLoop.Play();
        this.runeStone.gameObject.SetActive(true);
        this.currentChargeTime = this.ChargeTimeNow();
    }

    public void Complete()
    {
        this.completed = true;
        this.audioLoop.Stop();
        this.audioComplete.Play();
        this.zoneRenderer.enabled = false;
        this.circleParent.alpha = 0f;
        ParticleSystem.MainModule main = UnityEngine.Object.Instantiate(this.finishParticles, this.transform.position, Quaternion.identity).GetComponent<ParticleSystem>().main;
        main.startColor = this.zoneColor;
        this.Invoke("ScorePopup", 0.2f);
        this.rewardTime = MyTime.time + 0.5f;
        this.minimapIcon.SetActive(false);
        this.altarIcon.SetActive(false);
        ControllerShaker.Shake(0, 0.4f, 0.2f);
        if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Beacon) is ItemBeacon)
        {
            this.healingZone.transform.SetParent(null);
            this.healingZone.SetActive(true);
        }
        ChargeShrine.A_Charged?.Invoke(this.notInterrupted);
    }

    public void Start()
    {
        base.Start();
        this.minimapIcon.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        this.circleParent.alpha = 0f;
        this.runeStone.localScale = Vector3.zero;
        this.runeStone.gameObject.SetActive(false);
        this.zonePropertyBlock = new MaterialPropertyBlock();
        this.zoneRenderer.GetPropertyBlock(this.zonePropertyBlock);
        this.zoneColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.5f, 1f, 1f, 1f);
        this.startColor = new Color(this.zoneColor.r, this.zoneColor.g, this.zoneColor.b, 0f);
        this.rendererPropertyBlock = new MaterialPropertyBlock();
        this.meshRenderer.GetPropertyBlock(this.rendererPropertyBlock);
        this.rendererPropertyBlock.SetColor("_EmissionColor", Color.clear);
        this.meshRenderer.SetPropertyBlock(this.rendererPropertyBlock);
        this.zonePropertyBlock.SetColor("_MainColor", Color.clear);
        this.zoneRenderer.SetPropertyBlock(this.zonePropertyBlock);
        this.zoneRenderer.enabled = false;
        ChargeShrine.A_ChargeShrineSpawned?.Invoke();
    }
}

public partial class EncounterUi
{
    public override void ChooseOffer(int index)
    {
        if (index >= this.offers.Length) return;
        this.offers[index].ApplyEffects(true);
        UiManager.Instance.encounterWindows.RewardFinished();
    }

    public void HideButtons()
    {
        foreach (EncounterButton b in this.genericButtons) b.gameObject.SetActive(false);
        foreach (EncounterButton b in this.rarityButtons) b.gameObject.SetActive(false);
    }

    private static int NumberKey()
    {
        for (int i = 4; i >= 0; i--) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) return i;
        return -1;
    }

    public void KeyboardInput()
    {
        if (this.openedAtTime + 0.15f > Time.time) return;
        int i = NumberKey();
        if (i >= 0 && i < this.offers.Length) this.ChooseOffer(i);
    }

    public void Update() => this.KeyboardInput();
}

public partial class InteractableCoffin
{
    private void Storm(bool on)
    {
        foreach (ParticleSystem p in this.stormParticles) { ParticleSystem.EmissionModule e = p.emission; e.enabled = on; }
    }

    public void FadeIn()
    {
        this.isActive = true;
        this.startedAnimating = true;
        this.fogOfWarRenderer.enabled = true;
        this.fogIntensityDefault = MapController.__field_currentStage.fogIntensity;
        this.fogColorDefault = MapController.__field_currentStage.fogColor;
        this.fogColorNew = Color.LerpUnclamped(this.fogColorDefault, Color.black, 0.65f);
        Vector3 away = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
        MyPlayer.Instance.playerMovement.PushPlayer((away + Vector3.up * 0.5f).normalized * 22f);
        this.fadeTime = 0f;
        this.audio.volume = 0f;
        this.audio.Play();
        this.Storm(true);
    }

    public void FadeOut()
    {
        this.fadeTime = 0f;
        this.isActive = false;
        this.Storm(false);
    }

    public void OnInteracted(BaseInteractable interactable, bool succeess)
    {
        if (interactable == null || interactable.gameObject != this.keyPickup || !succeess) return;
        this.zone.SetActive(false);
        this.fogOfWarRenderer.gameObject.SetActive(false);
        InteractableCoffin.hasActiveFight = false;
        this.FadeOut();
        if (UiManager.Instance.objectiveArrow != null) UiManager.Instance.objectiveArrow.ClearTarget();
    }

    public void Update()
    {
        if (!this.startedAnimating || this.fadeTime >= this.fadeOverTime) return;
        this.fadeTime = Mathf.Clamp(this.fadeTime + MyTime.deltaTime, 0f, this.fadeOverTime);
        float t = this.fadeTime / this.fadeOverTime, shown = this.isActive ? t : 1f - t;
        this.fogOfWarMaterial.SetColor("_Color", new Color(0f, 0f, 0f, shown));
        this.audio.volume = shown * this.audioVolume;
        RenderSettings.fogDensity = Mathf.Lerp(this.fogIntensityDefault, this.fogIntensityNew, shown);
        RenderSettings.fogColor = Color.Lerp(this.fogColorDefault, this.fogColorNew, shown);
        bool over = this.fadeTime >= this.fadeOverTime;
        if (over && !this.isActive) this.audio.Stop();
        this.zoneRenderer.transform.localScale = Vector3.one * Easing.OutCirc(Mathf.Clamp01(this.fadeTime / this.fadeZoneTime));
        if (over && !this.isActive && this.interacted) this.enabled = false;
    }
}

public partial class LevelupScreen
{
    public int GetShopToolPrice(int numUses) => numUses == 0 ? 0 : (int)Math.Round(Mathf.Pow(2f, numUses - 1) * 5f + (numUses - 1) * 15);

    public void ShowLevelupScreen()
    {
        if (!this.hasInitedThisStage && MapController.index == 0)
        {
            LevelupScreen.hasBanishes = MyPlayer.Instance.inventory.banishes > 0;
            LevelupScreen.hasRefreshes = MyPlayer.Instance.inventory.refreshes > 0;
            LevelupScreen.hasSkips = MyPlayer.Instance.inventory.skips > 0;
            this.hasInitedThisStage = true;
        }
        bool levelup = this.encounterType == EEncounter.Levelup, moai = this.encounterType == EEncounter.Moai, shady = this.encounterType == EEncounter.ShadyGuy;
        this.window.SetActive(true);
        this.level++;
        (levelup || moai ? this.audioLevel : this.audioShadyGuy).Play();
        this.effects.SetActive(levelup || moai);
        this.b_refresh.gameObject.SetActive(!shady);
        this.b_skip.gameObject.SetActive(!shady);
        this.b_banish.gameObject.SetActive(levelup);
        this.b_leave.gameObject.SetActive(shady);
        if (levelup)
        {
            this.t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_LEVELUP");
            this.t_description.gameObject.SetActive(false);
        }
        else if (moai)
        {
            this.t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_MOAI");
            int luck = UnityEngine.Random.Range(0, 3);
            if (0.01f >= UnityEngine.Random.Range(0f, 1f)) luck = 3;
            this.t_description.gameObject.SetActive(true);
            this.t_description.text = LocalizationUtility.GetLocalizedString("Game_Moai", "MOAI_" + luck + "_" + UnityEngine.Random.Range(0, 3));
            this.upgradePicker.moaiLuckMode = luck;
        }
        else if (shady)
        {
            this.t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_SHADY");
            this.t_description.gameObject.SetActive(true);
            this.t_description.text = LocalizationUtility.GetLocalizedString("Game_ShadyGuy", "SHADY_GUY_" + UnityEngine.Random.Range(0, 14));
        }
        this.RefreshUtilityButtons();
        this.upgradePicker.ShuffleUpgrades(this.encounterType);
        LevelupScreen.isLevelingUp = levelup;
        if (levelup) LevelupScreen.A_LevelupEnabled?.Invoke();
        if (this.upgradePicker.numUpgrades <= 0 && !shady) this.CloseLevelupScreen();
    }
}

public partial class PlayerFx
{
    private GameObject Burst(GameObject prefab, Quaternion rotation, float speed)
    {
        GameObject o = ParticleSpawner.SpawnParticles(prefab, this.playerMovement.feet.position, rotation);
        if (o == null || !o.TryGetComponent(out ParticleSystem ps)) return o;
        ParticleSystem.VelocityOverLifetimeModule v = ps.velocityOverLifetime;
        Vector3 vel = this.playerMovement.rb.velocity;
        v.x = vel.x * speed;
        v.z = vel.z * speed;
        return o;
    }

    public void OnJumped(PlayerMovement obj) { this.Burst(this.jumpFx, this.jumpFx.transform.rotation, 0.5f); }

    public void OnLanded(float fallSpeed)
    {
        if (fallSpeed < 8f) return;
        this.Burst(this.landFx, Quaternion.LookRotation(Vector3.up), 1.4f);
        if (PlayerCamera.Instance.shaker != null) PlayerCamera.Instance.shaker.Shake(this.landingShake, null);
    }
}

public partial class UpgradeButton
{
    public void SelectUpgrade()
    {
        if (this.upgradePicker.banishCooldownOverAtTime > Time.time) return;
        if (!this.isItem) { this.upgradePicker.SelectUpgrade(this.upgradable, this.upgradeOffer, this, this.rarity); return; }
        if (!this.canAfford)
        {
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), this.transform.position, Color.red, 1f);
            return;
        }
        if (this.upgradePicker.__field_banishMode)
        {
            RunUnlockables.BanishItem(this.itemData);
            this.upgradePicker.levelupScreen.Banish();
            EffectManager.Instance.BanishItem(this.itemData);
            return;
        }
        MyPlayer.Instance.inventory.itemInventory.AddItem(this.itemData.eItem);
        if (this.upgradePicker.encounterType == EEncounter.ShadyGuy) UpgradePicker.A_ShadyGuyDone?.Invoke();
        UiManager.Instance.encounterWindows.RewardFinished();
        this.upgradePicker.StopBanishMode();
        if (this.price > 0) MyPlayer.Instance.inventory.ChangeGold(-this.price);
    }

    public void SetUpgrade(IUpgradable upgradable)
    {
        this.isItem = false;
        this.StopHover();
        this.upgradable = upgradable;
        int level = upgradable.GetLevel();
        this.rarity = level > 0 ? (ERarity)Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck)) : ERarity.New;
        this.upgradeOffer = upgradable.GetUpgradeOffer(level > 0 ? this.rarity : ERarity.Common);
        Color c = MyColorUtility.RarityToColor(this.rarity);
        this.t_rarity.color = c;
        this.iconBorder.color = c;
        this.iconBackground.color = c;
        this.background.color = MyColorUtility.GetRarityColorBackground(this.rarity);
        this.t_rarity.text = this.rarity.ToString();
        this.t_name.text = upgradable.GetName();
        this.t_description.text = upgradable.GetUpgradeDescription(level, this.upgradeOffer, this.rarity);
        this.t_level.text = level > 0 ? "LVL " + level : "NEW";
        if (upgradable.GetIcon() != null) this.icon.texture = upgradable.GetIcon();
        this.GetComponent<Button>().interactable = false;
        this.Invoke("EnableButton", 0.5f);
    }
}

public partial class UpgradeInventoryUI
{
    private InventoryItemPrefabUI Slot(List<InventoryItemPrefabUI> list, int i, Transform parent)
    {
        while (list.Count <= i) list.Add(UnityEngine.Object.Instantiate(this.itemContainerPrefab, parent).GetComponent<InventoryItemPrefabUI>());
        list[i].gameObject.SetActive(true);
        return list[i];
    }

    public void Refresh()
    {
        PlayerInventory inv = MyPlayer.Instance.inventory;
        List<WeaponBase> weapons = inv.weaponInventory.weapons.Values.ToList();
        List<ETome> tomes = inv.tomeInventory.tomeLevels.Keys.ToList();
        List<EItem> items = inv.itemInventory.items.Keys.ToList();
        int weaponSlots = Mathf.Max(InventoryUtility.GetNumAvailableWeaponSlots(), weapons.Count), tomeSlots = Mathf.Max(InventoryUtility.GetNumAvailableTomeSlots(), tomes.Count);
        for (int i = 0; i < 4; i++)
        {
            InventoryItemPrefabUI w = this.Slot(this.weaponContainers, i, this.weaponParent), t = this.Slot(this.tomeContainers, i, this.tomeParent);
            if (i < weaponSlots) w.SetItem(i < weapons.Count ? weapons[i].weaponData : (UnlockableBase)null); else w.SetUnavailable();
            if (i < tomeSlots) t.SetItem(i < tomes.Count ? DataManager.Instance.GetTome(tomes[i]) : (UnlockableBase)null); else t.SetUnavailable();
        }
        foreach (InventoryItemPrefabUI c in this.itemContainers) c.gameObject.SetActive(false);
        for (int i = 0; i < items.Count; i++) this.Slot(this.itemContainers, i, this.itemParent).SetItem(items[i]);
        if (this.banishedItemsParent != null)
        {
            bool any = RunUnlockables.banishedItems != null && RunUnlockables.banishedItems.Count != 0;
            this.banishedItemsParent.gameObject.SetActive(any);
            if (any)
            {
                foreach (InventoryItemPrefabUI c in this.banishedItemContainers) c.gameObject.SetActive(false);
                int n = 0;
                foreach (ItemData d in RunUnlockables.banishedItems)
                {
                    InventoryItemPrefabUI c = this.Slot(this.banishedItemContainers, n++, this.banishedItemsParent);
                    c.SetItem(d);
                    c.SetBanished();
                }
            }
        }
        UiUtility.RebuildUi(this.transform);
        this.Invoke("Rebuild", 0.01f);
    }
}

public partial class UpgradePicker
{
    // picks the rarest of the offered upgrades
    public static void AutoSelectUpgrade()
    {
        List<IUpgradable> all = InventoryUtility.GetRandomUpgrades();
        if (all == null || all.Count <= 0) return;
        IUpgradable best = all[0];
        ERarity bestRarity = ERarity.New;
        List<StatModifier> bestOffer = best.GetUpgradeOffer(ERarity.Common);
        foreach (IUpgradable u in all)
        {
            ERarity r = u.GetLevel() > 0 ? (ERarity)Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck)) : ERarity.New;
            if (r <= bestRarity) continue;
            best = u;
            bestRarity = r;
            bestOffer = u.GetUpgradeOffer(r);
        }
        MyPlayer.Instance.inventory.AddUpgrade(best, bestOffer, bestRarity);
        if (UiManager.Instance.feed != null)
            UiManager.Instance.feed.SetFeed("<color=#" + MyColorUtility.ColorToHex(MyColorUtility.RarityToColor(bestRarity)) + ">" + best.GetName() + "+</color>", 3f, best.GetIcon());
    }

    public void KeyboardInput()
    {
        if (!this.window.activeInHierarchy || this.openedAtTime + 0.15f > Time.time) return;
        if (SaveManager.__field_Instance.config.cfControlSettings.select_upgrades_with_number_keys != 1) return;
        for (int i = Mathf.Min(5, this.buttons.Length) - 1; i >= 0; i--)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                if (this.buttons[i] != null && this.buttons[i].gameObject.activeSelf) this.buttons[i].SelectUpgrade();
                return;
            }
    }

    public void SelectUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, UpgradeButton btn, ERarity rarity)
    {
        if (!this.__field_banishMode)
        {
            MyPlayer.Instance.inventory.AddUpgrade(upgradable, upgradeOffer, rarity);
            UiManager.Instance.encounterWindows.RewardFinished();
            this.levelupScreen.upgradePicker.StopBanishMode();
            return;
        }
        if (upgradable.GetLevel() > 0)
        {
            this.StopBanishMode();
            AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_BANISH"), btn.transform.position, Color.white, 1f);
            return;
        }
        RunUnlockables.BanishUpgradable(upgradable as UnlockableBase);
        btn.gameObject.SetActive(false);
        this.levelupScreen.Banish();
        EffectManager.Instance.BanishItem(upgradable as UnlockableBase);
    }
}

public partial class XpBarUI
{
    private static float Ratio(PlayerXp xp) => (float)XpUtility.XpOnCurrentLevel(xp.GetXpInt()) / XpUtility.XpToNextLevelTotal(xp.GetXpInt());
    public void OnXpIncrease(PlayerXp pXp, int amount) { this.desiredRatio = Ratio(pXp); }
    public void Refresh(PlayerXp playerXp) { this.desiredRatio = Ratio(playerXp); this.SetLevelText(playerXp.level); }
}
