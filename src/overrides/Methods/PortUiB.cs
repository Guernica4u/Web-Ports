using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
public partial class MainMenu
{
    public sealed partial class _AnimateNewButtons_d__15
    {
        void IDisposable.Dispose()
        {
            int state = this.__1__state;
            if (state == -3 || state == 2 || state == 3)
            {
                this.__1__state = -1;
                this.__7__wrap1.Dispose();
            }
        }

        bool IEnumerator.MoveNext()
        {
            if (this.__1__state == 0)
            {
                this.__1__state = -1;
                ButtonManager.enabled = false;
                this.__4__this.blockRaycastOverlay.SetActive(true);
                this.__4__this.isAnimating = true;
                foreach (GameObject o in this.objects)
                {
                    o.SetActive(true);
                    o.transform.localScale = Vector3.zero;
                }
                UiUtility.RebuildUi(this.__4__this.transform);
                this.__2__current = new WaitForSecondsRealtime(1f);
                this.__1__state = 1;
                return true;
            }
            if (this.__1__state == 2)
            {
                goto InnerNext;
            }
            if (this.__1__state == 1 || this.__1__state == 3)
            {
                if (this.__1__state == 3) this._o_5__3 = null;
                this.__7__wrap1 = this.objects.GetEnumerator();
                goto OuterNext;
            }
            return false;

            OuterNext:
            if (!this.__7__wrap1.MoveNext())
            {
                this.__1__state = -1;
                this.__7__wrap1.Dispose();
                ButtonManager.enabled = true;
                this.__4__this.blockRaycastOverlay.SetActive(false);
                this.__4__this.isAnimating = false;
                ButtonManager.ForceHoverButton(this.__4__this.btnPlay);
                return false;
            }
            this._o_5__3 = this.__7__wrap1.Current;
            this._o_5__3.SetActive(true);
            this._scaleTime_5__4 = 0.25f;
            this._timer_5__5 = 0f;
            GameObject particles = UnityEngine.Object.Instantiate<GameObject>(this.__4__this.newButtonParticles, this.__4__this.newButtonParticles.transform.parent);
            particles.transform.position = this._o_5__3.transform.position;
            particles.SetActive(true);
            particles.AddComponent<DestroyObject>().time = 0.8f;
            AudioManager.Instance.PlayNewMenuButton();

            InnerNext:
            if (this._scaleTime_5__4 > this._timer_5__5)
            {
                this._timer_5__5 += Time.deltaTime;
                this._o_5__3.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, Easing.InOutQuad(Mathf.Clamp01(this._timer_5__5 / this._scaleTime_5__4)));
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
            this.__2__current = new WaitForSecondsRealtime(0.6f);
            this.__1__state = 3;
            return true;
        }
    }
}

public partial class ShrineInformationUi
{
    public void FixedUpdate()
    {
        if (this.ticksUntilInit > 0)
        {
            this.ticksUntilInit--;
            if (this.ticksUntilInit != 0) return;
        }
        else if (this.ticksUntilInit < 0)
        {
            return;
        }
        this.ticksUntilInit = -1;
        this.Init();
    }

    public void Init()
    {
        if (this.entries != null)
        {
            foreach (ShrineInformationPrefab entry in this.entries)
            {
                UnityEngine.Object.Destroy(entry.gameObject);
            }
        }
        this.prefab.SetActive(true);
        this.entries = new List<ShrineInformationPrefab>();
        List<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>> sorted =
            new List<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>>(InteractablesStatus.interactablesByName);
        sorted.Sort(ShrineInformationUi.__c.__9._Init_b__10_0);
        foreach (KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> pair in sorted)
        {
            ShrineInformationPrefab info = UnityEngine.Object.Instantiate<GameObject>(this.prefab, this.prefab.transform.parent).GetComponent<ShrineInformationPrefab>();
            info.debugName = pair.Key;
            info.container = pair.Value;
            info.t_name.text = pair.Key;
            info.Refresh();
            this.entries.Add(info);
        }
        this.prefab.SetActive(false);
        this.Refresh();
        this.Invoke("Rebuild", 0.1f);
    }

