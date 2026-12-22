// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5729

using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using System;

namespace Assets.Scripts.Game.Spawning.New
{

    public partial class EnemyCard
    {
        [global::System.NonSerialized] public float costInfluenceOnWeight; // 0x10
        public EnemyData enemy; // 0x18
        public bool isElite; // 0x20
        public float cost; // 0x24
        public float weight; // 0x28
        // RVA: 0x470C90 VA: 0x180470C90
        public EnemyCard(EnemyData enemy, bool isElite) : base()
        {
            this.costInfluenceOnWeight = 0.6f;
            this.cost = 1.0f;
            this.weight = 1.0f;
            this.isElite = isElite;
            this.enemy = enemy;
            this.RefreshWeightAndCost(); return;
        }
        // RVA: 0x470B20 VA: 0x180470B20
        public void RefreshWeightAndCost()
        {
            object obj1;
            if (this.enemy == null)
            {
                obj1 = this.enemy;
            }
            else
            {
                this.cost = this.enemy.creditCost;
                if (this.enemy == null)
                {
                    obj1 = this.enemy.creditCost;
                }
                else
                {
                    bool flag1 = this.isElite;
                    this.weight = 1.0f;
                    if (!flag1)
                    {
                        var obj2 = this.enemy.creditCost;
                    }
                    else
                    {
                        bool flag2 = PlayerStats.HasStats();
                        float real1;
                        if (!flag2)
                        {
                            real1 = 1.0f;
                        }
                        else
                        {
                            float real2 = PlayerStats.GetStat(EStat.EliteSpawnIncrease);
                            real1 = real2;
                        }
                        float real3 = this.cost + this.cost;
                        this.cost = real3;
                        float real4 = real1 * 0.04f * this.weight;
                        this.weight = real4;
                    }
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x470BA0 VA: 0x180470BA0
        public string ToString()
        {
            if (this.enemy == null)
            {
                throw new NullReferenceException();
            }
            string text1 = this.enemy.ToString();
            string text2 = EnumUtility.EnumToReadable(text1);
            bool flag1 = this.isElite;
            string obj7;
            if (!flag1)
            {
                obj7 = text2;
            }
            else
            {
                string text3 = string.Concat("Elite ", text2);
                obj7 = text3;
            }
            float real1 = this.cost;
            object obj9 = (object)(real1);
            float real2 = this.weight;
            object obj10 = (object)(real2);
            string text4 = string.Format("{0} |Cost: {1} | Weight: {2}", obj7, obj9, obj10);
            return text4;
        }
    }
}
