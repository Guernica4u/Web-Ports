// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5241

using System;

namespace Rewired
{

    public sealed partial class SixDofControllerTemplate : ControllerTemplate, ISixDofControllerTemplate, IControllerTemplate
    {
        public static Guid typeGuid; // static @0x0
        public const int elementId_positionX = 1;
        public const int elementId_positionY = 2;
        public const int elementId_positionZ = 0;
        public const int elementId_rotationX = 3;
        public const int elementId_rotationY = 5;
        public const int elementId_rotationZ = 4;
        public const int elementId_throttle1Axis = 6;
        public const int elementId_throttle1MinDetent = 50;
        public const int elementId_throttle2Axis = 7;
        public const int elementId_throttle2MinDetent = 51;
        public const int elementId_extraAxis1 = 8;
        public const int elementId_extraAxis2 = 9;
        public const int elementId_extraAxis3 = 10;
        public const int elementId_extraAxis4 = 11;
        public const int elementId_button1 = 12;
        public const int elementId_button2 = 13;
        public const int elementId_button3 = 14;
        public const int elementId_button4 = 15;
        public const int elementId_button5 = 16;
        public const int elementId_button6 = 17;
        public const int elementId_button7 = 18;
        public const int elementId_button8 = 19;
        public const int elementId_button9 = 20;
        public const int elementId_button10 = 21;
        public const int elementId_button11 = 22;
        public const int elementId_button12 = 23;
        public const int elementId_button13 = 24;
        public const int elementId_button14 = 25;
        public const int elementId_button15 = 26;
        public const int elementId_button16 = 27;
        public const int elementId_button17 = 28;
        public const int elementId_button18 = 29;
        public const int elementId_button19 = 30;
        public const int elementId_button20 = 31;
        public const int elementId_button21 = 55;
        public const int elementId_button22 = 56;
        public const int elementId_button23 = 57;
        public const int elementId_button24 = 58;
        public const int elementId_button25 = 59;
        public const int elementId_button26 = 60;
        public const int elementId_button27 = 61;
        public const int elementId_button28 = 62;
        public const int elementId_button29 = 63;
        public const int elementId_button30 = 64;
        public const int elementId_button31 = 65;
        public const int elementId_button32 = 66;
        public const int elementId_hat1Up = 32;
        public const int elementId_hat1UpRight = 33;
        public const int elementId_hat1Right = 34;
        public const int elementId_hat1DownRight = 35;
        public const int elementId_hat1Down = 36;
        public const int elementId_hat1DownLeft = 37;
        public const int elementId_hat1Left = 38;
        public const int elementId_hat1UpLeft = 39;
        public const int elementId_hat2Up = 40;
        public const int elementId_hat2UpRight = 41;
        public const int elementId_hat2Right = 42;
        public const int elementId_hat2DownRight = 43;
        public const int elementId_hat2Down = 44;
        public const int elementId_hat2DownLeft = 45;
        public const int elementId_hat2Left = 46;
        public const int elementId_hat2UpLeft = 47;
        public const int elementId_hat1 = 48;
        public const int elementId_hat2 = 49;
        public const int elementId_throttle1 = 52;
        public const int elementId_throttle2 = 53;
        public const int elementId_stick = 54;
        IControllerTemplateAxis ISixDofControllerTemplate.extraAxis1
        {
            // RVA: 0x38FFC0 VA: 0x18038FFC0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(8);
            }
        }
        IControllerTemplateAxis ISixDofControllerTemplate.extraAxis2
        {
            // RVA: 0x390000 VA: 0x180390000
            get
            {
                return this.GetElement<IControllerTemplateAxis>(9);
            }
        }
        IControllerTemplateAxis ISixDofControllerTemplate.extraAxis3
        {
            // RVA: 0x390040 VA: 0x180390040
            get
            {
                return this.GetElement<IControllerTemplateAxis>(10);
            }
        }
        IControllerTemplateAxis ISixDofControllerTemplate.extraAxis4
        {
            // RVA: 0x390080 VA: 0x180390080
            get
            {
                return this.GetElement<IControllerTemplateAxis>(11);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button1
        {
            // RVA: 0x38FA40 VA: 0x18038FA40
            get
            {
                return this.GetElement<IControllerTemplateButton>(12);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button2
        {
            // RVA: 0x38FD00 VA: 0x18038FD00
            get
            {
                return this.GetElement<IControllerTemplateButton>(13);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button3
        {
            // RVA: 0x38FE00 VA: 0x18038FE00
            get
            {
                return this.GetElement<IControllerTemplateButton>(14);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button4
        {
            // RVA: 0x38FE40 VA: 0x18038FE40
            get
            {
                return this.GetElement<IControllerTemplateButton>(15);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button5
        {
            // RVA: 0x38FE80 VA: 0x18038FE80
            get
            {
                return this.GetElement<IControllerTemplateButton>(16);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button6
        {
            // RVA: 0x38FEC0 VA: 0x18038FEC0
            get
            {
                return this.GetElement<IControllerTemplateButton>(17);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button7
        {
            // RVA: 0x38FF00 VA: 0x18038FF00
            get
            {
                return this.GetElement<IControllerTemplateButton>(18);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button8
        {
            // RVA: 0x38FF40 VA: 0x18038FF40
            get
            {
                return this.GetElement<IControllerTemplateButton>(19);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button9
        {
            // RVA: 0x38FF80 VA: 0x18038FF80
            get
            {
                return this.GetElement<IControllerTemplateButton>(20);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button10
        {
            // RVA: 0x38F7C0 VA: 0x18038F7C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(21);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button11
        {
            // RVA: 0x38F800 VA: 0x18038F800
            get
            {
                return this.GetElement<IControllerTemplateButton>(22);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button12
        {
            // RVA: 0x38F840 VA: 0x18038F840
            get
            {
                return this.GetElement<IControllerTemplateButton>(23);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button13
        {
            // RVA: 0x38F880 VA: 0x18038F880
            get
            {
                return this.GetElement<IControllerTemplateButton>(24);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button14
        {
            // RVA: 0x38F8C0 VA: 0x18038F8C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(25);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button15
        {
            // RVA: 0x38F900 VA: 0x18038F900
            get
            {
                return this.GetElement<IControllerTemplateButton>(26);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button16
        {
            // RVA: 0x38F940 VA: 0x18038F940
            get
            {
                return this.GetElement<IControllerTemplateButton>(27);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button17
        {
            // RVA: 0x38F980 VA: 0x18038F980
            get
            {
                return this.GetElement<IControllerTemplateButton>(28);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button18
        {
            // RVA: 0x38F9C0 VA: 0x18038F9C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(29);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button19
        {
            // RVA: 0x38FA00 VA: 0x18038FA00
            get
            {
                return this.GetElement<IControllerTemplateButton>(30);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button20
        {
            // RVA: 0x38FA80 VA: 0x18038FA80
            get
            {
                return this.GetElement<IControllerTemplateButton>(31);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button21
        {
            // RVA: 0x38FAC0 VA: 0x18038FAC0
            get
            {
                return this.GetElement<IControllerTemplateButton>(55);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button22
        {
            // RVA: 0x38FB00 VA: 0x18038FB00
            get
            {
                return this.GetElement<IControllerTemplateButton>(56);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button23
        {
            // RVA: 0x38FB40 VA: 0x18038FB40
            get
            {
                return this.GetElement<IControllerTemplateButton>(57);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button24
        {
            // RVA: 0x38FB80 VA: 0x18038FB80
            get
            {
                return this.GetElement<IControllerTemplateButton>(58);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button25
        {
            // RVA: 0x38FBC0 VA: 0x18038FBC0
            get
            {
                return this.GetElement<IControllerTemplateButton>(59);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button26
        {
            // RVA: 0x38FC00 VA: 0x18038FC00
            get
            {
                return this.GetElement<IControllerTemplateButton>(60);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button27
        {
            // RVA: 0x38FC40 VA: 0x18038FC40
            get
            {
                return this.GetElement<IControllerTemplateButton>(61);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button28
        {
            // RVA: 0x38FC80 VA: 0x18038FC80
            get
            {
                return this.GetElement<IControllerTemplateButton>(62);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button29
        {
            // RVA: 0x38FCC0 VA: 0x18038FCC0
            get
            {
                return this.GetElement<IControllerTemplateButton>(63);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button30
        {
            // RVA: 0x38FD40 VA: 0x18038FD40
            get
            {
                return this.GetElement<IControllerTemplateButton>(64);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button31
        {
            // RVA: 0x38FD80 VA: 0x18038FD80
            get
            {
                return this.GetElement<IControllerTemplateButton>(65);
            }
        }
        IControllerTemplateButton ISixDofControllerTemplate.button32
        {
            // RVA: 0x38FDC0 VA: 0x18038FDC0
            get
            {
                return this.GetElement<IControllerTemplateButton>(66);
            }
        }
        IControllerTemplateHat ISixDofControllerTemplate.hat1
        {
            // RVA: 0x3900C0 VA: 0x1803900C0
            get
            {
                return this.GetElement<IControllerTemplateHat>(48);
            }
        }
        IControllerTemplateHat ISixDofControllerTemplate.hat2
        {
            // RVA: 0x390100 VA: 0x180390100
            get
            {
                return this.GetElement<IControllerTemplateHat>(49);
            }
        }
        IControllerTemplateThrottle ISixDofControllerTemplate.throttle1
        {
            // RVA: 0x390180 VA: 0x180390180
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(52);
            }
        }
        IControllerTemplateThrottle ISixDofControllerTemplate.throttle2
        {
            // RVA: 0x3901C0 VA: 0x1803901C0
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(53);
            }
        }
        IControllerTemplateStick6D ISixDofControllerTemplate.stick
        {
            // RVA: 0x390140 VA: 0x180390140
            get
            {
                return this.GetElement<IControllerTemplateStick6D>(54);
            }
        }
        // RVA: 0x3852E0 VA: 0x1803852E0
        public SixDofControllerTemplate(object payload) : base(payload)
        {
        }
        // RVA: 0x390200 VA: 0x180390200
        static SixDofControllerTemplate()
        {
            Guid guid1 = new Guid("2599beb3-522b-43dd-a4ef-93fd60e5eafa");
            SixDofControllerTemplate.typeGuid = guid1;
        }
    }
}