    public sealed partial class __c
    {
        public int _Init_b__10_0(KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> a, KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> b)
        {
            return string.Compare(a.Key, b.Key, StringComparison.Ordinal);
        }
    }
}

public partial class ShrineInformationPrefab
{
    public void Refresh()
    {
        bool canShow = this.CanShow();
        this.gameObject.SetActive(canShow);
        if (!canShow) return;
        this.t_values.text = string.Format("{0} / {1}", this.container.numUsed, this.container.numTotal);
    }

    public bool CanShow()
    {
        bool isCrypt = GameManager.Instance != null && GameManager.Instance.__field_isCrypt;
        bool isCryptInteractable = this.debugName == InteractableChest.debugNameCrypt || this.debugName == InteractablePot.debugNameCrypt;
        return isCrypt == isCryptInteractable;
    }
}

public partial class TargetOfInterestPrefab
{
    public void SetEnemy(Enemy enemy)
    {
        if (this.enemy == enemy) return;
        this.enemy = enemy;
        this.hpBar.color = this.defaultColor;
        this.gameObject.SetActive(enemy != null);
        if (enemy == null) return;
        this.t_name.text = enemy.__field_enemyData.GetName();
        this.UpdateHp();
        this.canvasGroup.alpha = 0f;
        this.fadeTimer = 0f;
        this.t_armor.gameObject.SetActive(false);
        if (enemy.__field_armorMax > 0 && this.enemy == enemy)
        {
            this.t_armor.gameObject.SetActive(true);
            this.t_armor.text = string.Empty;
            for (int i = 0; i < enemy.__field_armorMax; i++)
            {
                this.t_armor.text += i < enemy.__field_armorCurrent ? "<sprite name=Shield>" : "<sprite name=ShieldBroken>";
            }
        }
        this.bloodmarkRatio = 0f;
        this.poisonRatio = 0f;
        this.poisonTargetRatio = 0f;
        this.bloodmarkTargetRatio = 0f;
        this.bloodmark.transform.localScale = Vector3.zero;
        this.poison.transform.localScale = Vector3.zero;
    }

    public void UpdateHp()
    {
        if (this.enemy == null) return;
        float hp = Mathf.Round(this.enemy.__field_hp);
        float maxHp = Mathf.Round(this.enemy.maxHp);
        this.t_hp.text = DamageNumbers.FormatDamageNumber(hp, "0.0") + " / " + DamageNumbers.FormatDamageNumber(maxHp, "0.0");
        float ratio = Mathf.Clamp01(hp / maxHp);
        this.hpBar.transform.localScale = new Vector3(ratio, 1f, 1f);
        if (this.bloodmarkTargetRatio + this.poisonTargetRatio > 1f)
        {
            this.poisonTargetRatio = 1f - this.bloodmarkTargetRatio;
        }
    }

    public void UpdateDebuffs()
    {
        float bloodmarkTarget;
        if (this.enemy.HasDebuff(EDebuff.Bloodmark))
        {
            DebuffBloodmark bloodmark = (DebuffBloodmark)this.enemy.debuffs[EDebuff.Bloodmark];
            bloodmarkTarget = Mathf.Clamp01(bloodmark.damage / this.enemy.maxHp);
        }
        else
        {
            bloodmarkTarget = 0f;
        }
        this.bloodmarkTargetRatio = bloodmarkTarget;

        float poisonTarget;
        if (this.enemy.HasDebuff(EDebuff.Poison))
        {
            DebuffPoison poison = (DebuffPoison)this.enemy.debuffs[EDebuff.Poison];
            poisonTarget = Mathf.Clamp01(poison.GetDamageForHpBar() / this.enemy.maxHp);
        }
        else
        {
            poisonTarget = 0f;
        }
        this.poisonTargetRatio = poisonTarget;

        this.bloodmarkRatio = Mathf.Lerp(this.bloodmarkRatio, this.bloodmarkTargetRatio, Mathf.Clamp01(MyTime.deltaTime * this.debuffLerpSpeed));
        this.poisonRatio = Mathf.Lerp(this.poisonRatio, this.poisonTargetRatio, Mathf.Clamp01(MyTime.deltaTime * this.debuffLerpSpeed));

        Vector3 hpScale = this.hpBar.transform.localScale;
        this.bloodmarkRatio = Mathf.Min(this.bloodmarkRatio, hpScale.x);
        this.poisonRatio = Mathf.Min(this.poisonRatio, hpScale.x - this.bloodmarkRatio);

        float width = this.hpBar.rectTransform.rect.width;
        this.bloodmark.transform.localScale = new Vector3(this.bloodmarkRatio, 1f, 1f);
        this.poison.transform.localScale = new Vector3(this.poisonRatio, 1f, 1f);
        this.poison.rectTransform.anchoredPosition = new Vector2(hpScale.x * width - this.poisonRatio * width + 2f, 0f);
    }
}

