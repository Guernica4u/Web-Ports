using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;

// Hand-ported from the recovered bodies and the machine code (constants read from the disassembly).
public partial class AlertIcon
{
    public void Update()
    {
        if (this.nextUpdateTime > Time.time) return;
        this.nextUpdateTime = Time.time + 1f / this.fps;
        this.transform.localScale = Vector3.one * (Mathf.Sin(Time.time * this.scaleSpeed) * this.scaleAmount + 1f);
        this.transform.localEulerAngles = new Vector3(0f, 0f, this.defaultZRot + Mathf.Sin(Time.time * this.rotationSpeed) * this.rotationAmount);
    }
}

public partial class ButtonTextWrapper
{
    public void Refresh()
    {
        if (this.t_text == null) return;
        this.t_text.rectTransform.anchoredPosition = new Vector2(this.offsetLeftX, this.rect.sizeDelta.y * this.yOffsetRatio);
        Vector2 size = this.t_text.GetPreferredValues();
        this.rect.sizeDelta = new Vector2(size.x + 2 * this.paddingX, size.y + 2 * this.paddingY);
    }
}

public partial class ToolTip
{
    public void SetTip(string text, RectTransform uiElement)
    {
        this.t_tip.text = text;
        this.visible = true;
        this.useMouse = false;
        Vector3[] c = new Vector3[4];
        uiElement.GetWorldCorners(c);
        this.transform.position = (c[2] + c[1]) * 0.5f + Vector3.up * 5f;
    }

    public void Update()
    {
        float step = Time.deltaTime * this.speed;
        this.x = Mathf.Clamp01(this.visible ? this.x + step : this.x - step);
        float e = Easing.InOutQuad(this.x);
        this.group.alpha = this.x;
        this.group.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, e);
        if (this.useMouse)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(this.parentCanvas.transform as RectTransform, Input.mousePosition, this.parentCanvas.worldCamera, out Vector2 local);
            Vector3 world = this.parentCanvas.transform.TransformPoint(local);
            Vector2 off = this.offset * this.parentCanvas.scaleFactor * Vector2.one;
            this.transform.position = new Vector3(world.x + off.x, world.y + off.y, 0f);
        }
        // keep the box on screen
        Vector3[] c = new Vector3[4];
        this.backDrop.GetWorldCorners(c);
        float dx = c[2].x > Screen.width ? c[2].x - Screen.width : (c[0].x < 0f ? c[0].x : 0f);
        float dy = c[2].y > Screen.height ? c[2].y - Screen.height : (c[0].y < 0f ? c[0].y : 0f);
        Vector3 p = this.transform.position;
        this.transform.position = new Vector3(p.x - dx, p.y - dy, p.z);
    }
}

public partial class UiTextPopup
{
    public Vector2 TransformCameraToOverlaySpace(Vector3 position) => new Vector2(position.x, position.y);

    public void SetText(string text, Vector3 position, Color color, float desiredScale = 1.0f)
    {
        this.parent.SetActive(true);
        this.sfx.Play(0f, 1.0f);
        this.upSpeed = 70f;
        this.parent.transform.position = position;
        this.t_text.color = color;
        this.t_text.text = text;
        this.fadeTimer = 0f;
        this.fading = false;
        this.desiredScale = desiredScale * Vector3.one;
        this.parent.transform.localScale = Vector3.zero;
        this.CancelInvoke();
        this.Invoke("StartFade", this.startFadeTime);
    }

    public void Update()
    {
        if (this.fadeTimer < 1f)
        {
            if (!this.fading)
            {
                this.fadeTimer = Mathf.Clamp01(this.fadeTimer + Time.deltaTime / (this.fadeTime * 0.5f));
                this.canvasGroup.alpha = this.fadeTimer;
            }
            else
            {
                this.fadeTimer = Mathf.Clamp01(this.fadeTimer + Time.deltaTime / this.fadeTime);
                this.canvasGroup.alpha = 1f - this.fadeTimer;
            }
        }
        this.upSpeed = Mathf.Lerp(this.upSpeed, 0f, Mathf.Clamp01(Time.deltaTime * 2.5f));
        Transform t = this.parent.transform;
        t.position += Vector3.up * Time.deltaTime * this.upSpeed;
        t.localScale = Vector3.Lerp(t.localScale, this.desiredScale, Mathf.Clamp01(Time.deltaTime * this.scaleSpeed));
    }
}

