using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4804

using System;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

public partial class AttackHit : MonoBehaviour
{
    public float timeout; // 0x20
    public RandomSfx randomSfx; // 0x28
    public ParticleSystem ps; // 0x30
    public ObjectPool<GameObject> pool; // 0x38
    public AudioClip enemyHitSfx; // 0x40
    public AudioClip wallHitSfx; // 0x48
    // RVA: 0x4DA9B0 VA: 0x1804DA9B0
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
    // RVA: 0x4DAB40 VA: 0x1804DAB40
    public void ReleaseToPool()
    {
        this.pool.Release(this.gameObject);
    }
    // RVA: 0x4DA930 VA: 0x1804DA930
    public void OnValidate()
    {
        RandomSfx randomSfx1 = (((Component)this)).GetComponent<RandomSfx>();
        this.randomSfx = randomSfx1;
        ParticleSystem particleSystem1 = (((Component)this)).GetComponent<ParticleSystem>();
        this.ps = particleSystem1;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AttackHit() : base()
    {
        {} return;
    }
}
