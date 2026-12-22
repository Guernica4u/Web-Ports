using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;

// Hand-ported UI members. Lost constants were recovered from the machine code.
public partial class ScoreUiPrefab
{
    public void Update()
    {
        if (this.desiredScale > 1f)
        {
            this.desiredScale -= Time.deltaTime * this.bounceSpeed;
        }
        Transform scoreTransform = this.t_score.transform;
        Vector3 current = scoreTransform.localScale;
        float t = Mathf.Clamp01(Time.deltaTime * this.scaleSpeed);
        Vector3 target = this.desiredScale * Vector3.one;
        scoreTransform.localScale = new Vector3(
            (target.x - current.x) * t + current.x,
            (target.y - current.y) * t + current.y,
            (target.z - current.z) * t + current.z) * this.scaleMultiplier;
        if (!this.moveDesc) return;
        RectTransform descRect = this.t_desc.rectTransform;
        Vector2 pos = descRect.anchoredPosition;
        float t2 = Mathf.Clamp01(Time.deltaTime * this.scaleSpeed);
        descRect.anchoredPosition = new Vector2((0f - pos.x) * t2 + pos.x, (0f - pos.y) * t2 + pos.y);
    }

    public void SetScore(string description, string header, float sizeMultiplier)
    {
        this.gameObject.SetActive(true);
        this.transform.localScale = sizeMultiplier * Vector3.one;
        this.t_score.text = header ?? "";
        this.t_score.transform.localScale = Vector3.one * 0.2f;
        this.t_desc.text = description;
        RectTransform descRect = this.t_desc.rectTransform;
        descRect.anchoredPosition = new Vector2(0f, -descRect.sizeDelta.y);
        this.moveDesc = false;
        this.desiredScale = 2f;
        this.t_score.CrossFadeAlpha(1f, 0f, true);
        this.CancelInvoke();
        this.Invoke("ShowDesc", 0.25f);
        this.Invoke("StartFade", this.startFadeTime);
    }
}

public partial class MinimapIcon
{
    public void Start()
    {
        this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
        if (this.isStatic) UnityEngine.Object.Destroy(this);
    }

    public void Update()
    {
        if (this.alignToCamera)
        {
            MyPlayer player = MyPlayer.Instance;
            if (player != null)
            {
                float y = player.minimapCamera.transform.eulerAngles.y;
                this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, -y * 0.017453292f, 0f));
            }
        }
        if (this.isStatic) return;
        this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
    }
}

public partial class MinimapUi
{
    public void Awake()
    {
        this.UpdateScale(SaveManager.__field_Instance.config.cfGameSettings.minimap_size);
        Color color = this.jammer.color;
        this.jammerColor = color;
        this.jammerColorClear = new Color(color.r, color.g, color.b, 0f);
        MinimapCamera.A_RotationUpdated += new Action<float>(this.OnRotationUpdated);
        CurrentSettings.A_SettingUpdated += new Action<string, object, object>(this.OnSettingUpdated);
    }

    public void OnRotationUpdated(float y)
    {
        this.border.transform.eulerAngles = new Vector3(0f, 0f, y);
        for (int i = 0; i < this.directionLetters.Length; i++)
        {
            this.directionLetters[i].transform.eulerAngles = Vector3.zero;
        }
    }
}

