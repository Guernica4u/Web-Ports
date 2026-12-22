// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5721

using Assets.Scripts.Utility;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives
{

    public abstract partial class ActiveAbility
    {
        [global::System.NonSerialized] public float readyAtTime; // 0x10
        // RVA: 0x46C360 VA: 0x18046C360
        public void Use()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            bool flag1 = (real1 >= this.readyAtTime) == false;
            if ((real1 >= this.readyAtTime) != false)
            {
                float real2 = MyTime.time;
                float real3 = this.GetCooldown();
                this.readyAtTime = real3 + real2;
                this.UseImplementation();
            }
        }
        public abstract void Tick();
        // RVA: 0x46C300 VA: 0x18046C300
        public bool IsReady()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return (MyTime.time >= this.readyAtTime) == true;
        }
        public abstract void Init();
        public abstract void Cleanup();
        public abstract void UseImplementation();
        public abstract float GetCooldown();
        // RVA: 0x34A570 VA: 0x18034A570
        public ActiveAbility() : base()
        {
        }
    }
}
