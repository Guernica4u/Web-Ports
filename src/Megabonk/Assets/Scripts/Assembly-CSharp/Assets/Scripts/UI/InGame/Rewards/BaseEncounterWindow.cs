// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5429

using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.UI.InGame.Rewards
{

    public abstract partial class BaseEncounterWindow : MonoBehaviour
    {
        public abstract void Open(EEncounter encounterType);
        public abstract void OnClose();
        public abstract void ChooseOffer(int index);
        // RVA: 0x3321F0 VA: 0x1803321F0
        public BaseEncounterWindow() : base()
        {
            {} return;
        }
    }
}