public partial class InventoryHud
{
    public void Refresh()
    {
        if (MyPlayer.Instance == null) return;
        if (MyPlayer.Instance.inventory == null) return;
        List<ETome> tomeList = MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys.ToList();
        List<WeaponBase> weaponList = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
        int availableWeaponSlots = InventoryUtility.GetNumAvailableWeaponSlots();
        int availableTomeSlots = InventoryUtility.GetNumAvailableTomeSlots();
        int maxWeaponSlots = InventoryUtility.GetNumMaxWeaponSlots();
        int maxTomeSlots = InventoryUtility.GetNumMaxTomeSlots();
        int shownWeaponSlots = Math.Max(weaponList.Count, availableWeaponSlots);
        int shownTomeSlots = Math.Max(tomeList.Count, availableTomeSlots);
        int weaponCount = Math.Max(weaponList.Count, maxWeaponSlots);
        int tomeCount = Math.Max(tomeList.Count, maxTomeSlots);

        for (int i = 0; i < weaponCount; i++)
        {
            if (i >= this.weaponContainers.Count)
            {
                this.weaponContainers.Add(UnityEngine.Object
                    .Instantiate(this.itemContainerPrefab, this.weaponParent)
                    .GetComponent<InventoryItemPrefabUI>());
            }
            InventoryItemPrefabUI container = this.weaponContainers[i];
            container.gameObject.SetActive(true);
            if (i >= shownWeaponSlots)
            {
                container.gameObject.SetActive(false);
            }
            else if (i < weaponList.Count)
            {
                container.SetItem(weaponList[i].weaponData);
            }
            else
            {
                container.SetItem(null);
            }
        }

        for (int j = 0; j < tomeCount; j++)
        {
            if (j >= this.tomeContainers.Count)
            {
                this.tomeContainers.Add(UnityEngine.Object
                    .Instantiate(this.itemContainerPrefab, this.tomeParent)
                    .GetComponent<InventoryItemPrefabUI>());
            }
            InventoryItemPrefabUI container = this.tomeContainers[j];
            container.gameObject.SetActive(true);
            if (j >= shownTomeSlots)
            {
                container.gameObject.SetActive(false);
            }
            else if (j < tomeList.Count)
            {
                container.SetItem(DataManager.Instance.GetTome(tomeList[j]));
            }
            else
            {
                container.SetItem(null);
            }
        }
        UiUtility.RebuildUi(this.transform);
    }
}

public partial class InventoryItemPrefabUI
{
    public void SetBanished()
    {
        this.t_level.text = string.Empty;
        this.banishedIcon.SetActive(true);
        this.icon.color = new Color(0.5f, 0.5f, 0.5f, 1f);
    }

    public void RefreshEnabled(bool isEnabled)
    {
        if (this.toolTipObject != null)
        {
            this.toolTipObject.text = string.Concat("<size=120%>", this.item.GetName(), ":</size> ", this.item.GetDescription());
            if (!isEnabled)
            {
                this.toolTipObject.text = string.Concat(this.toolTipObject.text, " (Disabled)");
            }
        }
        this.icon.color = isEnabled ? Color.white : Color.black;
    }

    public int GetLevel(UnlockableBase item)
    {
        if (item == null) return 1;
        if (item is WeaponData weapon) return weapon.GetLevel();
        if (item is TomeData tome) return tome.GetLevel();
        if (!(item is ItemData itemData)) return 1;
        return MyPlayer.Instance.inventory.itemInventory.GetAmount(itemData.eItem);
    }
}

public partial class ChestWindowUi
{
    public void OpenButton()
    {
        try
        {
            this.itemData = ItemUtility.GetRandomChestItem(this.chestType, PlayerStats.GetStat(EStat.Luck));
        }
        catch (Exception ex)
        {
            Debug.LogError(ex.Message);
            this.itemData = DataManager.Instance.unsortedItems[0];
        }
        this.chestOpening.OpenChest(this.itemData);
        this.b_open.gameObject.SetActive(false);
        ButtonManager.SetNull();
        SelectionArrow.Instance.Hide();
        MyInputManager.RefreshHorizontalNavigationForChests(true);
    }

    public sealed partial class _AnimateSingleTextObject_d__22
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                this.text.CrossFadeAlpha(1f, this.fadeTime, true);
                this._timer_5__2 = 0f;
            }
            else if (state == 2)
            {
                this.__1__state = -1;
            }
            else
            {
                return false;
            }

            if (this.fadeTime > this._timer_5__2)
            {
                this._timer_5__2 += Time.deltaTime;
                float t = Mathf.Clamp01(this._timer_5__2 / this.fadeTime);
                this.text.transform.localScale = Vector3.Lerp(Vector3.one * 1.25f, Vector3.one, Mathf.Clamp01(Easing.InCirc(t)));
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
            this.text.transform.localScale = Vector3.one;
            return false;
        }
    }
}

