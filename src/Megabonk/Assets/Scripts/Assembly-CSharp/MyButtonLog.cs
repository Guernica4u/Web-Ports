// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5081

using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

public partial class MyButtonLog : MyButton
{
    public TextMeshProUGUI t_enemyName; // 0x58
    public EEnemy eEnemy; // 0x60
    public static Action<EEnemy> A_EnemySelected; // static @0x0
    public static Action A_ClaimedReward; // static @0x8
    public GameObject claimAlert; // 0x68
    public GameObject greenLoggedIcon; // 0x70
    public MaskableGraphic background; // 0x78
    public Color defaultColor; // 0x80
    public Color hoverColor; // 0x90
    // RVA: 0x574590 VA: 0x180574590 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            Action<EEnemy> action11 = MyButtonLog.A_EnemySelected;
            if (action11 != null)
            {
                action11.Invoke(this.eEnemy);
            }
            if (this.background == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = this.hoverColor;
            this.background.color = color1;
            this.isHovering = true;
            return;
        }
    }
    // RVA: 0x574620 VA: 0x180574620 Slot: 6
    public override void StopHover()
    {
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.defaultColor;
        this.background.color = color1;
        this.isHovering = false;
    }
    // RVA: 0x574400 VA: 0x180574400
    public void SetEnemy(EEnemy enemy, int enemyIndex)
    {
        int num1 = enemyIndex;
        this.eEnemy = enemy;
        RuntimeHelpers.RunClassConstructor(typeof(LogUtility).TypeHandle);
        bool flag1 = LogUtility.IsEntryUnlocked(enemy);
        string obj5;
        if (!flag1)
        {
            obj5 = "------";
        }
        else
        {
            Type type1 = typeof(EEnemy);
            string text1 = (enemy).ToString();
            string text2 = EnumUtility.EnumToReadable(text1);
            obj5 = text2;
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_enemyName;
        string text3 = num1.ToString("D3");
        string text4 = string.Concat(text3, " ", obj5);
        if (textMeshProUgui1 != null)
        {
            textMeshProUgui1.text = text4;
            GameObject gameObject1 = this.greenLoggedIcon;
            EEnemy eEnemy1 = this.eEnemy;
            bool flag2 = LogUtility.HasClaimedAllRewards(eEnemy1);
            if (gameObject1 != null)
            {
                gameObject1.SetActive(flag2);
                bool flag3 = LogUtility.HasUnclaimedReward(this.eEnemy);
                if (this.claimAlert == null)
                {
                    GameObject gameObject2 = this.claimAlert;
                }
                else
                {
                    int num3 = flag3 ? 1 : 0;
                    this.claimAlert.SetActive(((num3) != 0));
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x574200 VA: 0x180574200
    public void Claim()
    {
        unsafe
        {
            object obj11;
            EEnemy eEnemy1 = this.eEnemy;
            RuntimeHelpers.RunClassConstructor(typeof(LogUtility).TypeHandle);
            if (!(LogUtility.HasUnclaimedReward(eEnemy1)))
            {
                return;
            }
            if (this.claimAlert != null)
            {
                goto L_1805743de;
            }
            var obj4 = this.claimAlert;
            L_1805743dd:
            throw new NullReferenceException();
            L_1805743de:
            MenuParticles menuParticles1 = MenuParticles.Instance;
            Transform transform1 = this.claimAlert.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            if (menuParticles1 == null)
            {
                throw new NullReferenceException();
            }
            float real4 = vector31.z;
            float real5 = vector31.z;
            float real6 = vector31.y;
            float real7 = vector31.x;
            float real8 = vector31.x;
            float real9 = vector31.y;
            menuParticles1.CoinEffect(new Vector3 { x = real7, y = real6, z = real5 });
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.stats == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.stats.enemyLogs == null)
            {
                throw new NullReferenceException();
            }
            var obj12 = saveManager1.stats.enemyLogs[this.eEnemy];
            if (obj12 == null)
            {
                throw new NullReferenceException();
            }
            obj12.currentChallengeTier = obj12.currentChallengeTier + 1;
            EEnemy eEnemy2 = this.eEnemy;
            if (!(LogUtility.HasUnclaimedReward(eEnemy2)))
            {
                if (this.claimAlert == null)
                {
                    throw new NullReferenceException();
                }
                this.claimAlert.SetActive(false);
            }
            Action action1 = MyButtonLog.A_ClaimedReward;
            if (action1 == null)
            {
                return;
            }
            action1.Invoke();
            return;
        }
    }
    // RVA: 0x5743F0 VA: 0x1805743F0 Slot: 7
    public override void OnClick()
    {
        this.Claim(); return;
    }
    // RVA: 0x56B6E0 VA: 0x18056B6E0
    public MyButtonLog() : base()
    {
    }
}
