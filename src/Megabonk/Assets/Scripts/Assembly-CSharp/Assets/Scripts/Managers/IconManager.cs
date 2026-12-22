// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5537

using Assets.Scripts.Game.Combat.EnemyDebuffs;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Managers
{

    public partial class IconManager : MonoBehaviour
    {
        public Texture poisonIcon; // 0x20
        public Texture burnIcon; // 0x28
        public Texture thornsIcon; // 0x30
        public Texture echoIcon; // 0x38
        public Texture bloodmarkIcon; // 0x40
        public Texture zapIcon; // 0x48
        public Texture shadowStepIcon; // 0x50
        public Texture bullseyeIcon; // 0x58
        public Texture questionMark; // 0x60
        public Texture[] rankIcons; // 0x68
        public Texture rankFrameIcon; // 0x70
        public static IconManager Instance; // static @0x0
        // RVA: 0x41FB40 VA: 0x18041FB40
        public void Awake()
        {
            IconManager iconManager1 = IconManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(Object).TypeHandle);
            if (iconManager1 != null)
            {
                GameObject gameObject1 = this.gameObject;
                Object.Destroy(gameObject1); return;
            }
            else
            {
                IconManager.Instance = this;
                return;
            }
        }
        // RVA: 0x41FC20 VA: 0x18041FC20
        public Texture GetDebuffIcon(EDebuff debuff)
        {
            if (unchecked((int)(debuff)) <= 4)
            {
                if (debuff != EDebuff.Poison)
                {
                    if (debuff != EDebuff.Burn)
                    {
                        return null;
                    }
                    return this.burnIcon;
                }
                return this.poisonIcon;
            }
            if (debuff != EDebuff.Echo)
            {
                if (debuff != EDebuff.Bloodmark)
                {
                    return null;
                }
                return this.bloodmarkIcon;
            }
            return this.echoIcon;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public IconManager() : base()
        {
            {} return;
        }
    }
}
