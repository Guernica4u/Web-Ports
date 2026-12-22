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
    public void Update()
    {
        if (!this.started) return;

        this.transform.position += this.moveDir * Time.deltaTime * this.speed;
        this.speed = Mathf.Lerp(this.speed, 0.02f, Mathf.Clamp01(Time.deltaTime * 6f));
        this.transform.localScale = Vector3.Lerp(this.transform.localScale, this.desiredScale * this.defaultScale, Mathf.Clamp01(Time.deltaTime * 10f));
        this.desiredScale = Mathf.Lerp(this.desiredScale, 1f, Mathf.Clamp01(Time.deltaTime * 4f));
    }

    public static string FormatDamageNumber(float number, string decimalFormat = "0.0")
    {
        DamageNumbers.sb.Clear();
        if (number < 10000f)
        {
            DamageNumbers.sb.Append(number.ToString("N0"));
        }
        else
        {
            int suffix = 0;
            float value = number;
            while (suffix < DamageNumbers.suffixes.Length - 1 && value >= 1000f)
            {
                value /= 1000f;
                suffix++;
            }
            // the original compares against (double)0.001f, not 0.001d
            string format = Math.Abs((double)value - Math.Round((double)value)) < 0.001f ? "0" : decimalFormat;
            DamageNumbers.sb.Append(value.ToString(format));
            DamageNumbers.sb.Append(DamageNumbers.suffixes[suffix]);
        }
        return DamageNumbers.sb.ToString();
    }
}

public partial class EffectPlayer
{
    public void OnEnable()
    {
        if (!this.playOnEnable) return;
        this.Ir_Play();
    }

    public void Play()
    {
        this.Ir_Play();
    }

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
    public void Play(bool hitEnemy, bool useSfx)
    {
        this.gameObject.SetActive(true);
        if (this.timeout <= 0f) throw new Exception("Need a timeout on projectile hit effect");
        if (useSfx && this.randomSfx.s.enabled)
        {
            this.randomSfx.sounds[0] = hitEnemy ? this.enemyHitSfx : this.wallHitSfx;
            this.randomSfx.Play(0f, 1f);
        }
        this.ps.Play();
        this.Invoke("ReleaseToPool", this.timeout);
    }

    public void ReleaseToPool()
    {
        this.pool.Release(this.gameObject);
    }
}