public partial class CrosshairUi
{
    public void Update()
    {
        this.CheckVisible();
        if (MyTime.paused) return;
        if (!this.isVisible) return;
        this.parentCrosshair.position = CrosshairUi.GetCrosshairRaycastPosition();
        if (MyPlayer.Instance.playerMovement.GetMovementState() == EMovementState.Airborne)
        {
            this.desiredSize = this.airborneSize;
        }
        else
        {
            this.desiredSize = MyPlayer.Instance.playerMovement.GetSpeed() > 5f ? this.movingSize : this.defaultSize;
        }
        RectTransform rect = this.crosshairOuter.rectTransform;
        Vector2 size = rect.sizeDelta;
        float v = Mathf.Lerp(size.x, this.desiredSize * this.globalSizeMultiplier, Mathf.Clamp01(Time.deltaTime * 6f));
        rect.sizeDelta = new Vector2(v, v);
    }

    public void FixedUpdate()
    {
        RaycastHit hit = default;
        if (UnityEngine.Camera.main == null) return;
        Ray ray = UnityEngine.Camera.main.ScreenPointToRay(CrosshairUi.GetCrosshairRaycastPosition());
        bool didHit = Physics.Raycast(ray, out hit, 999f, GameManager.Instance.whatIsEnemy);
        bool wasHovering = this.hoveringEnemy;
        if (didHit)
        {
            if (wasHovering) return;
            this.hoveringEnemy = true;
            this.crosshairOuter.color = this.hoveringEnemyColor;
            this.crosshairInner.color = this.hoveringEnemyColor;
            EnemyManager.Instance.GetEnemy(hit.collider, out Enemy enemy);
            if (enemy == null) return;
            if (!PassiveAbilityBullseye.IsMarkedEnemy(enemy)) return;
            this.crosshairOuter.color = this.hoveringMarkedEnemyColor;
            this.crosshairInner.color = this.hoveringMarkedEnemyColor;
        }
        else
        {
            if (!wasHovering) return;
            this.hoveringEnemy = false;
            this.crosshairOuter.color = Color.white;
            this.crosshairInner.color = Color.white;
        }
    }
}

public partial class HealthUI
{
    public void Update()
    {
        if (!this.followPlayer) return;
        Transform playerTransform = GameManager.Instance.GetPlayer().transform;
        Transform cameraTransform = PlayerCamera.Instance.transform;
        Vector3 forward = cameraTransform.forward;
        float angle = Vector3.Angle(forward, Vector3.up);
        if (!(0f > forward.y)) return;
        float t = (180f - angle) / 90f;
        Vector3 direction = VectorExtensions.XZVector(cameraTransform.position - playerTransform.position).normalized;
        this.transform.localPosition = direction * (1f - t) * 2f + this.defaultPosition;
    }
}

public partial class InputTipUi
{
    public void Update()
    {
        if (MyTime.paused) return;
        if (!this.isShowingTip && this.tipQueue.Count > 0)
        {
            this.StartCoroutine(this.ShowTip(this.tipQueue.Dequeue()));
        }
        if (!this.skipping && this.isShowingTip)
        {
            if (MyInputManager.GetButtonDown(this.currentAction)) this.SkipTip();
            if (Mathf.Abs(MyInputManager.GetAxis(this.currentAction)) > 0.1f) this.SkipTip();
        }
        this.transform.localScale = Vector3.Lerp(this.transform.localScale, Vector3.one, Mathf.Clamp01(Time.deltaTime * 3f));
    }

    public sealed partial class _ShowTip_d__17
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            InputTipUi self = this.__4__this;
            switch (state)
            {
                case 0:
                    this.__1__state = -1;
                    if (SaveManager.Instance.config.cfGameSettings.show_tips == 0) return false;
                    self.group.alpha = 0f;
                    self.isShowingTip = true;
                    self.skipping = false;
                    this._t_5__2 = 0f;
                    break;
                case 1:
                    this.__1__state = -1;
                    break;
                case 2:
                    this.__1__state = -1;
                    goto fadeInLoop;
                case 3:
                    this.__1__state = -1;
                    goto holdLoop;
                case 4:
                    this.__1__state = -1;
                    this._t_5__2 = 0f;
                    goto fadeOutLoop;
                case 5:
                    this.__1__state = -1;
                    goto fadeOutLoop;
                default:
                    return false;
            }

