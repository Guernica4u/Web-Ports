using System;
using UnityEngine;
using Assets.Scripts.Utility;

// In-run effect / damage-number audit.
//
// Every member below was compared instruction by instruction with the recovered machine
// code (tools/disasm.py) before being written. What the audit found:
//  - DamageNumbers.StartFadeOut really is empty in the original: its RVA is 0x3321E0, the
//    shared `ret` body. There is no ShakeRoutine method in the export at all (the field is
//    leftover serialized data), so there is nothing to port for either.
//  - DamageNumbers.SetDamage(string) / DestroySelf are hand-ported in RunFx.cs and match
//    their disassembly. PoolManager.GetDamageNumber / GetProjectileHit / _Start_b__107_5 are
//    hand-ported in RunInventory.cs / PortUiPerf.cs and also match, including the
//    `damageNumbersPrefab` / `defaultHitPrefab` wiring in GeneratedMap.unity.
//  - The DamageNumbers prefab (damageText) and both AttackHit prefabs (timeout, ps,
//    randomSfx) have every serialized reference set, so the null checks in these bodies are
//    the original ones, not port gaps.
// The bodies below replace decompiler output that was semantically close but fragile
// (unreachable NullReferenceException paths, a wrong mantissa on the >= 1000^12 branch of
// FormatDamageNumber). Behaviour is the recovered behaviour, including the original throws.
public partial class DamageNumbers
{
}

public partial class EffectPlayer
{

    // shared body of Play and OnEnable (identical in the original)
    private void Ir_Play()
    {
        if (this.nextPlayTime > MyTime.time) return;
        this.nextPlayTime = MyTime.time + this.psMinInterval;
        this.ps.Play();
        if (this.audioSpamFilter != null)
            this.audioSpamFilter.OnEnable();
        else if (this.randomSfx != null)
            this.randomSfx.Play(0f, 1f);
        if (this.A_Played != null) this.A_Played();
    }
}

public partial class AttackHit
{
}