public partial class UiFocusManager
{
    public void Update()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;
        if (es.currentSelectedGameObject != null) { this.lastSelected = es.currentSelectedGameObject; return; }
        if (this.lastSelected != null && Input.GetMouseButtonDown(0)) es.SetSelectedGameObject(this.lastSelected);
    }
}

public partial class ResolutionListener
{
    public void Update()
    {
        if (!this.content.activeInHierarchy) return;
        this.timeout -= Time.deltaTime;
        this.timerText.text = string.Format("{0:D2}", (int)Math.Floor(Math.Max(0f, this.timeout)));
        if (this.timeout > 0f) return;
        this.revertAction?.Invoke(this.oldValue);
        this.content.SetActive(false);
        if (SaveManager.__field_Instance != null) SaveManager.__field_Instance.SaveConfig();
    }
}

public partial class LeaderboardResetTimer
{
    public void Update()
    {
        DateTime now = DateTime.UtcNow;
        DateTime reset = now.Date.AddDays((7 - (int)now.DayOfWeek) % 7).AddHours(20.0);
        if (now >= reset) reset = reset.AddDays(7.0);
        TimeSpan left = reset - now;
        if (left.TotalSeconds < 0) left = TimeSpan.Zero;
        this.countdownText.text = "<size=90%>Reset</size>\n" + string.Format("{0}:{1:D2}:<size=90%>{2:D2}</size>", (int)left.TotalHours, left.Minutes, left.Seconds);
    }
}

public partial class ItemPurchasedUI
{
    public void Animate()
    {
        float t = this.animatorTime;
        float card = Easing.OutElastic(Mathf.Clamp01(t * 0.85f));
        float tilt = Easing.OutElastic(Mathf.Clamp01(t * 0.5f));
        this.itemDisplay.transform.localScale = card * Vector3.one;
        this.itemDisplay.transform.localRotation = Quaternion.Euler(0f, this.yRotation, (tilt - 1f) * 10f);
        this.yRotation = Mathf.Lerp(this.yRotation, 0f, Mathf.Clamp01(Time.deltaTime * 3f));
        float nt = Mathf.Clamp01((t - 0.1f) * 0.5f);
        this.itemNameText.transform.localScale = Easing.OutPower(nt, 20) * Vector3.one;
        this.itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (Easing.OutElastic(nt) - 1f) * 10f);
        this.extraText.transform.localScale = Easing.OutPower(Mathf.Clamp01(t - 0.5f), 10) * Vector3.one;
        this.animatorTime += Time.deltaTime * this.animatorSpeed;
    }
}

public partial class SkinData
{
    public int CompareTo(SkinData other)
    {
        if (this == other) return 0;
        if (other == null) return 1;
        if (this.character != other.character) return this.character.CompareTo(other.character);
        return this.skinType.CompareTo(other.skinType);
    }

    public override int GetPrice() => (int)Math.Round((float)((int)this.skinType * 6) * 1.75f);
}

public partial class ChallengeData
{
    public override int CompareTo(MyAchievement otherAch)
    {
        ChallengeData o = otherAch as ChallengeData;
        if (o == null) return base.CompareTo(otherAch);
        if (this == o) return 0;
        int c = this.map.CompareTo(o.map);
        if (c != 0) return c;
        c = this.tier.CompareTo(o.tier);
        if (c != 0) return c;
        c = this.sortingOrder.CompareTo(o.sortingOrder);
        if (c != 0) return c;
        return string.Compare(this.internalName, o.internalName, StringComparison.Ordinal);
    }
}