            // delay before showing
            while (this._t_5__2 < this.inputTip.extraDelay + self.delay)
            {
                this._t_5__2 += MyTime.deltaTime;
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }

            self.glyphContainer.SetAction(this.inputTip.action);
            self.t_tip.text = this.inputTip.tip;
            self.t_tip.color = Color.white;
            UiUtility.RebuildUi(self.transform);
            self.transform.localScale = Vector3.one * 0.4f;
            self.audio.Play();
            this._t_5__2 = 0f;

            fadeInLoop:
            while (this._t_5__2 < self.fadeTime)
            {
                this._t_5__2 += MyTime.deltaTime;
                float k = Mathf.Clamp01(this._t_5__2 / self.fadeTime);
                self.group.alpha = k;
                float ease = Mathf.Clamp01(Easing.OutCirc(this._t_5__2 / self.fadeTime));
                self.transform.localPosition = new Vector3(
                    self.defaultPosition.x,
                    self.defaultPosition.y + (ease * 100f - 100f),
                    self.defaultPosition.z);
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
            self.group.alpha = 1f;
            self.currentAction = this.inputTip.action;
            this._t_5__2 = 0f;

            holdLoop:
            while (this._t_5__2 < self.timeout)
            {
                this._t_5__2 += MyTime.deltaTime;
                if (self.skipping)
                {
                    self.t_tip.color = Color.green;
                }
                this.__2__current = null;
                this.__1__state = 3;
                return true;
            }
            this._t_5__2 = 0f;

            fadeOutLoop:
            while (this._t_5__2 < self.fadeTime)
            {
                this._t_5__2 += MyTime.deltaTime;
                self.group.alpha = 1f - Mathf.Clamp01(this._t_5__2 / self.fadeTime);
                this.__2__current = null;
                this.__1__state = 5;
                return true;
            }
            self.currentAction = "";
            self.isShowingTip = false;
            return false;
        }
    }
}

public partial class EnemyInformationUi
{
    public void FixedUpdate()
    {
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.isPlaying) return;
        if (!PlayerStats.HasStats()) return;
        if (!this.parent.gameObject.activeInHierarchy) return;
        if (this.nextUpdateTime > MyTime.time) return;
        EnemyManager enemyManager = EnemyManager.Instance;
        if (enemyManager == null) return;
        if (enemyManager.summonerController == null) return;
        if (enemyManager.summonerController.stageSummoner == null) return;
        this.nextUpdateTime = MyTime.time + this.updateInterval;

        EnemyManager manager = EnemyManager.Instance;
        SummonerController summonerController = manager.summonerController;
        int numEnemies = manager.numEnemies;
        int numTargetEnemies = summonerController.stageSummoner.GetNumTargetEnemies();
        this.t_enemies.text = string.Format("{0} / {1}", numEnemies, numTargetEnemies);
        this.i_enemies.transform.localScale = new Vector3(Mathf.Clamp01((float)numEnemies / (float)numTargetEnemies), 1f, 0f);

        float hpMultiplier = CombatScaling.GetHpMultiplierAddition(out float hpBase, out float hpSwarm, out float hpStage);
        this.scalingEntryHp.Set(string.Format("{0:N1}x", hpMultiplier), hpBase, hpStage, hpSwarm);
        float damageMultiplier = CombatScaling.GetDamageMultiplierAddition(out float dmgBase, out float dmgSwarm, out float dmgStage);
        this.scalingEntryDmg.Set(string.Format("{0:N1}x", damageMultiplier), dmgBase, dmgStage, dmgSwarm);
        float speedMultiplier = CombatScaling.GetSpeedMultiplierAddition(out float spdBase, out float spdSwarm, out float spdStage);
        this.scalingEntrySpeed.Set(string.Format("{0:N1}x", speedMultiplier), spdBase, spdStage, spdSwarm);
    }
}

