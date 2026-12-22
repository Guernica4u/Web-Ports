// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5237

using System;

namespace Rewired
{

    public sealed partial class RacingWheelTemplate : ControllerTemplate, IRacingWheelTemplate, IControllerTemplate
    {
        public static Guid typeGuid; // static @0x0
        public const int elementId_wheel = 0;
        public const int elementId_accelerator = 1;
        public const int elementId_brake = 2;
        public const int elementId_clutch = 3;
        public const int elementId_shiftDown = 4;
        public const int elementId_shiftUp = 5;
        public const int elementId_wheelButton1 = 6;
        public const int elementId_wheelButton2 = 7;
        public const int elementId_wheelButton3 = 8;
        public const int elementId_wheelButton4 = 9;
        public const int elementId_wheelButton5 = 10;
        public const int elementId_wheelButton6 = 11;
        public const int elementId_wheelButton7 = 12;
        public const int elementId_wheelButton8 = 13;
        public const int elementId_wheelButton9 = 14;
        public const int elementId_wheelButton10 = 15;
        public const int elementId_consoleButton1 = 16;
        public const int elementId_consoleButton2 = 17;
        public const int elementId_consoleButton3 = 18;
        public const int elementId_consoleButton4 = 19;
        public const int elementId_consoleButton5 = 20;
        public const int elementId_consoleButton6 = 21;
        public const int elementId_consoleButton7 = 22;
        public const int elementId_consoleButton8 = 23;
        public const int elementId_consoleButton9 = 24;
        public const int elementId_consoleButton10 = 25;
        public const int elementId_shifter1 = 26;
        public const int elementId_shifter2 = 27;
        public const int elementId_shifter3 = 28;
        public const int elementId_shifter4 = 29;
        public const int elementId_shifter5 = 30;
        public const int elementId_shifter6 = 31;
        public const int elementId_shifter7 = 32;
        public const int elementId_shifter8 = 33;
        public const int elementId_shifter9 = 34;
        public const int elementId_shifter10 = 35;
        public const int elementId_reverseGear = 44;
        public const int elementId_select = 36;
        public const int elementId_start = 37;
        public const int elementId_systemButton = 38;
        public const int elementId_horn = 43;
        public const int elementId_dPadUp = 39;
        public const int elementId_dPadRight = 40;
        public const int elementId_dPadDown = 41;
        public const int elementId_dPadLeft = 42;
        public const int elementId_dPad = 45;
        IControllerTemplateAxis IRacingWheelTemplate.wheel
        {
            // RVA: 0x38DB00 VA: 0x18038DB00
            get
            {
                return this.GetElement<IControllerTemplateAxis>(0);
            }
        }
        IControllerTemplateAxis IRacingWheelTemplate.accelerator
        {
            // RVA: 0x38D0C0 VA: 0x18038D0C0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(1);
            }
        }
        IControllerTemplateAxis IRacingWheelTemplate.brake
        {
            // RVA: 0x38D100 VA: 0x18038D100
            get
            {
                return this.GetElement<IControllerTemplateAxis>(2);
            }
        }
        IControllerTemplateAxis IRacingWheelTemplate.clutch
        {
            // RVA: 0x38D140 VA: 0x18038D140
            get
            {
                return this.GetElement<IControllerTemplateAxis>(3);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shiftDown
        {
            // RVA: 0x38D500 VA: 0x18038D500
            get
            {
                return this.GetElement<IControllerTemplateButton>(4);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shiftUp
        {
            // RVA: 0x38D540 VA: 0x18038D540
            get
            {
                return this.GetElement<IControllerTemplateButton>(5);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton1
        {
            // RVA: 0x38D8C0 VA: 0x18038D8C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(6);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton2
        {
            // RVA: 0x38D900 VA: 0x18038D900
            get
            {
                return this.GetElement<IControllerTemplateButton>(7);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton3
        {
            // RVA: 0x38D940 VA: 0x18038D940
            get
            {
                return this.GetElement<IControllerTemplateButton>(8);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton4
        {
            // RVA: 0x38D980 VA: 0x18038D980
            get
            {
                return this.GetElement<IControllerTemplateButton>(9);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton5
        {
            // RVA: 0x38D9C0 VA: 0x18038D9C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(10);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton6
        {
            // RVA: 0x38DA00 VA: 0x18038DA00
            get
            {
                return this.GetElement<IControllerTemplateButton>(11);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton7
        {
            // RVA: 0x38DA40 VA: 0x18038DA40
            get
            {
                return this.GetElement<IControllerTemplateButton>(12);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton8
        {
            // RVA: 0x38DA80 VA: 0x18038DA80
            get
            {
                return this.GetElement<IControllerTemplateButton>(13);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton9
        {
            // RVA: 0x38DAC0 VA: 0x18038DAC0
            get
            {
                return this.GetElement<IControllerTemplateButton>(14);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.wheelButton10
        {
            // RVA: 0x38D880 VA: 0x18038D880
            get
            {
                return this.GetElement<IControllerTemplateButton>(15);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton1
        {
            // RVA: 0x38D1C0 VA: 0x18038D1C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(16);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton2
        {
            // RVA: 0x38D200 VA: 0x18038D200
            get
            {
                return this.GetElement<IControllerTemplateButton>(17);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton3
        {
            // RVA: 0x38D240 VA: 0x18038D240
            get
            {
                return this.GetElement<IControllerTemplateButton>(18);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton4
        {
            // RVA: 0x38D280 VA: 0x18038D280
            get
            {
                return this.GetElement<IControllerTemplateButton>(19);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton5
        {
            // RVA: 0x38D2C0 VA: 0x18038D2C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(20);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton6
        {
            // RVA: 0x38D300 VA: 0x18038D300
            get
            {
                return this.GetElement<IControllerTemplateButton>(21);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton7
        {
            // RVA: 0x38D340 VA: 0x18038D340
            get
            {
                return this.GetElement<IControllerTemplateButton>(22);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton8
        {
            // RVA: 0x38D380 VA: 0x18038D380
            get
            {
                return this.GetElement<IControllerTemplateButton>(23);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton9
        {
            // RVA: 0x38D3C0 VA: 0x18038D3C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(24);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.consoleButton10
        {
            // RVA: 0x38D180 VA: 0x18038D180
            get
            {
                return this.GetElement<IControllerTemplateButton>(25);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter1
        {
            // RVA: 0x38D5C0 VA: 0x18038D5C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(26);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter2
        {
            // RVA: 0x38D600 VA: 0x18038D600
            get
            {
                return this.GetElement<IControllerTemplateButton>(27);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter3
        {
            // RVA: 0x38D640 VA: 0x18038D640
            get
            {
                return this.GetElement<IControllerTemplateButton>(28);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter4
        {
            // RVA: 0x38D680 VA: 0x18038D680
            get
            {
                return this.GetElement<IControllerTemplateButton>(29);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter5
        {
            // RVA: 0x38D6C0 VA: 0x18038D6C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(30);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter6
        {
            // RVA: 0x38D700 VA: 0x18038D700
            get
            {
                return this.GetElement<IControllerTemplateButton>(31);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter7
        {
            // RVA: 0x38D740 VA: 0x18038D740
            get
            {
                return this.GetElement<IControllerTemplateButton>(32);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter8
        {
            // RVA: 0x38D780 VA: 0x18038D780
            get
            {
                return this.GetElement<IControllerTemplateButton>(33);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter9
        {
            // RVA: 0x38D7C0 VA: 0x18038D7C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(34);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.shifter10
        {
            // RVA: 0x38D580 VA: 0x18038D580
            get
            {
                return this.GetElement<IControllerTemplateButton>(35);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.reverseGear
        {
            // RVA: 0x38D480 VA: 0x18038D480
            get
            {
                return this.GetElement<IControllerTemplateButton>(44);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.select
        {
            // RVA: 0x38D4C0 VA: 0x18038D4C0
            get
            {
                return this.GetElement<IControllerTemplateButton>(36);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.start
        {
            // RVA: 0x38D800 VA: 0x18038D800
            get
            {
                return this.GetElement<IControllerTemplateButton>(37);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.systemButton
        {
            // RVA: 0x38D840 VA: 0x18038D840
            get
            {
                return this.GetElement<IControllerTemplateButton>(38);
            }
        }
        IControllerTemplateButton IRacingWheelTemplate.horn
        {
            // RVA: 0x38D440 VA: 0x18038D440
            get
            {
                return this.GetElement<IControllerTemplateButton>(43);
            }
        }
        IControllerTemplateDPad IRacingWheelTemplate.dPad
        {
            // RVA: 0x38D400 VA: 0x18038D400
            get
            {
                return this.GetElement<IControllerTemplateDPad>(45);
            }
        }
        // RVA: 0x3852E0 VA: 0x1803852E0
        public RacingWheelTemplate(object payload) : base(payload)
        {
        }
        // RVA: 0x38DB40 VA: 0x18038DB40
        static RacingWheelTemplate()
        {
            Guid guid1 = new Guid("104e31d8-9115-4dd5-a398-2e54d35e6c83");
            RacingWheelTemplate.typeGuid = guid1;
        }
    }
}