public partial class MyButtonQuest
{
    public void Set(MyAchievement achievement)
    {
        this.__field_achievement = achievement;
        bool completed = achievement.IsCompleted();
        bool claimed = achievement.IsClaimed();
        this.t_description.text = achievement.GetUnlockRequirement();
        this.t_reward.text = string.Format("<size=110%><sprite name=silver></size> {0}", achievement.GetSilverReward());
        Color dc = MyColorUtility.DifficultyToColor(achievement.difficulty);
        this.i_colorOutline.color = dc;
        this.i_completeCheck.color = Color.Lerp(dc, Color.white, 0.4f);
        this.i_colorBg.color = completed ? this.bgColorCompleted : this.bgColorDefault;
        float frac;
        if (achievement.IsTrackingStat())
        {
            float v = Mathf.Clamp(MyStats.GetStat(achievement.statName), 0f, achievement.targetValue);
            this.t_progress.text = string.Format("{0:N0}/{1:N0}", v, achievement.targetValue);
            frac = v / achievement.targetValue;
        }
        else
        {
            frac = (claimed || completed) ? 1f : 0f;
            this.t_progress.text = frac > 0f ? "1 / 1" : "0 / 1";
        }
        this.i_progressBar.transform.localScale = new Vector3(frac, 1f, 1f);
        this.i_progressBar.color = MyColorUtility.GetRedToGreenGradient(frac);
        this.i_icon.texture = achievement.GetIcon();
        float ic = completed ? 1f : 0f;
        this.i_icon.color = new Color(ic, ic, ic, 1f);
        this.t_claimAmount.text = "<size=115%><sprite name=silver></size> " + achievement.GetSilverReward().ToString();
        this.claimOverlay.SetActive(completed && !claimed);
        this.rewardContainer.SetActive(!completed && !claimed);
        this.i_completeCheck.gameObject.SetActive(completed || claimed);
    }
}

public partial class UnlockContainer
{
    public Color GetBackgroundColor(UnlockableBase unlockable)
    {
        if (unlockable is ItemData item) return Color.Lerp(item.GetColor(), Color.white, 0.25f);
        return this.defaultBackgroundColor;
    }

    public void SetUnlocked(bool isUnlocked)
    {
        this.icon.color = isUnlocked ? Color.white : Color.black;
        this.backgroundLocked.gameObject.SetActive(!isUnlocked);
        this.backgroundUnlocked.gameObject.SetActive(isUnlocked);
    }

    public void Set(UnlockableBase unlockable)
    {
        this.unlockable = unlockable;
        this.icon.enabled = true;
        this.backgroundUnlocked.color = this.GetBackgroundColor(unlockable);
        this.fullGameOnly = !unlockable.isEnabled;
        this.isUnlocked = !this.fullGameOnly && MyAchievements.IsUnlocked(unlockable, out this.requirementsString);
        this.fullReleaseOnly.gameObject.SetActive(this.fullGameOnly);
        this.icon.texture = this.fullGameOnly ? this.t_unknown : unlockable.GetIcon();
        this.backgroundUnlocked.color = this.GetBackgroundColor(unlockable);
        this.isPurchased = MyAchievements.IsPurchased(unlockable);
        this.notPurchasedOverlay.SetActive(this.isUnlocked && !this.isPurchased);
        this.t_price.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", unlockable.GetPrice());
        SaveManager sm = SaveManager.__field_Instance;
        this.alert.SetActive(sm != null && sm.progression.newUnlockables.Contains(unlockable.GetInternalName()));
        this.SetUnlocked(this.isUnlocked);
        if (this.activationToggle == null) return;
        bool toggle = this.isPurchased && MyAchievements.CanToggleActivation(unlockable);
        this.activationToggle.SetActive(toggle);
        if (!toggle) { this.unactivatedOverlay.SetActive(false); return; }
        this.activationToggleCheckmark.SetActive(MyAchievements.IsActivated(unlockable));
        this.unactivatedOverlay.SetActive(!this.activationToggleCheckmark.activeSelf);
    }
}

