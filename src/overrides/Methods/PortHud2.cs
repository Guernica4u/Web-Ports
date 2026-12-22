using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;

// Second in-run HUD batch. Hand-ported from the recovered bodies in work/ported_next; the
// decompiler-lost constants were read from the machine code with tools/disasm.py:
//   HealthUI.SetHealthBarColor  alpha 0.75f
//   XpBarUI.Update              lerp speed 8/s, targets (desiredRatio, 1, 1) or (1, 1, 1) while leveling
//   XpAndGoldText.Add           pop threshold 2, pop factor 1.3
//   XpAndGoldText.Update        lerp speed 6/s
//   CrosshairUi.GetCrosshairRaycastPosition  x = width/2, y = lerp(yMin, yMax, crosshair_height)*height/2 + height/2
// Scene wiring checked in GeneratedMap.unity: HealthUI has three instances and two of them leave
// t_hp / t_shield / canvasGroup unassigned, so those references stay null-guarded exactly like the
// recovered body does (canvasGroup in RefreshHud). Every other reference used below is assigned.
public partial class HealthUI
{
    public void Start()
    {
        PlayerInventory playerInventory = GameManager.Instance.GetPlayerInventory();
        if (playerInventory != null)
        {
            this.UpdateBars(playerInventory.playerHealth);
        }
        this.RefreshHud();
    }

    // Already ported in PortUiA.cs; kept here because this batch lists it. Identical body.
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

    public void UpdateBars(PlayerHealth ph)
    {
        this.healthBar.transform.localScale = new Vector3((float)ph.hp / (float)ph.maxHp, 1f, 1f);
        if (this.t_hp != null)
        {
            this.t_hp.text = string.Format("{0:N0}/{1:N0}", ph.GetCombinedHp(), ph.GetCombinedMaxHp());
        }
        if (0f >= ph.maxShield)
        {
            this.shieldBar.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            Transform shieldParent = this.shieldBar.transform.parent;
            if (!shieldParent.gameObject.activeInHierarchy)
            {
                shieldParent.gameObject.SetActive(true);
            }
            this.shieldBar.transform.localScale = new Vector3(ph.shield / ph.maxShield, 1f, 1f);
            if (this.t_shield != null)
            {
                this.t_shield.text = string.Format("{0:N0}/{1:N0}", ph.shield, ph.maxShield);
            }
        }
        this.overhealBar.transform.localScale = new Vector3(ph.overheal / ((float)ph.maxHp + ph.maxOverheal), 1f, 1f);
    }

    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if (settingName == "hp_bar_color")
        {
            this.SetHealthBarColor((EHpBarColor)newValue);
        }
        if (settingName == "show_hud")
        {
            this.RefreshHud();
        }
    }

    public void SetHealthBarColor(EHpBarColor color)
    {
        Color c = MyColorUtility.GetHealthBarColor(color);
        RawImage image = this.healthBar.GetComponent<RawImage>();
        image.color = new Color(c.r, c.g, c.b, 0.75f);
    }
}

public partial class XpBarUI
{
    public void Start()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        if (player.inventory == null) return;
        this.Refresh(player.inventory.playerXp);
    }

    public void Update()
    {
        Transform bar = this.xpBar.transform;
        Vector3 scale = bar.localScale;
        float t = Mathf.Clamp01(Time.deltaTime * 8f);
        if (LevelupScreen.isLevelingUp)
        {
            bar.localScale = new Vector3(Mathf.Lerp(scale.x, 1f, t), Mathf.Lerp(scale.y, 1f, t), Mathf.Lerp(scale.z, 1f, t));
        }
        else
        {
            bar.localScale = new Vector3(Mathf.Lerp(scale.x, this.desiredRatio, t), Mathf.Lerp(scale.y, 1f, t), Mathf.Lerp(scale.z, 1f, t));
        }
    }

    public void SetLevelText(int level)
    {
        Dictionary<string, string> args = new Dictionary<string, string>();
        args.Add("level", level.ToString());
        string text = LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", args);
        this.t_levelText.text = text;
    }

    public void OnLevelupShow()
    {
        this.xpBar.material = this.rainbow;
    }

    public void OnLevelupHide()
    {
        this.xpBar.material = this.defaultMaterial;
        this.xpBar.transform.localScale = new Vector3(0f, 1f, 1f);
    }
}

public partial class ItemsHud
{
    public void OnItemAdded(EItem item)
    {
        if (!this.itemToPrefab.ContainsKey(item))
        {
            GameObject element = UnityEngine.Object.Instantiate<GameObject>(this.prefab, this.prefab.transform.parent);
            ItemsHudElementPrefab elementPrefab = element.GetComponent<ItemsHudElementPrefab>();
            elementPrefab.gameObject.SetActive(true);
            this.itemToPrefab.Add(item, elementPrefab);
            ItemData itemData = DataManager.Instance.GetItem(item);
            elementPrefab.icon.texture = itemData.GetIcon();
        }
        ItemsHudElementPrefab existing = this.itemToPrefab[item];
        existing.SetAmount(MyPlayer.Instance.inventory.itemInventory.GetAmount(item));
    }
}

public partial class ItemsHudElementPrefab
{
    public void Set(ItemData itemData)
    {
        this.icon.texture = itemData.GetIcon();
    }

    public void SetAmount(int amount)
    {
        if (amount > 1)
        {
            this.t_amount.text = "x" + amount.ToString();
        }
        else
        {
            this.t_amount.text = "";
        }
    }
}

public partial class LowHpUi
{
    public void Update()
    {
        Color c = this.vignette.color;
        this.vignette.color = new Color(c.r, c.g, c.b, MyPlayer.Instance.playerEffects.dangerValue * this.maxOpacity);
    }
}

public partial class XpAndGoldText
{
    public void Add(int amount)
    {
        if (amount < 0) return;
        if (!this.gameObject.activeInHierarchy)
        {
            this.gameObject.SetActive(true);
            this.amount = 0;
        }
        Vector3 scale = this.transform.localScale;
        if (scale.x < 2f)
        {
            this.transform.localScale = new Vector3(scale.x * 1.3f, scale.y * 1.3f, scale.z * 1.3f);
        }
        this.amount += amount;
        this.text.text = this.prefix + this.amount.ToString();
        this.startFadeTime = MyTime.time + this.timeToFade;
    }
}

public partial class CrosshairUi
{
    public void CheckVisible()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        if (player.inventory == null) return;
        if (player.inventory.weaponInventory == null) return;
        if (player.inventory.weaponInventory.weapons == null) return;
        bool wasVisible = this.isVisible;
        this.isVisible = false;
        if (player.inventory.weaponInventory.hasAimableWeapon)
        {
            this.isVisible = player.playerInput.aiming;
        }
        if (this.isVisible != wasVisible)
        {
            this.crosshairInner.gameObject.SetActive(this.isVisible);
            this.crosshairOuter.gameObject.SetActive(this.isVisible);
        }
    }

    public static Vector3 GetCrosshairRaycastPosition()
    {
        int screenHeight = Screen.height;
        float halfHeight = (float)screenHeight * 0.5f;
        float min = CrosshairUi.yMin;
        float max = CrosshairUi.yMax;
        SaveManager saveManager = SaveManager.__field_Instance;
        float height = Mathf.Clamp01(saveManager.config.cfGameSettings.crosshair_height);
        return new Vector3((float)Screen.width * 0.5f, ((max - min) * height + min) * ((float)screenHeight * 0.5f) + halfHeight, 0f);
    }
}
