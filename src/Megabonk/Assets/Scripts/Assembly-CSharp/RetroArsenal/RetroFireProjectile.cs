
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5806

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using static __SharedBodyStubs;

namespace RetroArsenal
{

    public partial class RetroFireProjectile : MonoBehaviour
    {
        public GameObject[] projectiles; // 0x20
        public Text missileNameText; // 0x28
        public Toggle fullAutoButton; // 0x30
        public Slider speedSlider; // 0x38
        public bool cleanUpMissileName; // 0x40
        public Transform spawnPosition; // 0x48
        public int currentProjectile; // 0x50
        public float speed; // 0x54
        public float spawnOffset; // 0x58
        public float fireRate; // 0x5c
        public bool isFullAuto; // 0x60
        public GameObject gunPrefab; // 0x68
        public float gunOffset; // 0x70
        [global::System.NonSerialized] public bool canShoot; // 0x74
        [global::System.NonSerialized] public GameObject instantiatedGun; // 0x78
        // RVA: 0x4B9240 VA: 0x1804B9240
        public void Start()
        {
            object obj12;
            GameObject gameObject1 = this.gunPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameObject1 != null)
            {
                goto L_1804b955f;
            }
            L_1804b945f:
            Slider slider1 = this.speedSlider;
            if (slider1 != null)
            {
                goto L_1804b9561;
            }
            L_1804b94ea:
            GameObject gameObject2 = GameObject.Find("ToggleAuto");
            if (!(gameObject2 != null))
            {
                goto L_1804b9563;
            }
            if (gameObject2 != null)
            {
                goto L_1804b9564;
            }
            L_1804b955e:
            throw new NullReferenceException();
            L_1804b9564:
            Toggle toggle1 = gameObject2.GetComponent<Toggle>();
            this.fullAutoButton = toggle1;
            L_1804b9563:
            this.UpdateDisplayName(); return;
            goto L_1804b9562;
            L_1804b9561:
            if (this.speedSlider == null)
            {
                throw new NullReferenceException();
            }
            Slider.SliderEvent sliderEvent1 = this.speedSlider.onValueChanged;
            UnityAction<float> unityAction11 = new UnityAction<float>(this.OnSpeedSliderChanged);
            if (sliderEvent1 == null)
            {
                throw new NullReferenceException();
            }
            sliderEvent1.AddListener(unityAction11);
            if (this.speedSlider == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.speedSlider.value;
            this.speed = real1;
            goto L_1804b94ea;
            L_1804b9562:
            goto L_1804b9560;
            L_1804b955f:
            GameObject gameObject3 = this.gunPrefab;
            float real2 = Vector3.zero.z;
            Quaternion quaternion1 = Quaternion.identity;
            Vector3 vector31 = Vector3.zero;
            float real3 = real2;
            float real4 = vector31.x;
            float real5 = vector31.y;
            GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, new Vector3 { x = real4, y = real5, z = real2 }, quaternion1);
            this.instantiatedGun = gameObject4;
            if (this.instantiatedGun == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = this.instantiatedGun.transform;
            Transform transform2 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            global::WebPort.Raw.SetParent(transform1, transform2);
            if (this.instantiatedGun == null)
            {
                throw new NullReferenceException();
            }
            Transform transform3 = this.instantiatedGun.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = Vector3.zero;
            real3 = vector32.z;
            float real6 = Vector3.zero.x;
            float real7 = Vector3.zero.y;
            Vector3 vector33 = Vector3.zero;
            transform3.localPosition = new Vector3 { x = real6, y = real7, z = real3 };
            goto L_1804b945f;
            L_1804b9560: ;
        }
        // RVA: 0x4B9BA0 VA: 0x1804B9BA0
        public void Update()
        {
            object obj8;
            Toggle toggle1 = this.fullAutoButton;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(toggle1 != null))
            {
                GameObject gameObject1 = this.instantiatedGun;
                if (gameObject1 != null)
                {
                    this.UpdateGunPositionAndRotation();
                }
                Slider slider1 = this.speedSlider;
                if (!(slider1 != null))
                {
                    return;
                }
                if (this.speedSlider == null)
                {
                    obj8 = this.speedSlider;
                }
                else
                {
                    Slider.SliderEvent sliderEvent1 = this.speedSlider.onValueChanged;
                    UnityAction<float> unityAction11 = new UnityAction<float>(this.OnSpeedSliderChanged);
                    if (sliderEvent1 != null)
                    {
                        sliderEvent1.AddListener(unityAction11);
                        if (this.speedSlider == null)
                        {
                            Slider slider2 = this.speedSlider;
                        }
                        else
                        {
                            float real1 = this.speedSlider.value;
                            this.speed = real1;
                            return;
                        }
                    }
                }
            }
            else if (this.fullAutoButton == null)
            {
                obj8 = this.fullAutoButton;
            }
            else
            {
                bool flag4 = this.fullAutoButton.isOn;
                this.isFullAuto = flag4;
                var obj12 = this.instantiatedGun;
                if (obj12 != null)
                {
                    this.UpdateGunPositionAndRotation();
                }
                var obj13 = this.speedSlider;
                if (!(obj13 != null))
                {
                    return;
                }
                if (this.speedSlider == null)
                {
                    obj8 = this.speedSlider;
                }
                else
                {
                    Slider.SliderEvent sliderEvent2 = this.speedSlider.onValueChanged;
                    var obj15 = new UnityAction<float>(this.OnSpeedSliderChanged);
                    if (sliderEvent2 != null)
                    {
                        sliderEvent2.AddListener(obj15);
                        if (this.speedSlider == null)
                        {
                            Slider slider3 = this.speedSlider;
                        }
                        else
                        {
                            float real2 = this.speedSlider.value;
                            this.speed = real2;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B91D0 VA: 0x1804B91D0
        public IEnumerator Shoot()
        {
            RetroFireProjectile._Shoot_d__17 obj3 = (global::RetroArsenal.RetroFireProjectile._Shoot_d__17)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::RetroArsenal.RetroFireProjectile._Shoot_d__17));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4B8E00 VA: 0x1804B8E00
        public void ShootProjectile()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Vector3 direction;
            if (Physics.Raycast(ray, out hit, 100f))
                direction = hit.point - this.spawnPosition.position;
            else
                direction = ray.direction;
            direction = direction.normalized;

            Vector3 position = this.spawnPosition.position + direction * this.spawnOffset;
            GameObject projectile = UnityEngine.Object.Instantiate<GameObject>(
                this.projectiles[this.currentProjectile], position, Quaternion.identity);
            projectile.transform.LookAt(position + direction * 10f);
            Rigidbody body = projectile.GetComponent<Rigidbody>();
            body.AddForce(direction * this.speed);
        }
        // RVA: 0x4B9740 VA: 0x1804B9740
        public void UpdateGunPositionAndRotation()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Vector3 target;
            if (Physics.Raycast(ray, out hit))
                target = hit.point;
            else
                target = ray.origin + ray.direction * 100f;

            Vector3 direction = (target - this.transform.position).normalized;
            Quaternion rotation = Quaternion.Euler(
                -Mathf.Asin(direction.y) * Mathf.Rad2Deg,
                Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg,
                0f);

            if (this.instantiatedGun != null)
            {
                this.instantiatedGun.transform.rotation = Quaternion.Slerp(
                    this.instantiatedGun.transform.rotation, rotation, Time.deltaTime * 10f);
                this.instantiatedGun.transform.position =
                    this.spawnPosition.position - this.instantiatedGun.transform.forward * this.gunOffset;
            }
        }
        // RVA: 0x4B9D40 VA: 0x1804B9D40
        public void nextEffect()
        {
            if (this.projectiles == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.projectiles.Length;
            if (this.currentProjectile < num1 - 1)
            {
                this.currentProjectile += 1;
                this.UpdateDisplayName(); return;
            }
            else
            {
                this.currentProjectile = 0;
                this.UpdateDisplayName(); return;
            }
        }
        // RVA: 0x4B9D80 VA: 0x1804B9D80
        public void previousEffect()
        {
            if (this.currentProjectile > 0)
            {
                this.currentProjectile -= 1;
                this.UpdateDisplayName(); return;
            }
            else
            {
                if (this.projectiles == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = this.projectiles.Length;
                this.currentProjectile = num1 - 1;
                this.UpdateDisplayName(); return;
            }
        }
        // RVA: 0x4B9570 VA: 0x1804B9570
        public void UpdateDisplayName()
        {
            Text text1 = this.missileNameText;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (text1 != null);
            Text obj3;
            if (!flag1)
            {
                Text text2 = this.GetComponentInChildren<Text>();
                obj3 = text2;
            }
            else
            {
                obj3 = this.missileNameText;
            }
            if (!(obj3 != null))
            {
                return;
            }
            if (this.projectiles == null)
            {
                var obj4 = this.projectiles;
            }
            else
            {
                int num1 = this.currentProjectile;
                if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num1)))))) >= unchecked((uint)(this.projectiles.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                GameObject gameObject1 = this.projectiles[unchecked((long)(int)(num1))];
                if (gameObject1 != null)
                {
                    RetroProjectileScript retroProjectileScript1 = gameObject1.GetComponent<RetroProjectileScript>();
                    if (retroProjectileScript1 != null)
                    {
                        GameObject gameObject2 = retroProjectileScript1.projectileParticle;
                        if (gameObject2 != null)
                        {
                            string text3 = gameObject2.name;
                            bool flag3 = this.cleanUpMissileName;
                            string obj13;
                            if (!flag3)
                            {
                                obj13 = text3;
                            }
                            else
                            {
                                string text4 = this.CleanUpMissileName(text3);
                                obj13 = text4;
                            }
                            int num2 = this.currentProjectile;
                            int num3 = num2 + 1;
                            object obj15 = (object)(num3);
                            if (this.projectiles == null)
                            {
                                GameObject[] gameObjectArray1 = this.projectiles;
                            }
                            else
                            {
                                int num4 = this.projectiles.Length;
                                object obj17 = (object)(num4);
                                string text5 = string.Format("{0} ({1}/{2})", obj13, obj15, obj17);
                                if (obj3 != null)
                                {
                                    obj3.text = text5;
                                    return;
                                }
                            }
                            throw new NullReferenceException();
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B8C00 VA: 0x1804B8C00
        public string CleanUpMissileName(string name)
        {
            if (name != null)
            {
                string text1 = name.Replace("Missile", "");
                if (text1 != null)
                {
                    string text2 = text1.Replace("Blue", " Blue");
                    if (text2 != null)
                    {
                        string text3 = text2.Replace("Red", " Red");
                        if (text3 != null)
                        {
                            string text4 = text3.Replace("Yellow", " Yellow");
                            if (text4 != null)
                            {
                                string text5 = text4.Replace("Green", " Green");
                                if (text5 != null)
                                {
                                    string text6 = text5.Replace("Purple", " Purple");
                                    if (text6 != null)
                                    {
                                        string text7 = text6.Replace("White", " White");
                                        if (text7 != null)
                                        {
                                            return text7.Replace("Black", " Black"); /* tail */
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B8DF0 VA: 0x1804B8DF0
        public void OnSpeedSliderChanged(float value)
        {
            this.speed = value;
        }
        // RVA: 0x4B9D10 VA: 0x1804B9D10
        public RetroFireProjectile() : base()
        {
            this.speed = 1000.0f;
            this.spawnOffset = 0.3f;
            this.fireRate = 0.13f;
            this.isFullAuto = true;
            this.gunOffset = 0.5f;
            this.canShoot = true;
            {} return;
        }

        // iterator state machine for Shoot (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _Shoot_d__17 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public RetroFireProjectile __4__this; // 0x20
            object IEnumerator<object>.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            object IEnumerator.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            // RVA: 0x362310 VA: 0x180362310
            public _Shoot_d__17(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BDE30 VA: 0x1804BDE30 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this.__4__this.canShoot = false;
                    this.__4__this.ShootProjectile();
                    this.__2__current = new WaitForSeconds(this.__4__this.fireRate);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    this.__4__this.canShoot = true;
                }
                return false;
            }
            // RVA: 0x4BDF00 VA: 0x1804BDF00 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