public partial class UnlocksFooter
{
    public void Refresh(UnlockContainer container)
    {
        this.extraInformation.gameObject.SetActive(false);
        this.requirementsContainer.gameObject.SetActive(true);
        this.unlockContainer.Set(container.unlockable);
        this.t_suggestedBy.text = string.Empty;
        UnlockableBase u = container.unlockable;
        if (u == null || !u.isEnabled)
        {
            this.t_unlockDescription.gameObject.SetActive(true);
            this.t_unlockName.gameObject.SetActive(true);
            this.t_unlockName.text = "???";
            this.t_unlockDescription.text = "";
            this.t_suggestedBy.text = "";
            this.buyContainer.SetActive(false);
            this.requirementsContainer.gameObject.SetActive(false);
            this.extraInformation.gameObject.SetActive(false);
            return;
        }
        this.buyButton.gameObject.SetActive(true);
        foreach (RequirementPrefab r in this.reqContainers) r.gameObject.SetActive(false);
        this.buyContainer.SetActive(container.isUnlocked && !container.isPurchased);
        this.t_unlockName.text = u.GetName();
        RectTransform rt = this.requirementsContainer.GetComponent<RectTransform>();
        if (!container.isUnlocked)
        {
            this.t_unlockDescription.gameObject.SetActive(false);
            this.requirementsContainer.Set(u);
            rt.anchoredPosition = this.reqContainerPosDefault;
            rt.sizeDelta = this.reqContainerScaleDefault;
            return;
        }
        if (!container.isPurchased)
        {
            this.t_buyPrice.text = "<sprite name=silver> " + u.GetPrice().ToString();
            this.t_unlockDescription.gameObject.SetActive(false);
            this.requirementsContainer.gameObject.SetActive(true);
            this.requirementsContainer.Set(u);
            foreach (RequirementPrefab r in this.requirementsContainer.reqContainers) { r.progress.SetActive(false); r.t_progress.text = ""; }
            rt.anchoredPosition = this.reqContainerPosSmall;
            rt.sizeDelta = this.reqContainerScaleSmall;
            return;
        }
        this.t_unlockDescription.gameObject.SetActive(true);
        this.t_unlockDescription.text = u.GetDescription();
        if (!string.IsNullOrEmpty(u.author))
            this.t_suggestedBy.text = LocalizationUtility.GetLocalizedString("Unlockables", "SUGGESTED_BY", new Dictionary<string, string> { { "author", u.author } });
        this.extraInformation.gameObject.SetActive(true);
        this.extraInformation.t_infoNumbers.gameObject.SetActive(false);
        if (u is WeaponData w) this.extraInformation.SetInfoWeapon(w);
        else if (u is CharacterData ch) this.extraInformation.SetCharacterInformation(ch);
        else this.extraInformation.gameObject.SetActive(false);
    }