public partial class TargetOfInterestUi
{
    public void Update()
    {
        if (UiManager.Instance.cinematicBars.topBar.gameObject.activeSelf) return;
        while (this.addTargetQueue.Count > 0)
        {
            Enemy enemy = this.addTargetQueue.Dequeue();
            if (this.activeTargets.Count >= this.prefabs.Count)
            {
                this.queuedTargets.Add(enemy);
            }
            else
            {
                this.activeTargets.Add(enemy);
                this.RefreshPrefabs();
            }
        }
    }
}

public partial class ChallengeCompletedUi
{
    public void Animate()
    {
        if (!this.content.activeSelf) return;
        float real1 = Mathf.Clamp01((this.animatorTime - 0.1f) * 0.5f);
        float real5 = Mathf.Clamp01(this.animatorTime - 0.5f);
        float real6 = Easing.OutPower(real1, 20);
        float real7 = Easing.OutElastic(real1);
        this.text.transform.localScale = real6 * Vector3.one;
        this.text.transform.localRotation = Quaternion.Euler(0f, 0f, (real7 - 1f) * 5f);
        float real27 = Easing.OutPower(real5, 10);
        this.challengeBox.transform.localScale = real27 * Vector3.one;
        this.animatorTime += MyTime.deltaTime * this.animatorSpeed;
        if (this.animatorTime > 1.5f) this.animatorSpeed = -0.8f;
        if (this.animatorSpeed < 0f)
        {
            if (this.animatorTime < 0.55f) this.background.CrossFadeAlpha(0f, 0.3f, false);
        }
        if (this.animatorTime < 0f)
        {
            this.animatorTime = 0f;
            this.content.SetActive(false);
            this.particles.gameObject.SetActive(false);
        }
    }
}

public partial class VictoryScreen
{
    public void Animate()
    {
        float real1 = Mathf.Clamp01(this.animatorTime * 0.85f);
        float real3 = Mathf.Clamp01(this.animatorTime * 0.5f);
        float real5 = Mathf.Clamp01((this.animatorTime - 0.1f) * 0.5f);
        float real8 = Easing.OutElastic(real1);
        float real9 = Easing.OutElastic(real3);
        this.itemDisplay.transform.localScale = real8 * Vector3.one;
        this.itemDisplay.transform.localRotation = Quaternion.Euler(0f, 0f, (real9 - 1f) * 10f);
        this.yRotation = Mathf.Lerp(this.yRotation, 0f, Mathf.Clamp01(Time.deltaTime * 3f));
        float real34 = Easing.OutPower(real5, 20);
        float real35 = Easing.OutElastic(real5);
        this.itemNameText.transform.localScale = real34 * Vector3.one;
        this.itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (real35 - 1f) * 10f);

        if (this.extraText.gameObject.activeInHierarchy)
        {
            this.extraText.transform.localScale = Vector3.Lerp(this.extraText.transform.localScale, Vector3.one, Mathf.Clamp01(Time.deltaTime * 6f));
        }

        this.animatorTime += Time.deltaTime * this.animatorSpeed;