public partial class DeathStatsUi
{
    public void Start()
    {
        float minutes = MyTime.runTimer / 60f;
        int min = (int)Math.Floor(minutes);
        int sec = (int)Math.Floor(MyTime.runTimer % 60f);
        string time = string.Format("{0}:{1:00}", min, sec);

        string[] lines = new string[7];
        lines[0] = string.Format("{0}: {1:N0}\n", LocalizationUtility.GetLocalizedString("Game_RoundOver", "SUMMARY_KILLS"), RunStats.GetStat(EMyStat.kills));
        lines[1] = LocalizationUtility.GetLocalizedString("Game_RoundOver", "SUMMARY_TIME");
        lines[2] = ": ";
        lines[3] = time;
        lines[4] = "\n";
        Dictionary<string, string> levelArgs = new Dictionary<string, string>();
        levelArgs.Add("level", MyPlayer.Instance.inventory.GetCharacterLevel().ToString());
        lines[5] = LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", levelArgs);
        lines[6] = "\n";
        this.t_stats.text = string.Concat(lines);

        this.t_silver.text = string.Format("<sprite name=\"silver\"> +{0} {1}!", RunStats.GetStat(EMyStat.silverEarned), LocalizationUtility.GetLocalizedString("Other", "SILVER"));
        this.t_gold.text = string.Format("<sprite name=\"gold\"> +{0} {1}!", RunStats.GetStat(EMyStat.goldEarned), LocalizationUtility.GetLocalizedString("Other", "GOLD"));
        this.t_unlocks.text = string.Format("<sprite name=\"unlock\" tint> {0} {1}!", RunStats.achievements.Count, LocalizationUtility.GetLocalizedString("Main Menu", "UNLOCKS"));

        CharacterData characterData = MyPlayer.Instance.inventory.characterData;
        this.i_character.texture = characterData.GetIcon();
        this.t_characterName.text = characterData.GetName();
        this.ShowInventory();
        if (RunStats.achievements.Count <= 0) this.t_unlocks.text = "";
    }

    public void ShowInventory()
    {
        WeaponInventory weaponInventory = MyPlayer.Instance.inventory.weaponInventory;
        TomeInventory tomeInventory = MyPlayer.Instance.inventory.tomeInventory;
        ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;

        foreach (WeaponBase weapon in weaponInventory.weapons.Values)
        {
            InventoryItemPrefabUI ui = UnityEngine.Object
                .Instantiate(this.inventoryItemPrefab, this.weaponsParent)
                .GetComponent<InventoryItemPrefabUI>();
            ui.gameObject.SetActive(true);
            ui.SetItem(weapon.weaponData);
        }
        foreach (KeyValuePair<ETome, int> tome in tomeInventory.tomeLevels)
        {
            InventoryItemPrefabUI ui = UnityEngine.Object
                .Instantiate(this.inventoryItemPrefab, this.tomesParent)
                .GetComponent<InventoryItemPrefabUI>();
            ui.gameObject.SetActive(true);
            ui.SetItem(DataManager.Instance.GetTome(tome.Key));
        }
        if (tomeInventory.tomeLevels.Count <= 0)
        {
            this.tomesParent.gameObject.SetActive(false);
        }
        foreach (KeyValuePair<EItem, ItemBase> item in itemInventory.items)
        {
            InventoryItemPrefabUI ui = UnityEngine.Object
                .Instantiate(this.inventoryItemPrefab, this.itemsParent)
                .GetComponent<InventoryItemPrefabUI>();
            ui.gameObject.SetActive(true);
            ui.SetItem(item.Key);
        }
    }
}

public partial class ItemPurchasedUI
{
    public sealed partial class _ShowNewItem_d__24
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__2__current = new WaitForSeconds(0.1f);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;
            this.__1__state = -1;
            this.__4__this.ShowPanel(this.unlockable.GetIcon(), this.unlockable.GetName());
            var args = new Dictionary<string, string> { { "item", this.unlockable.GetUnlockableTypeDisplayString() } };
            this.__4__this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "ITEM_PURCHASED").GetLocalizedString(new object[] { args }));
            return false;
        }
    }

    public sealed partial class _ShowNewItem_d__25
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__2__current = new WaitForSeconds(0.1f);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;
            this.__1__state = -1;
            this.__4__this.ShowPanel(this.__4__this.silverIcon, this.achievement.GetRewardString());
            this.__4__this.StartAnimation(LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "JUICE").GetLocalizedString());
            return false;
        }
    }
}

