using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4993

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class TargetOfInterestPrefab : MonoBehaviour
{
    public TextMeshProUGUI t_name; // 0x20
    public TextMeshProUGUI t_hp; // 0x28
    public TextMeshProUGUI t_armor; // 0x30
    public RawImage hpBar; // 0x38
    public RawImage bloodmark; // 0x40
    public RawImage poison; // 0x48
    public CanvasGroup canvasGroup; // 0x50
    public Color defaultColor; // 0x58
    public Color invulnerableColor; // 0x68
    [global::System.NonSerialized] public Enemy enemy; // 0x78
    [global::System.NonSerialized] public float fadeTimer; // 0x80
    [global::System.NonSerialized] public float fadeTime; // 0x84
    [global::System.NonSerialized] public float debuffLerpSpeed; // 0x88
    [global::System.NonSerialized] public float bloodmarkRatio; // 0x8c
    [global::System.NonSerialized] public float poisonRatio; // 0x90
    [global::System.NonSerialized] public float poisonTargetRatio; // 0x94
    [global::System.NonSerialized] public float bloodmarkTargetRatio; // 0x98
    // RVA: 0x542C90 VA: 0x180542C90
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnDamage);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
        Action<Enemy> action11 = Enemy.A_HealthChange;
        Action<Enemy> action12 = new Action<Enemy>(this.OnHealthChange);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<Enemy> action13 = delegate2 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_HealthChange = action13;
            Action<Enemy> action14 = delegate2 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_HealthChange = null;
        }
        Action<Enemy, int, int> action31 = Enemy.A_ArmorChanged;
        Action<Enemy, int, int> action32 = new Action<Enemy, int, int>(this.OnArmorChange);
        Delegate delegate3 = Delegate.Combine(action31, action32);
        if (delegate3 != null)
        {
            Action<Enemy, int, int> action33 = delegate3 as Action<Enemy, int, int>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_ArmorChanged = action33;
            Action<Enemy, int, int> action34 = delegate3 as Action<Enemy, int, int>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_ArmorChanged = null;
        }
        Action<Enemy, bool> action25 = Enemy.A_InvulnerableChanged;
        Action<Enemy, bool> action26 = new Action<Enemy, bool>(this.OnInvulnerableChanged);
        Delegate delegate4 = Delegate.Combine(action25, action26);
        if (delegate4 != null)
        {
            Action<Enemy, bool> action27 = delegate4 as Action<Enemy, bool>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_InvulnerableChanged = action27;
            Action<Enemy, bool> action28 = delegate4 as Action<Enemy, bool>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_InvulnerableChanged = null;
        }
    }
    // RVA: 0x5432A0 VA: 0x1805432A0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnDamage);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
        Action<Enemy> action11 = Enemy.A_HealthChange;
        Action<Enemy> action12 = new Action<Enemy>(this.OnHealthChange);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<Enemy> action13 = delegate2 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_HealthChange = action13;
            Action<Enemy> action14 = delegate2 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_HealthChange = null;
        }
        Action<Enemy, int, int> action31 = Enemy.A_ArmorChanged;
        Action<Enemy, int, int> action32 = new Action<Enemy, int, int>(this.OnArmorChange);
        Delegate delegate3 = Delegate.Remove(action31, action32);
        if (delegate3 != null)
        {
            Action<Enemy, int, int> action33 = delegate3 as Action<Enemy, int, int>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_ArmorChanged = action33;
            Action<Enemy, int, int> action34 = delegate3 as Action<Enemy, int, int>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_ArmorChanged = null;
        }
        Action<Enemy, bool> action25 = Enemy.A_InvulnerableChanged;
        Action<Enemy, bool> action26 = new Action<Enemy, bool>(this.OnInvulnerableChanged);
        Delegate delegate4 = Delegate.Remove(action25, action26);
        if (delegate4 != null)
        {
            Action<Enemy, bool> action27 = delegate4 as Action<Enemy, bool>;
            if (action27 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_InvulnerableChanged = action27;
            Action<Enemy, bool> action28 = delegate4 as Action<Enemy, bool>;
            if (action28 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_InvulnerableChanged = null;
        }
    }
    // RVA: 0x5437E0 VA: 0x1805437E0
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
    // RVA: 0x544240 VA: 0x180544240
    public void Update()
    {
        this.UpdateDebuffs();
        if ((this.fadeTimer >= 1.0f) == true)
        {
            return;
        }
        float real1 = this.fadeTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real2 = MyTime.deltaTime / this.fadeTime + real1;
        this.fadeTimer = real2;
        float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
        if (this.canvasGroup == null)
        {
            throw new NullReferenceException();
        }
        this.canvasGroup.alpha = real3; return;
    }
    // RVA: 0x544060 VA: 0x180544060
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
    // RVA: 0x543BD0 VA: 0x180543BD0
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
    // RVA: 0x543220 VA: 0x180543220
    public void OnDamage(Enemy enemy, DamageContainer dc)
    {
        Enemy enemy1 = this.enemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 == enemy)
        {
            this.UpdateHp();
        }
    }
    // RVA: 0x543740 VA: 0x180543740
    public void OnInvulnerableChanged(Enemy enemy, bool invulnerable)
    {
        Enemy enemy1 = this.enemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 != enemy)
        {
            return;
        }
        Color color1 = !(invulnerable) ? this.defaultColor : this.invulnerableColor;
        if (this.hpBar == null)
        {
            throw new NullReferenceException();
        }
        this.hpBar.color = color1;
    }
    // RVA: 0x5436C0 VA: 0x1805436C0
    public void OnHealthChange(Enemy enemy)
    {
        Enemy enemy1 = this.enemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy != enemy1))
        {
            this.UpdateHp();
        }
    }
    // RVA: 0x5430B0 VA: 0x1805430B0
    public void OnArmorChange(Enemy enemy, int current, int max)
    {
        TextMeshProUGUI textMeshProUgui1;
        Enemy enemy1 = this.enemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 != enemy)
        {
            return;
        }
        if (this.t_armor == null)
        {
            textMeshProUgui1 = this.t_armor;
        }
        else
        {
            GameObject gameObject1 = this.t_armor.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                if (this.t_armor == null)
                {
                    textMeshProUgui1 = this.t_armor;
                }
                else
                {
                    this.t_armor.text = string.Empty;
                    if (max <= 0)
                    {
                        return;
                    }
                    int num1 = 0;
                    while (true)
                    {
                        object obj4;
                        string text2;
                        TextMeshProUGUI textMeshProUgui3;
                        string text3;
                        if (num1 < current)
                        {
                            if (this.t_armor == null)
                            {
                                obj4 = this.t_armor;
                                break;
                            }
                            TextMeshProUGUI textMeshProUgui2 = this.t_armor;
                            string text1 = this.t_armor.text;
                            text2 = text1;
                            textMeshProUgui3 = textMeshProUgui2;
                            text3 = "<sprite name=Shield>";
                        }
                        else
                        {
                            if (this.t_armor == null)
                            {
                                obj4 = this.t_armor;
                                break;
                            }
                            TextMeshProUGUI textMeshProUgui4 = this.t_armor;
                            string text4 = this.t_armor.text;
                            text2 = text4;
                            textMeshProUgui3 = textMeshProUgui4;
                            text3 = "<sprite name=ShieldBroken>";
                        }
                        string text5 = string.Concat(text2, text3);
                        textMeshProUgui3.text = text5;
                        if (!(num1 + 1 < max))
                        {
                            return;
                        }
                        num1 += 1;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x544310 VA: 0x180544310
    public TargetOfInterestPrefab() : base()
    {
        this.fadeTime = 0.5f;
        this.debuffLerpSpeed = 5.0f;
        {} return;
    }
}
