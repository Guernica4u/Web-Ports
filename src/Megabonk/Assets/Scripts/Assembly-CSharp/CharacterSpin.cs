// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5047

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CharacterSpin : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
    [global::System.NonSerialized] public float totalSpin; // 0x20
    [global::System.NonSerialized] public Vector2 lastPosition; // 0x24
    [global::System.NonSerialized] public bool mouseSpinning; // 0x2c
    public Transform playerRenderer; // 0x30
    [global::System.NonSerialized] public float maxSpin; // 0x38
    [global::System.NonSerialized] public float controllerSpin; // 0x3c
    // RVA: 0x393140 VA: 0x180393140
    public void OnEnable()
    {
        this.mouseSpinning = false;
    }
    // RVA: 0x54B710 VA: 0x18054B710
    public void Update()
    {
        unsafe
        {
            float real10;
            float real32;
            if (this.mouseSpinning)
            {
                float real2;
                Vector3 vector31 = Input.mousePosition;
                float real1 = ((-(vector31.x - this.lastPosition.x))) + this.totalSpin;
                this.totalSpin = real1;
                if ((real1 > this.maxSpin) == true)
                {
                    this.totalSpin = this.maxSpin;
                    real2 = this.maxSpin;
                }
                else if ((((-(this.maxSpin))) > (real1)) == false)
                {
                    real2 = (-(this.maxSpin));
                }
                else
                {
                    this.totalSpin = (-(this.maxSpin));
                    float real3 = (-(this.maxSpin));
                    real2 = (-(this.maxSpin));
                }
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
                vector31 = Input.mousePosition;
                this.lastPosition.y = vector31.y;
                this.lastPosition.x = vector31.x;
                float real7 = vector31.z;
                float real8 = vector31.y;
                float real9 = vector31.x;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (MyInputManager.GetButton(MyInputManager.UIShoulderLeft))
            {
                float real12;
                real10 = this.controllerSpin;
                float real11 = real10 + this.totalSpin;
                this.totalSpin = real11;
                if ((real11 > this.maxSpin) == true)
                {
                    this.totalSpin = this.maxSpin;
                    real12 = this.maxSpin;
                }
                else if ((((-(this.maxSpin))) > (real11)) == false)
                {
                    real12 = (-(this.maxSpin));
                }
                else
                {
                    this.totalSpin = (-(this.maxSpin));
                    float real13 = (-(this.maxSpin));
                    real12 = (-(this.maxSpin));
                }
            }
            else if (!(MyInputManager.GetButton(MyInputManager.UIShoulderRight)))
            {
            }
            else
            {
                float real15;
                real10 = (-(this.controllerSpin));
                float real14 = real10 + this.totalSpin;
                this.totalSpin = real14;
                if ((real14 > this.maxSpin) == true)
                {
                    this.totalSpin = this.maxSpin;
                    real15 = this.maxSpin;
                }
                else if ((((-(this.maxSpin))) > (real14)) == false)
                {
                    real15 = (-(this.maxSpin));
                }
                else
                {
                    this.totalSpin = (-(this.maxSpin));
                    float real16 = (-(this.maxSpin));
                    real15 = (-(this.maxSpin));
                }
            }
            float real17 = global::WebPort.Raw.Abs(this.totalSpin);
            if ((0f >= (real17)) == true)
            {
                return;
            }
            float real18 = ((this.totalSpin * 4.0f) >= (0f)) == false ? -1.0f : 1.0f;
            float real19 = global::WebPort.Raw.Abs(this.totalSpin * 4.0f);
            float real20;
            if ((40.0f > (real19)) == true)
            {
                real32 = 40.0f;
                real20 = real32;
            }
            else if (((real19) > (1500.0f)) == false)
            {
                real20 = real19;
            }
            else
            {
                real32 = 1500.0f;
                real20 = real32;
            }
            float real21 = Time.deltaTime;
            float real22 = real21 * (real20 * real18);
            float real23 = this.totalSpin - real22;
            this.totalSpin = real23;
            float real24 = (real22 * Vector3.up).x;
            float real25 = real22 * Vector3.up.y;
            if (this.playerRenderer == null)
            {
                throw new NullReferenceException();
            }
            float real28 = real22 * Vector3.up.z;
            Transform transform1 = this.playerRenderer;
            float real29 = real22 * Vector3.up.z;
            this.playerRenderer.Rotate(new Vector3 { x = real24, y = real25, z = real28 }, Space.World);
            float real30 = global::WebPort.Raw.Abs(this.totalSpin);
            if (((0.1f) >= (real30)) != false)
            {
                float real31 = global::WebPort.Raw.Abs(this.totalSpin);
                this.totalSpin = 0.0f;
            }
            return;
        }
    }
    // RVA: 0x54B6D0 VA: 0x18054B6D0 Slot: 4
    public void OnPointerDown(PointerEventData eventData)
    {
        unsafe
        {
            this.mouseSpinning = true;
            if (eventData == null)
            {
                throw new NullReferenceException();
            }
            this.lastPosition = eventData.position;
            this.lastPosition.y = eventData.position.y;
            return;
        }
    }
    // RVA: 0x393140 VA: 0x180393140 Slot: 5
    public void OnPointerUp(PointerEventData eventData)
    {
        this.mouseSpinning = false;
    }
    // RVA: 0x54B690 VA: 0x18054B690
    public void AddSpin(float spin)
    {
        float real2;
        float real1 = spin + this.totalSpin;
        this.totalSpin = real1;
        if ((real1 > this.maxSpin) == true)
        {
            real2 = this.maxSpin;
            this.totalSpin = real2;
        }
        else if ((((-(this.maxSpin))) > (this.totalSpin)) == false)
        {
            float real3 = (-(this.maxSpin));
        }
        else
        {
            real2 = (-(this.maxSpin));
            this.totalSpin = real2;
        }
    }
    // RVA: 0x54B9A0 VA: 0x18054B9A0
    public CharacterSpin() : base()
    {
        this.maxSpin = 600.0f;
        this.controllerSpin = 4.0f;
        {} return;
    }
}