namespace Assets.Scripts.UI.HUD
{
    public partial class ObjectivePrefabUi
    {
        public void RefreshText()
        {
            if (this.eObjective == EObjective.Generic)
            {
                this.t_objective.text = this.localizedObjective.GetLocalizedString();
            }
            else if (this.eObjective == EObjective.CryptKeys)
            {
                Dictionary<string, string> args = new Dictionary<string, string>();
                args.Add("current", MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.CryptKey).ToString());
                args.Add("target", 4.ToString());
                this.t_objective.text = this.localizedObjective.GetLocalizedString(new object[] { args });
            }
            this.Invoke("PadAndRebuild", 0.5f);
        }

        public void Update()
        {
            if (this.timer >= 1f)
            {
                if (this.content.padding.left != 0) this.content.padding.left = 0;
                return;
            }
            if (!this.completed)
            {
                this.timer = Mathf.Clamp01(this.timer + MyTime.deltaTime / this.slideTime);
                this.content.padding.left = (int)((0f - (float)this.paddingWidth) * Mathf.Clamp01(Easing.OutCubic(this.timer)) + (float)this.paddingWidth);
                float num = Mathf.Clamp(this.timer * 4f - Mathf.Floor(this.timer * 4f / 1.9f) * 1.9f, 0f, 1.9f);
                float c = 0.95f - Mathf.Abs(num - 0.95f);
                this.overlay.color = new Color(c, c, c, 1f);
                this.content.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, Mathf.Clamp01(Easing.OutCirc(this.timer)));
                this.content.SetLayoutHorizontal();
                this.content.SetLayoutVertical();
                if (this.timer < 1f) return;
                this.overlay.color = Color.black;
                this.content.transform.localScale = Vector3.one;
                this.content.padding.left = 0;
                return;
            }
            this.timer = Mathf.Clamp01(this.timer + MyTime.deltaTime * 2f);
            float t = Mathf.Clamp01(Easing.InQuad(this.timer));
            this.overlay.color = new Color(
                this.completedColor.r * t,
                (this.completedColor.g - 1f) * t + 1f,
                this.completedColor.b * t,
                (this.completedColor.a - 1f) * t + 1f);
            this.content.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, Mathf.Clamp01(Easing.OutCirc(this.timer)));
        }

        public void Rebuild()
        {
            this.textSizer.Refresh();
            this.textSizer.Recalculate();
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.textSizer.transform as RectTransform);
            // The element type was lost in the decompile; the two virtual calls are the
            // layout-input pair that only LayoutGroup exposes.
            LayoutGroup[] layoutGroups = this.transform.GetComponentsInChildren<LayoutGroup>();
            for (int i = layoutGroups.Length - 1; i >= 0; i--)
            {
                layoutGroups[i].CalculateLayoutInputHorizontal();
                layoutGroups[i].CalculateLayoutInputVertical();
                LayoutRebuilder.ForceRebuildLayoutImmediate(layoutGroups[i].transform as RectTransform);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
        }
    }

    public partial class ObjectiveUi
    {
        public sealed partial class _AnimateObjective_d__20
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this.__2__current = new WaitForSeconds(1f);
                    this.__1__state = 1;
                    return true;
                }
                if (state != 1) return false;
                this.__1__state = -1;
                GameObject prefab = this.__4__this.objectivePrefab;
                GameObject instance = UnityEngine.Object.Instantiate(prefab, prefab.transform.parent);
                this.__4__this.currentObjective = instance.GetComponent<ObjectivePrefabUi>();
                this.__4__this.currentObjective.Set(this.objective, this.canComplete, this.eObjective);
                this.__4__this.a_new.Play();
                return false;
            }
        }
    }
}