    public UnlocksFooter() : base()
    {
        this.reqContainerPosDefault = new Vector2(662f, -100f);
        this.reqContainerPosSmall = new Vector2(563f, -100f);
        this.reqContainerScaleDefault = new Vector2(1000f, 77f);
        this.reqContainerScaleSmall = new Vector2(800f, 77f);
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    using Assets.Scripts.Inventory__Items__Pickups.Items;

    public partial class Rarity
    {
        // weight i *= 1.5^(-(n-i-1) * 1.5 * ln(1+luck)), then normalised: luck shifts weight to the rarer end
        public static void CalculateRarityWeights(float[] rarityWeights, float luck)
        {
            float k = Mathf.Log(luck + 1f) * 1.5f;
            int n = rarityWeights.Length;
            for (int i = 0; i < n; i++) rarityWeights[i] *= Mathf.Pow(1.5f, (n - i - 1) * -k);
            float sum = rarityWeights.Sum();
            for (int i = 0; i < n; i++) rarityWeights[i] /= sum;
        }

        static int Roll(float[] w)
        {
            float r = UnityEngine.Random.Range(0f, 1f), acc = 0f;
            for (int i = 0; i < w.Length; i++) { acc += w[i]; if (acc >= r) return i; }
            return -1;
        }

        static readonly ERarity[] offerRarities = { ERarity.Common, ERarity.Uncommon, ERarity.Rare, ERarity.Epic, ERarity.Legendary };

        public static ERarity GetEncounterOfferRarity(float luck)
        {
            float[] w = { 1.5f, 0.3f, 0.15f, 0.04f, 0.0085f };
            CalculateRarityWeights(w, luck);
            int i = Roll(w);
            return i < 0 ? ERarity.Common : offerRarities[i];
        }

        public static ERarity GetUpgradeOfferRarity(float luck) => GetEncounterOfferRarity(luck);

        public static EItemRarity GetShadyGuyRarity(float luck, float[] customWeights = default)
        {
            EItemRarity[] r = { EItemRarity.Common, EItemRarity.Rare, EItemRarity.Epic, EItemRarity.Legendary };
            float[] w = customWeights ?? new float[] { 1f, 0.5f, 0.25f, 0.125f };
            CalculateRarityWeights(w, luck);
            int i = Roll(w);
            return i < 0 ? default : r[i];
        }
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression
{
    public partial class MapProgress
    {
        public List<ECharacter> GetTierCompletionCharacters(int tier)
        {
            if (!this.tierCompletionsWithCharacters.ContainsKey(tier)) this.tierCompletionsWithCharacters[tier] = new HashSet<ECharacter>();
            return this.tierCompletionsWithCharacters[tier].ToList();
        }

        public string GetTierFastestTimeString(int tier)
        {
            if (!this.tierFastestTimes.ContainsKey(tier)) return "-";
            float s = this.tierFastestTimes[tier];
            TimeSpan ts = TimeSpan.FromSeconds(s);
            float sec = s % 60f;
            return "<size=110%><sprite name=clock></size> " + string.Format("{0:D2}:{1:00}<size=75%>.{2}</size>", ts.Minutes, Math.Floor(sec), (int)((sec % 1f) * 10f));
        }
    }
}

namespace MilkShake
{
    public partial class ShakeParameters
    {
        public ShakeParameters(IShakeParameters original) : base()
        {
            this.shakeType = original.ShakeType;
            this.strength = original.Strength;
            this.roughness = original.Roughness;
            this.fadeIn = original.FadeIn;
            this.fadeOut = original.FadeOut;
            this.positionInfluence = original.PositionInfluence;
            this.rotationInfluence = original.RotationInfluence;
        }
    }

    public partial class ShakeInstance
    {
        public ShakeInstance(Nullable<int> seed = default) : base()
        {
            int s = seed ?? UnityEngine.Random.Range(-10000, 10000);
            this.baseSeed = s;
            this.StrengthScale = 1f;
            this.RoughnessScale = 1f;
            this.seed1 = s * 0.5f;
            this.seed2 = s / 3f;
            this.seed3 = s * 0.25f;
            this.fadeTimer = 0f;
            this.pauseTimer = 0f;
            this.noiseTimer = s;
        }

        public ShakeInstance(IShakeParameters shakeData, Nullable<int> seed = default) : this(seed)
        {
            this.ShakeParameters = new ShakeParameters(shakeData);
            this.fadeInTime = shakeData.FadeIn;
            this.fadeOutTime = shakeData.FadeOut;
            this.__field_State = ShakeState.FadingIn;
        }
    }

    public partial class Shaker
    {
        public void Update()
        {
            Vector3 pos = Vector3.zero;
            Vector3 rot = Vector3.zero;
            for (int i = 0; i < this.activeShakes.Count; i++)
            {
                ShakeInstance instance = this.activeShakes[i];
                if (instance.__field_State == ShakeState.Stopped && instance.RemoveWhenStopped)
                {
                    this.activeShakes.RemoveAt(i);
                    i--;
                    continue;
                }
                ShakeResult result = instance.UpdateShake(Time.deltaTime);
                pos += result.PositionShake;
                rot += result.RotationShake;
            }
            this.transform.localPosition = pos;
            this.transform.localEulerAngles = rot;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks
{
    public partial class WeaponAttack
    {
        static WeaponAttack() { WeaponAttack.waitEndOfFrame = new WaitForEndOfFrame(); }
    }
}
