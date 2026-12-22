using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5810

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace RetroArsenal
{

    public partial class RetroProjectileScript : MonoBehaviour
    {
        public GameObject impactParticle; // 0x20
        public GameObject projectileParticle; // 0x28
        public GameObject muzzleParticle; // 0x30
        public GameObject[] trailParticles; // 0x38
        public float colliderRadius; // 0x40
        public float collideOffset; // 0x44
        [global::System.NonSerialized] public Rigidbody rb; // 0x48
        [global::System.NonSerialized] public Transform myTransform; // 0x50
        [global::System.NonSerialized] public SphereCollider sphereCollider; // 0x58
        [global::System.NonSerialized] public float destroyTimer; // 0x60
        [global::System.NonSerialized] public bool destroyed; // 0x64
        // RVA: 0x4BBA10 VA: 0x1804BBA10
        public void Start()
        {
            Transform transform2;
            Rigidbody rigidbody1 = this.GetComponent<Rigidbody>();
            this.rb = rigidbody1;
            Transform transform1 = this.transform;
            this.myTransform = transform1;
            SphereCollider sphereCollider1 = (((Component)this)).GetComponent<SphereCollider>();
            this.sphereCollider = sphereCollider1;
            if (this.myTransform == null)
            {
                transform2 = this.myTransform;
            }
            else
            {
                float real1;
                float real2;
                float real3;
                GameObject gameObject1 = this.projectileParticle;
                Vector3 vector31 = this.myTransform.position;
                if (this.myTransform == null)
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                    transform2 = this.myTransform;
                }
                else
                {
                    float real4 = vector31.z;
                    float real5 = vector31.y;
                    float real6 = vector31.x;
                    float real7 = vector31.x;
                    float real8 = vector31.y;
                    Quaternion quaternion1 = this.myTransform.rotation;
                    float real9 = quaternion1.w;
                    float real10 = quaternion1.z;
                    float real11 = quaternion1.y;
                    float real12 = quaternion1.x;
                    float real13 = quaternion1.x;
                    float real14 = quaternion1.y;
                    float real15 = quaternion1.z;
                    float real16 = quaternion1.w;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real7, y = real8, z = real4 }, new Quaternion { x = real13, y = real14, z = real15, w = real16 });
                    this.projectileParticle = gameObject2;
                    if (this.projectileParticle == null)
                    {
                        GameObject gameObject3 = this.projectileParticle;
                    }
                    else
                    {
                        Transform transform3 = this.projectileParticle.transform;
                        if (transform3 != null)
                        {
                            transform3.parent = this.myTransform;
                            if (!((bool)((UnityEngine.Object)(this.muzzleParticle))))
                            {
                                return;
                            }
                            if (this.myTransform == null)
                            {
                                transform2 = this.myTransform;
                            }
                            else
                            {
                                GameObject gameObject4 = this.muzzleParticle;
                                vector31 = this.myTransform.position;
                                if (this.myTransform == null)
                                {
                                    real1 = vector31.z;
                                    real2 = vector31.y;
                                    real3 = vector31.x;
                                    transform2 = this.myTransform;
                                }
                                else
                                {
                                    float real18 = vector31.z;
                                    float real19 = vector31.y;
                                    float real20 = vector31.x;
                                    float real21 = vector31.x;
                                    float real22 = vector31.y;
                                    quaternion1 = this.myTransform.rotation;
                                    float real23 = quaternion1.w;
                                    float real24 = quaternion1.z;
                                    float real25 = quaternion1.y;
                                    float real26 = quaternion1.x;
                                    float real27 = quaternion1.x;
                                    float real28 = quaternion1.y;
                                    float real29 = quaternion1.z;
                                    float real30 = quaternion1.w;
                                    GameObject gameObject5 = UnityEngine.Object.Instantiate<GameObject>(gameObject4, new Vector3 { x = real21, y = real22, z = real18 }, new Quaternion { x = real27, y = real28, z = real29, w = real30 });
                                    this.muzzleParticle = gameObject5;
                                    UnityEngine.Object.Destroy(this.muzzleParticle, 1.5f);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4BB100 VA: 0x1804BB100
        public void FixedUpdate()
        {
            if (this.destroyed) return;

            float radius = this.sphereCollider != null ? this.sphereCollider.radius : this.colliderRadius;
            Vector3 direction = this.rb.velocity;
            float magnitude = direction.magnitude;
            if (this.rb.useGravity)
            {
                direction += Physics.gravity * Time.deltaTime;
                magnitude = direction.magnitude;
            }

            RaycastHit hit;
            if (Physics.SphereCast(this.myTransform.position, radius, direction, out hit, magnitude * Time.deltaTime))
            {
                this.myTransform.position = hit.point + hit.normal * this.collideOffset;
                GameObject impact = UnityEngine.Object.Instantiate<GameObject>(
                    this.impactParticle, this.myTransform.position, Quaternion.FromToRotation(Vector3.up, hit.normal));
                if (hit.transform.tag == "Target")
                {
                    RetroTarget target = hit.transform.GetComponent<RetroTarget>();
                    if (target != null) target.OnHit();
                }

                for (int i = 0; i < this.trailParticles.Length; i++)
                {
                    GameObject trail = this.trailParticles[i];
                    Transform trailTransform = this.myTransform.Find(this.projectileParticle.name + "/" + trail.name);
                    trailTransform.gameObject.transform.parent = null;
                    UnityEngine.Object.Destroy(trailTransform.gameObject, 3f);
                }
                UnityEngine.Object.Destroy(this.projectileParticle, 3f);
                UnityEngine.Object.Destroy(impact, 5f);
                this.DestroyMissile();
            }
            else
            {
                this.destroyTimer += Time.deltaTime;
                if (this.destroyTimer >= 5f) this.DestroyMissile();
            }

            this.RotateTowardsDirection();
        }
        // RVA: 0x4BAE50 VA: 0x1804BAE50
        public void DestroyMissile()
        {
            this.destroyed = true;
            for (int i = 0; i < this.trailParticles.Length; i++)
            {
                GameObject trail = this.trailParticles[i];
                Transform trailTransform = this.myTransform.Find(this.projectileParticle.name + "/" + trail.name);
                trailTransform.gameObject.transform.parent = null;
                UnityEngine.Object.Destroy(trailTransform.gameObject, 3f);
            }
            UnityEngine.Object.Destroy(this.projectileParticle, 3f);
            UnityEngine.Object.Destroy(this.gameObject);

            ParticleSystem[] particleSystems = this.GetComponentsInChildren<ParticleSystem>();
            for (int i = 1; i < particleSystems.Length; i++)
            {
                if (particleSystems[i].gameObject.name.Contains("Trail"))
                {
                    particleSystems[i].transform.SetParent(null);
                    UnityEngine.Object.Destroy(particleSystems[i].gameObject, 2f);
                }
            }
        }
        // RVA: 0x4BB7A0 VA: 0x1804BB7A0
        public void RotateTowardsDirection()
        {
            object obj11;
            if (this.rb == null)
            {
                obj11 = this.rb;
            }
            else
            {
                float real11;
                float real12;
                Vector3 vector31 = this.rb.velocity;
                Vector3 vector32 = Vector3.zero;
                float real1 = (vector31.z - Vector3.zero.z) * (vector31.z - Vector3.zero.z);
                float real2 = (vector31.x - vector32.x) * (vector31.x - vector32.x);
                bool flag1 = (9.9999994e-11f > (vector31.y - Vector3.zero.y) * (vector31.y - Vector3.zero.y) + real2 + real1) == true;
                float real3 = (vector31.y - Vector3.zero.y) * (vector31.y - Vector3.zero.y) + real2 + (vector31.z - Vector3.zero.z) * (vector31.z - Vector3.zero.z);
                if (flag1)
                {
                    float real4 = Vector3.zero.y;
                    float real5 = Vector3.zero.x;
                    float real6 = vector31.y;
                    float real7 = vector31.x;
                    float real8 = vector31.z;
                    var obj16 = vector31.z;
                    return;
                }
                if (this.rb == null)
                {
                    float real9 = Vector3.zero.y;
                    float real10 = Vector3.zero.x;
                    real11 = vector31.y;
                    real12 = vector31.x;
                    float real13 = vector31.z;
                    float real14 = vector31.z;
                    obj11 = this.rb;
                }
                else
                {
                    float real15 = Vector3.zero.y;
                    float real16 = Vector3.zero.x;
                    float real17 = vector31.y;
                    float real18 = vector31.x;
                    float real19 = vector31.z;
                    float real20 = (vector31.x - vector32.x) * (vector31.x - vector32.x);
                    float real21 = vector31.y;
                    float real22 = vector31.x;
                    Vector3 vector33 = Vector3.zero;
                    Vector3 vector34 = this.rb.velocity;
                    float real23 = vector34.z;
                    float real24 = vector34.x;
                    float real25 = vector34.y;
                    float real26 = vector34.z;
                    float real27 = vector34.x;
                    float real28 = vector34.y;
                    Vector3 vector35 = new Vector3 { x = real24, y = real25, z = real26 };
                    vector34 = vector35.normalized;
                    float real29 = vector34.z;
                    Vector3 vector36 = Vector3.up;
                    float real30 = vector36.z;
                    float real31 = vector34.z;
                    float real32 = vector34.x;
                    float real33 = vector34.y;
                    float real34 = vector34.x;
                    float real35 = vector34.y;
                    float real36 = Vector3.up.x;
                    float real37 = Vector3.up.y;
                    Vector3 vector37 = Vector3.up;
                    Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real34, y = real35, z = real31 }, new Vector3 { x = real36, y = real37, z = real30 });
                    if (this.myTransform == null)
                    {
                        float real38 = quaternion1.w;
                        float real39 = quaternion1.z;
                        float real40 = quaternion1.y;
                        float real41 = quaternion1.x;
                        obj11 = this.myTransform;
                    }
                    else
                    {
                        float real42 = quaternion1.w;
                        float real43 = quaternion1.z;
                        float real44 = quaternion1.y;
                        float real45 = quaternion1.x;
                        float real46 = quaternion1.x;
                        float real47 = quaternion1.y;
                        float real48 = quaternion1.z;
                        float real49 = quaternion1.w;
                        vector34 = this.myTransform.forward;
                        if (this.rb == null)
                        {
                            float real50 = vector34.z;
                            real11 = vector34.y;
                            real12 = vector34.x;
                            obj11 = this.rb;
                        }
                        else
                        {
                            float real51 = vector34.z;
                            float real52 = vector34.y;
                            float real53 = vector34.x;
                            float real54 = vector34.x;
                            float real55 = vector34.y;
                            vector34 = this.rb.velocity;
                            real23 = vector34.z;
                            float real56 = vector34.x;
                            float real57 = vector34.y;
                            float real58 = vector34.z;
                            float real59 = vector34.x;
                            float real60 = vector34.y;
                            Vector3 vector38 = new Vector3 { x = real56, y = real57, z = real58 };
                            vector31 = vector38.normalized;
                            real29 = vector31.z;
                            float real61 = vector31.x;
                            float real62 = vector31.y;
                            float real63 = vector31.z;
                            float real64 = vector31.x;
                            float real65 = vector31.y;
                            float real66 = Vector3.Angle(new Vector3 { x = real54, y = real55, z = real51 }, new Vector3 { x = real61, y = real62, z = real63 });
                            float real67 = Time.deltaTime;
                            if (this.myTransform == null)
                            {
                                obj11 = this.myTransform;
                            }
                            else
                            {
                                Transform transform1 = this.myTransform;
                                quaternion1 = transform1.rotation;
                                float real68 = quaternion1.x;
                                float real69 = quaternion1.y;
                                float real70 = quaternion1.z;
                                float real71 = quaternion1.w;
                                float real72 = quaternion1.x;
                                float real73 = quaternion1.y;
                                float real74 = quaternion1.z;
                                float real75 = quaternion1.w;
                                quaternion1 = Quaternion.Slerp(new Quaternion { x = real68, y = real69, z = real70, w = real71 }, new Quaternion { x = real46, y = real47, z = real48, w = real49 }, real67 * real66);
                                float real76 = quaternion1.x;
                                float real77 = quaternion1.y;
                                float real78 = quaternion1.z;
                                float real79 = quaternion1.w;
                                float real80 = quaternion1.x;
                                float real81 = quaternion1.y;
                                float real82 = quaternion1.z;
                                float real83 = quaternion1.w;
                                transform1.rotation = new Quaternion { x = real76, y = real77, z = real78, w = real79 };
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4BBC60 VA: 0x1804BBC60
        public RetroProjectileScript() : base()
        {
            this.colliderRadius = 1.0f;
            this.collideOffset = 0.15f;
            {} return;
        }
    }
}