        if (this.silverStarted && this.silverAnimateTime > this.silverTimer)
        {
            this.silverTimer = Mathf.Clamp(this.silverTimer + Time.deltaTime, 0f, this.silverAnimateTime);
            float progress = Mathf.Clamp01(this.silverTimer / this.silverAnimateTime);
            float multiplier = this.maxSilver * progress;
            double rounded = Math.Round((double)multiplier);
            double floored = Math.Floor(this.silverTimer / 0.12f);
            int shown = Math.Max((int)rounded, (int)floored);
            this.extraText.text = string.Format("<sprite name=silver> {0}", shown) + "\n<size=60%>Silver Earned";
            if (this.silverSfx != null)
            {
                this.silverSfx.pitch = progress * 0.25f + 1f;
                this.silverSfx.volume = progress * 0.2f + 0.3f;
            }
            if (this.silverTimer >= this.silverAnimateTime || shown >= this.maxSilver) this.FinishSilverCounter();
        }

        if (this.silverTimer > 0f && this.silverAnimateTime > this.silverTimer)
        {
            if (SaveManager.__field_Instance != null && SaveManager.__field_Instance.config != null && MyInputManager.GetButtonDown(MyInputManager.Interact))
            {
                this.FinishSilverCounter();
            }
        }
    }
}

public partial class FinalSwarmSilverUi
{
    public void UpdateMultiplier()
    {
        if (this.nextCheckTime > MyTime.time) return;
        this.nextCheckTime = MyTime.time + this.checkInterval;
        float timerLerp = this.GetTimerLerp();
        float clamped = Mathf.Clamp01(timerLerp);
        float multiplier = (this.maxMultiplier - 1f) * clamped + 1f;
        float rounded = (float)Math.Round((double)multiplier, 2, MidpointRounding.ToEven);
        if (rounded > this.lastMultiplier)
        {
            StatModifier statModifier = new StatModifier();
            statModifier.modification = rounded;
            statModifier.modifyType = EStatModifyType.Multiplication;
            statModifier.stat = EStat.SilverIncreaseMultiplier;
            MyPlayer.Instance.inventory.statInventory.ChangeMovingStat(this.modifierName, statModifier);

            this.coin.transform.localScale = Vector3.one * 1.5f;
            this.t_silverMultiplier.text = "x" + MyStringUtil.ShowOnlyDecimals(rounded);
            this.t_difficulty.text = LocalizationUtility.GetLocalizedString("Other", this.GetDifficultyText(timerLerp));
            Color color = this.colorGradient.Evaluate(timerLerp);
            this.outlineGlowMat.SetColor("_Color", new Color(
                (1f - color.r) * 0.5f + color.r,
                (1f - color.g) * 0.5f + color.g,
                (1f - color.b) * 0.5f + color.b,
                (1f - color.a) * 0.5f + color.a));
            this.t_difficulty.color = new Color(
                (1f - color.r) * 0.5f + color.r,
                (1f - color.g) * 0.5f + color.g,
                (1f - color.b) * 0.5f + color.b,
                (1f - color.a) * 0.5f + color.a);
            this.progressBar.color = this.colorGradient.Evaluate(timerLerp);
        }
        this.lastMultiplier = rounded;
    }
}

