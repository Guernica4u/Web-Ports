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
        object obj10;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_1804daae0;
        }
        L_1804daadf:
        throw new NullReferenceException();
        L_1804daae0:
        gameObject1.SetActive(true);
        if ((0f >= this.timeout) == true)
        {
            Exception exception1 = new Exception("Need a timeout on projectile hit effect");
            throw exception1;
        }
        if (useSfx)
        {
            object obj9;
            if (this.randomSfx == null)
            {
                throw new NullReferenceException();
            }
            if (this.randomSfx.s == null)
            {
                throw new NullReferenceException();
            }
            if (this.randomSfx.s.enabled)
            {
                AudioClip audioClip1;
                if (this.randomSfx == null)
                {
                    throw new NullReferenceException();
                }
                if (hitEnemy)
                {
                    if (this.randomSfx.sounds == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(this.randomSfx.sounds.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    audioClip1 = this.enemyHitSfx;
                }
                else
                {
                    if (this.randomSfx.sounds == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(this.randomSfx.sounds.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    audioClip1 = this.wallHitSfx;
                }
                this.randomSfx.sounds[0x0] = audioClip1;
                if (this.randomSfx == null)
                {
                    throw new NullReferenceException();
                }
                this.randomSfx.Play(0f, 1.0f);
            }
        }
        if (this.ps == null)
        {
            throw new NullReferenceException();
        }
        this.ps.Play();
        this.Invoke("ReleaseToPool", this.timeout); return;
    }
    // RVA: 0x4DAB40 VA: 0x1804DAB40
    public void ReleaseToPool()
    {
        ObjectPool<GameObject> objectPool11 = this.pool;
        GameObject gameObject1 = this.gameObject;
        if (objectPool11 == null)
        {
            throw new NullReferenceException();
        }
        objectPool11.Release(gameObject1); return;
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
