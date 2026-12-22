// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5581

using Assets.Scripts.Menu.Shop;
using System;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    [Serializable]
    public partial class StatModifier
    {
        public EStat stat; // 0x10
        public EStatModifyType modifyType; // 0x14
        public float modification; // 0x18
        // RVA: 0x3C7470 VA: 0x1803C7470
        public float GetModificationAtAmount(int amount)
        {
            return this.modification;
        }
        // RVA: 0x44D610 VA: 0x18044D610
        public float GetModificationTotal(int amount)
        {
            int num1;
            float real1;
            if ((amount + 0x1) <= 1)
            {
                return 0f;
            }
            if (((amount + 0x1) - 0x1) < 8)
            {
                num1 = 1;
                real1 = 0f;
            }
            else
            {
                float real3;
                int num2 = 1;
                float real2 = 0f;
                while (true)
                {
                    real3 = this.modification + real2 + this.modification + this.modification + this.modification + this.modification + this.modification + this.modification + this.modification;
                    if (!(num2 + 8 < ((amount + 0x1) - 0x7)))
                    {
                        break;
                    }
                    num2 += 8;
                    float real4 = this.modification + real2;
                    real2 = real3;
                }
                if (num2 + 8 < (amount + 0x1))
                {
                    num1 = num2 + 8;
                    float real5 = this.modification + real2;
                    real1 = real3;
                }
                else
                {
                    float real6 = this.modification + real2 + this.modification + this.modification + this.modification + this.modification + this.modification + this.modification + this.modification;
                    return real6;
                }
            }
            while (num1 + 1 < (amount + 0x1))
            {
                num1 = num1 + 1;
                real1 = real1 + this.modification;
            }
            return real1 + this.modification;
        }
        // RVA: 0x44D690 VA: 0x18044D690 Slot: 3
        public override string ToString()
        {
            EStat eStat1 = this.stat;
            object obj2 = (object)(eStat1);
            float real1 = this.modification;
            object obj3 = (object)(real1);
            EStatModifyType eStatModifyType1 = this.modifyType;
            object obj5 = (object)(eStatModifyType1);
            string text1 = string.Format("{0}: {1} ({2})\n", obj2, obj3, obj5);
            return text1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public StatModifier() : base()
        {
        }
    }
}