public partial class FianlBossCinematic
{
    public sealed partial class _AnimateCinematic_d__14
    {
        bool IEnumerator.MoveNext()
        {
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    GameManager.Instance.cutscene = true;
                    UiManager.Instance.cinematicBars.InstaShow();
                    PlayerCamera.Instance.gameObject.SetActive(false);
                    this.__4__this.cameraCircling.gameObject.SetActive(true);
                    this.__2__current = new WaitForSeconds(1.5f);
                    this.__1__state = 1;
                    return true;
                case 1:
                    this.__1__state = -1;
                    this.__4__this.meteor.SetActive(true);
                    this.__2__current = new WaitForSeconds(4f);
                    this.__1__state = 2;
                    return true;
                case 2:
                {
                    this.__1__state = -1;
                    MapGenerationFinalBoss mapGeneration = this.__4__this.mapGeneration;
                    Quaternion rotation = Quaternion.LookRotation(-mapGeneration.spawnDirection);
                    GameObject portal = UnityEngine.Object.Instantiate<GameObject>(mapGeneration.spawnPortal, mapGeneration.spawnPosition, rotation);
                    portal.GetComponent<SpawnPlayerPortal>().StartPortal();
                    this.__4__this.target = portal.transform;
                    this.__2__current = new WaitForSeconds(1.5f);
                    this.__1__state = 3;
                    return true;
                }
                case 3:
                    this.__1__state = -1;
                    this.__4__this.cameraCircling.transform.parent.gameObject.SetActive(false);
                    PlayerCamera.Instance.gameObject.SetActive(true);
                    this.__4__this.target = null;
                    this.__4__this.cameraCirclingCamera.fieldOfView = 85f;
                    this.__4__this.cameraCircling.transform.localRotation = Quaternion.identity;
                    this.__4__this.finalFightController.SpawnBoss();
                    this.__2__current = new WaitForSeconds(1f);
                    this.__1__state = 4;
                    return true;
                case 4:
                    this.__1__state = -1;
                    MusicController.Instance.PlayStageMusic();
                    return false;
                default:
                    return false;
            }
        }
    }
}

public partial class FullMap
{
    public void InitFogTexture()
    {
        this.fullyRevealed = new bool[this.textureSize * this.textureSize];
        this.visitedCords = new bool[this.textureSize * this.textureSize];
        this.fogTexture = new Texture2D(this.textureSize, this.textureSize, TextureFormat.R8, false);
        this.fogTexture.filterMode = FilterMode.Bilinear;
        this.pixels = new Color32[this.textureSize * this.textureSize];
        for (int i = 0; i < this.pixels.Length; i++)
        {
            this.pixels[i] = new Color32(0, 0, 0, 255);
        }
        this.fogTexture.SetPixels32(this.pixels);
        this.fogTexture.Apply();
        this.mapMaterial.SetTexture("_FogTex", this.fogTexture);
    }

    public void RevealFog()
    {
        if (this.revealedIndices == null) throw new NullReferenceException();
        if (this.revealedIndices.Count <= 0) return;
        bool revealedAny = false;
        foreach (int index in this.revealedIndices)
        {
            int row = index / this.textureSize;
            int col = index % this.textureSize;
            float radius = this.revealRadius / this.worldSize * (float)this.textureSize;
            int radiusInt = (int)Math.Ceiling((double)radius);
            int radiusSq = radiusInt * radiusInt;
            for (int dy = -radiusInt; dy <= radiusInt; dy++)
            {
                int dySq = dy * dy;
                for (int dx = -radiusInt; dx <= radiusInt; dx++)
                {
                    int x = col + dy;
                    int y = row + dx;
                    if (x < 0 || y < 0 || x >= this.textureSize || y >= this.textureSize) continue;

                    int pixelIndex = y * this.textureSize + x;
                    if (pixelIndex >= this.fullyRevealed.Length) throw new IndexOutOfRangeException();
                    if (this.fullyRevealed[pixelIndex]) continue;
                    int distSq = dx * dx + dySq;
                    if (distSq > radiusSq) continue;

                    float dist = Mathf.Sqrt((float)distSq) / (float)radiusInt;
                    float t = Mathf.Clamp01(dist);
                    float eased = Easing.InPower(t, 5);
                    float alpha = 0.01f <= eased ? eased : 0f;
                    byte value = (byte)(int)((1f - alpha) * 255f);
                    if (value > this.pixels[pixelIndex].r)
                    {
                        this.pixels[pixelIndex] = new Color32(value, value, value, 255);
                        revealedAny = true;
                        if (value == 255) this.fullyRevealed[pixelIndex] = true;
                    }
                }
            }
        }
        this.revealedIndices.Clear();
        if (revealedAny)
        {
            this.fogTexture.SetPixels32(this.pixels);
            this.fogTexture.Apply();
        }
    }
}

public static partial class InteractablesStatus
{
    public static void PrintAll()
    {
        foreach (KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> pair in InteractablesStatus.interactablesByName)
        {
            Debug.Log(pair.Key + "- " + pair.Value.numTotal.ToString());
        }
    }
}
