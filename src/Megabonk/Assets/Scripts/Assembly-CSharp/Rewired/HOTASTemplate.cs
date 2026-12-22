// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5238

using System;

namespace Rewired
{

    public sealed partial class HOTASTemplate : ControllerTemplate, IHOTASTemplate, IControllerTemplate
    {
        public static Guid typeGuid; // static @0x0
        public const int elementId_stickX = 0;
        public const int elementId_stickY = 1;
        public const int elementId_stickRotate = 2;
        public const int elementId_stickMiniStick1X = 78;
        public const int elementId_stickMiniStick1Y = 79;
        public const int elementId_stickMiniStick1Press = 80;
        public const int elementId_stickMiniStick2X = 81;
        public const int elementId_stickMiniStick2Y = 82;
        public const int elementId_stickMiniStick2Press = 83;
        public const int elementId_stickTrigger = 3;
        public const int elementId_stickTriggerStage2 = 4;
        public const int elementId_stickPinkyButton = 5;
        public const int elementId_stickPinkyTrigger = 154;
        public const int elementId_stickButton1 = 6;
        public const int elementId_stickButton2 = 7;
        public const int elementId_stickButton3 = 8;
        public const int elementId_stickButton4 = 9;
        public const int elementId_stickButton5 = 10;
        public const int elementId_stickButton6 = 11;
        public const int elementId_stickButton7 = 12;
        public const int elementId_stickButton8 = 13;
        public const int elementId_stickButton9 = 14;
        public const int elementId_stickButton10 = 15;
        public const int elementId_stickBaseButton1 = 18;
        public const int elementId_stickBaseButton2 = 19;
        public const int elementId_stickBaseButton3 = 20;
        public const int elementId_stickBaseButton4 = 21;
        public const int elementId_stickBaseButton5 = 22;
        public const int elementId_stickBaseButton6 = 23;
        public const int elementId_stickBaseButton7 = 24;
        public const int elementId_stickBaseButton8 = 25;
        public const int elementId_stickBaseButton9 = 26;
        public const int elementId_stickBaseButton10 = 27;
        public const int elementId_stickBaseButton11 = 161;
        public const int elementId_stickBaseButton12 = 162;
        public const int elementId_stickHat1Up = 28;
        public const int elementId_stickHat1UpRight = 29;
        public const int elementId_stickHat1Right = 30;
        public const int elementId_stickHat1DownRight = 31;
        public const int elementId_stickHat1Down = 32;
        public const int elementId_stickHat1DownLeft = 33;
        public const int elementId_stickHat1Left = 34;
        public const int elementId_stickHat1Up_Left = 35;
        public const int elementId_stickHat2Up = 36;
        public const int elementId_stickHat2Up_right = 37;
        public const int elementId_stickHat2Right = 38;
        public const int elementId_stickHat2Down_Right = 39;
        public const int elementId_stickHat2Down = 40;
        public const int elementId_stickHat2Down_Left = 41;
        public const int elementId_stickHat2Left = 42;
        public const int elementId_stickHat2Up_Left = 43;
        public const int elementId_stickHat3Up = 84;
        public const int elementId_stickHat3Up_Right = 85;
        public const int elementId_stickHat3Right = 86;
        public const int elementId_stickHat3Down_Right = 87;
        public const int elementId_stickHat3Down = 88;
        public const int elementId_stickHat3Down_Left = 89;
        public const int elementId_stickHat3Left = 90;
        public const int elementId_stickHat3Up_Left = 91;
        public const int elementId_stickHat4Up = 92;
        public const int elementId_stickHat4Up_Right = 93;
        public const int elementId_stickHat4Right = 94;
        public const int elementId_stickHat4Down_Right = 95;
        public const int elementId_stickHat4Down = 96;
        public const int elementId_stickHat4Down_Left = 97;
        public const int elementId_stickHat4Left = 98;
        public const int elementId_stickHat4Up_Left = 99;
        public const int elementId_mode1 = 44;
        public const int elementId_mode2 = 45;
        public const int elementId_mode3 = 46;
        public const int elementId_throttle1Axis = 49;
        public const int elementId_throttle2Axis = 155;
        public const int elementId_throttle1MinDetent = 166;
        public const int elementId_throttle2MinDetent = 167;
        public const int elementId_throttleButton1 = 50;
        public const int elementId_throttleButton2 = 51;
        public const int elementId_throttleButton3 = 52;
        public const int elementId_throttleButton4 = 53;
        public const int elementId_throttleButton5 = 54;
        public const int elementId_throttleButton6 = 55;
        public const int elementId_throttleButton7 = 56;
        public const int elementId_throttleButton8 = 57;
        public const int elementId_throttleButton9 = 58;
        public const int elementId_throttleButton10 = 59;
        public const int elementId_throttleBaseButton1 = 60;
        public const int elementId_throttleBaseButton2 = 61;
        public const int elementId_throttleBaseButton3 = 62;
        public const int elementId_throttleBaseButton4 = 63;
        public const int elementId_throttleBaseButton5 = 64;
        public const int elementId_throttleBaseButton6 = 65;
        public const int elementId_throttleBaseButton7 = 66;
        public const int elementId_throttleBaseButton8 = 67;
        public const int elementId_throttleBaseButton9 = 68;
        public const int elementId_throttleBaseButton10 = 69;
        public const int elementId_throttleBaseButton11 = 132;
        public const int elementId_throttleBaseButton12 = 133;
        public const int elementId_throttleBaseButton13 = 134;
        public const int elementId_throttleBaseButton14 = 135;
        public const int elementId_throttleBaseButton15 = 136;
        public const int elementId_throttleSlider1 = 70;
        public const int elementId_throttleSlider2 = 71;
        public const int elementId_throttleSlider3 = 72;
        public const int elementId_throttleSlider4 = 73;
        public const int elementId_throttleDial1 = 74;
        public const int elementId_throttleDial2 = 142;
        public const int elementId_throttleDial3 = 143;
        public const int elementId_throttleDial4 = 144;
        public const int elementId_throttleMiniStickX = 75;
        public const int elementId_throttleMiniStickY = 76;
        public const int elementId_throttleMiniStickPress = 77;
        public const int elementId_throttleWheel1Forward = 145;
        public const int elementId_throttleWheel1Back = 146;
        public const int elementId_throttleWheel1Press = 147;
        public const int elementId_throttleWheel2Forward = 148;
        public const int elementId_throttleWheel2Back = 149;
        public const int elementId_throttleWheel2Press = 150;
        public const int elementId_throttleWheel3Forward = 151;
        public const int elementId_throttleWheel3Back = 152;
        public const int elementId_throttleWheel3Press = 153;
        public const int elementId_throttleHat1Up = 100;
        public const int elementId_throttleHat1Up_Right = 101;
        public const int elementId_throttleHat1Right = 102;
        public const int elementId_throttleHat1Down_Right = 103;
        public const int elementId_throttleHat1Down = 104;
        public const int elementId_throttleHat1Down_Left = 105;
        public const int elementId_throttleHat1Left = 106;
        public const int elementId_throttleHat1Up_Left = 107;
        public const int elementId_throttleHat2Up = 108;
        public const int elementId_throttleHat2Up_Right = 109;
        public const int elementId_throttleHat2Right = 110;
        public const int elementId_throttleHat2Down_Right = 111;
        public const int elementId_throttleHat2Down = 112;
        public const int elementId_throttleHat2Down_Left = 113;
        public const int elementId_throttleHat2Left = 114;
        public const int elementId_throttleHat2Up_Left = 115;
        public const int elementId_throttleHat3Up = 116;
        public const int elementId_throttleHat3Up_Right = 117;
        public const int elementId_throttleHat3Right = 118;
        public const int elementId_throttleHat3Down_Right = 119;
        public const int elementId_throttleHat3Down = 120;
        public const int elementId_throttleHat3Down_Left = 121;
        public const int elementId_throttleHat3Left = 122;
        public const int elementId_throttleHat3Up_Left = 123;
        public const int elementId_throttleHat4Up = 124;
        public const int elementId_throttleHat4Up_Right = 125;
        public const int elementId_throttleHat4Right = 126;
        public const int elementId_throttleHat4Down_Right = 127;
        public const int elementId_throttleHat4Down = 128;
        public const int elementId_throttleHat4Down_Left = 129;
        public const int elementId_throttleHat4Left = 130;
        public const int elementId_throttleHat4Up_Left = 131;
        public const int elementId_leftPedal = 168;
        public const int elementId_rightPedal = 169;
        public const int elementId_slidePedals = 170;
        public const int elementId_stick = 171;
        public const int elementId_stickMiniStick1 = 172;
        public const int elementId_stickMiniStick2 = 173;
        public const int elementId_stickHat1 = 174;
        public const int elementId_stickHat2 = 175;
        public const int elementId_stickHat3 = 176;
        public const int elementId_stickHat4 = 177;
        public const int elementId_throttle1 = 178;
        public const int elementId_throttle2 = 179;
        public const int elementId_throttleMiniStick = 180;
        public const int elementId_throttleHat1 = 181;
        public const int elementId_throttleHat2 = 182;
        public const int elementId_throttleHat3 = 183;
        public const int elementId_throttleHat4 = 184;
        IControllerTemplateButton IHOTASTemplate.stickTrigger
        {
            // RVA: 0x3875D0 VA: 0x1803875D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(3);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickTriggerStage2
        {
            // RVA: 0x387590 VA: 0x180387590
            get
            {
                return this.GetElement<IControllerTemplateButton>(4);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickPinkyButton
        {
            // RVA: 0x387510 VA: 0x180387510
            get
            {
                return this.GetElement<IControllerTemplateButton>(5);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickPinkyTrigger
        {
            // RVA: 0x387550 VA: 0x180387550
            get
            {
                return this.GetElement<IControllerTemplateButton>(154);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton1
        {
            // RVA: 0x387150 VA: 0x180387150
            get
            {
                return this.GetElement<IControllerTemplateButton>(6);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton2
        {
            // RVA: 0x387190 VA: 0x180387190
            get
            {
                return this.GetElement<IControllerTemplateButton>(7);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton3
        {
            // RVA: 0x3871D0 VA: 0x1803871D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(8);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton4
        {
            // RVA: 0x387210 VA: 0x180387210
            get
            {
                return this.GetElement<IControllerTemplateButton>(9);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton5
        {
            // RVA: 0x387250 VA: 0x180387250
            get
            {
                return this.GetElement<IControllerTemplateButton>(10);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton6
        {
            // RVA: 0x387290 VA: 0x180387290
            get
            {
                return this.GetElement<IControllerTemplateButton>(11);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton7
        {
            // RVA: 0x3872D0 VA: 0x1803872D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(12);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton8
        {
            // RVA: 0x387310 VA: 0x180387310
            get
            {
                return this.GetElement<IControllerTemplateButton>(13);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton9
        {
            // RVA: 0x387350 VA: 0x180387350
            get
            {
                return this.GetElement<IControllerTemplateButton>(14);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickButton10
        {
            // RVA: 0x387110 VA: 0x180387110
            get
            {
                return this.GetElement<IControllerTemplateButton>(15);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton1
        {
            // RVA: 0x386ED0 VA: 0x180386ED0
            get
            {
                return this.GetElement<IControllerTemplateButton>(18);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton2
        {
            // RVA: 0x386F10 VA: 0x180386F10
            get
            {
                return this.GetElement<IControllerTemplateButton>(19);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton3
        {
            // RVA: 0x386F50 VA: 0x180386F50
            get
            {
                return this.GetElement<IControllerTemplateButton>(20);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton4
        {
            // RVA: 0x386F90 VA: 0x180386F90
            get
            {
                return this.GetElement<IControllerTemplateButton>(21);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton5
        {
            // RVA: 0x386FD0 VA: 0x180386FD0
            get
            {
                return this.GetElement<IControllerTemplateButton>(22);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton6
        {
            // RVA: 0x387010 VA: 0x180387010
            get
            {
                return this.GetElement<IControllerTemplateButton>(23);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton7
        {
            // RVA: 0x387050 VA: 0x180387050
            get
            {
                return this.GetElement<IControllerTemplateButton>(24);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton8
        {
            // RVA: 0x387090 VA: 0x180387090
            get
            {
                return this.GetElement<IControllerTemplateButton>(25);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton9
        {
            // RVA: 0x3870D0 VA: 0x1803870D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(26);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton10
        {
            // RVA: 0x386E10 VA: 0x180386E10
            get
            {
                return this.GetElement<IControllerTemplateButton>(27);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton11
        {
            // RVA: 0x386E50 VA: 0x180386E50
            get
            {
                return this.GetElement<IControllerTemplateButton>(161);
            }
        }
        IControllerTemplateButton IHOTASTemplate.stickBaseButton12
        {
            // RVA: 0x386E90 VA: 0x180386E90
            get
            {
                return this.GetElement<IControllerTemplateButton>(162);
            }
        }
        IControllerTemplateButton IHOTASTemplate.mode1
        {
            // RVA: 0x386CD0 VA: 0x180386CD0
            get
            {
                return this.GetElement<IControllerTemplateButton>(44);
            }
        }
        IControllerTemplateButton IHOTASTemplate.mode2
        {
            // RVA: 0x386D10 VA: 0x180386D10
            get
            {
                return this.GetElement<IControllerTemplateButton>(45);
            }
        }
        IControllerTemplateButton IHOTASTemplate.mode3
        {
            // RVA: 0x386D50 VA: 0x180386D50
            get
            {
                return this.GetElement<IControllerTemplateButton>(46);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton1
        {
            // RVA: 0x387AD0 VA: 0x180387AD0
            get
            {
                return this.GetElement<IControllerTemplateButton>(50);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton2
        {
            // RVA: 0x387B10 VA: 0x180387B10
            get
            {
                return this.GetElement<IControllerTemplateButton>(51);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton3
        {
            // RVA: 0x387B50 VA: 0x180387B50
            get
            {
                return this.GetElement<IControllerTemplateButton>(52);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton4
        {
            // RVA: 0x387B90 VA: 0x180387B90
            get
            {
                return this.GetElement<IControllerTemplateButton>(53);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton5
        {
            // RVA: 0x387BD0 VA: 0x180387BD0
            get
            {
                return this.GetElement<IControllerTemplateButton>(54);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton6
        {
            // RVA: 0x387C10 VA: 0x180387C10
            get
            {
                return this.GetElement<IControllerTemplateButton>(55);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton7
        {
            // RVA: 0x387C50 VA: 0x180387C50
            get
            {
                return this.GetElement<IControllerTemplateButton>(56);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton8
        {
            // RVA: 0x387C90 VA: 0x180387C90
            get
            {
                return this.GetElement<IControllerTemplateButton>(57);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton9
        {
            // RVA: 0x387CD0 VA: 0x180387CD0
            get
            {
                return this.GetElement<IControllerTemplateButton>(58);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleButton10
        {
            // RVA: 0x387A90 VA: 0x180387A90
            get
            {
                return this.GetElement<IControllerTemplateButton>(59);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton1
        {
            // RVA: 0x387850 VA: 0x180387850
            get
            {
                return this.GetElement<IControllerTemplateButton>(60);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton2
        {
            // RVA: 0x387890 VA: 0x180387890
            get
            {
                return this.GetElement<IControllerTemplateButton>(61);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton3
        {
            // RVA: 0x3878D0 VA: 0x1803878D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(62);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton4
        {
            // RVA: 0x387910 VA: 0x180387910
            get
            {
                return this.GetElement<IControllerTemplateButton>(63);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton5
        {
            // RVA: 0x387950 VA: 0x180387950
            get
            {
                return this.GetElement<IControllerTemplateButton>(64);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton6
        {
            // RVA: 0x387990 VA: 0x180387990
            get
            {
                return this.GetElement<IControllerTemplateButton>(65);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton7
        {
            // RVA: 0x3879D0 VA: 0x1803879D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(66);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton8
        {
            // RVA: 0x387A10 VA: 0x180387A10
            get
            {
                return this.GetElement<IControllerTemplateButton>(67);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton9
        {
            // RVA: 0x387A50 VA: 0x180387A50
            get
            {
                return this.GetElement<IControllerTemplateButton>(68);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton10
        {
            // RVA: 0x3876D0 VA: 0x1803876D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(69);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton11
        {
            // RVA: 0x387710 VA: 0x180387710
            get
            {
                return this.GetElement<IControllerTemplateButton>(132);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton12
        {
            // RVA: 0x387750 VA: 0x180387750
            get
            {
                return this.GetElement<IControllerTemplateButton>(133);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton13
        {
            // RVA: 0x387790 VA: 0x180387790
            get
            {
                return this.GetElement<IControllerTemplateButton>(134);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton14
        {
            // RVA: 0x3877D0 VA: 0x1803877D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(135);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleBaseButton15
        {
            // RVA: 0x387810 VA: 0x180387810
            get
            {
                return this.GetElement<IControllerTemplateButton>(136);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleSlider1
        {
            // RVA: 0x387F50 VA: 0x180387F50
            get
            {
                return this.GetElement<IControllerTemplateAxis>(70);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleSlider2
        {
            // RVA: 0x387F90 VA: 0x180387F90
            get
            {
                return this.GetElement<IControllerTemplateAxis>(71);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleSlider3
        {
            // RVA: 0x387FD0 VA: 0x180387FD0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(72);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleSlider4
        {
            // RVA: 0x388010 VA: 0x180388010
            get
            {
                return this.GetElement<IControllerTemplateAxis>(73);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleDial1
        {
            // RVA: 0x387D10 VA: 0x180387D10
            get
            {
                return this.GetElement<IControllerTemplateAxis>(74);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleDial2
        {
            // RVA: 0x387D50 VA: 0x180387D50
            get
            {
                return this.GetElement<IControllerTemplateAxis>(142);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleDial3
        {
            // RVA: 0x387D90 VA: 0x180387D90
            get
            {
                return this.GetElement<IControllerTemplateAxis>(143);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.throttleDial4
        {
            // RVA: 0x387DD0 VA: 0x180387DD0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(144);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel1Forward
        {
            // RVA: 0x388090 VA: 0x180388090
            get
            {
                return this.GetElement<IControllerTemplateButton>(145);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel1Back
        {
            // RVA: 0x388050 VA: 0x180388050
            get
            {
                return this.GetElement<IControllerTemplateButton>(146);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel1Press
        {
            // RVA: 0x3880D0 VA: 0x1803880D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(147);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel2Forward
        {
            // RVA: 0x388150 VA: 0x180388150
            get
            {
                return this.GetElement<IControllerTemplateButton>(148);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel2Back
        {
            // RVA: 0x388110 VA: 0x180388110
            get
            {
                return this.GetElement<IControllerTemplateButton>(149);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel2Press
        {
            // RVA: 0x388190 VA: 0x180388190
            get
            {
                return this.GetElement<IControllerTemplateButton>(150);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel3Forward
        {
            // RVA: 0x388210 VA: 0x180388210
            get
            {
                return this.GetElement<IControllerTemplateButton>(151);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel3Back
        {
            // RVA: 0x3881D0 VA: 0x1803881D0
            get
            {
                return this.GetElement<IControllerTemplateButton>(152);
            }
        }
        IControllerTemplateButton IHOTASTemplate.throttleWheel3Press
        {
            // RVA: 0x388250 VA: 0x180388250
            get
            {
                return this.GetElement<IControllerTemplateButton>(153);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.leftPedal
        {
            // RVA: 0x386C90 VA: 0x180386C90
            get
            {
                return this.GetElement<IControllerTemplateAxis>(168);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.rightPedal
        {
            // RVA: 0x386D90 VA: 0x180386D90
            get
            {
                return this.GetElement<IControllerTemplateAxis>(169);
            }
        }
        IControllerTemplateAxis IHOTASTemplate.slidePedals
        {
            // RVA: 0x386DD0 VA: 0x180386DD0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(170);
            }
        }
        IControllerTemplateStick IHOTASTemplate.stick
        {
            // RVA: 0x387610 VA: 0x180387610
            get
            {
                return this.GetElement<IControllerTemplateStick>(171);
            }
        }
        IControllerTemplateThumbStick IHOTASTemplate.stickMiniStick1
        {
            // RVA: 0x387490 VA: 0x180387490
            get
            {
                return this.GetElement<IControllerTemplateThumbStick>(172);
            }
        }
        IControllerTemplateThumbStick IHOTASTemplate.stickMiniStick2
        {
            // RVA: 0x3874D0 VA: 0x1803874D0
            get
            {
                return this.GetElement<IControllerTemplateThumbStick>(173);
            }
        }
        IControllerTemplateHat IHOTASTemplate.stickHat1
        {
            // RVA: 0x387390 VA: 0x180387390
            get
            {
                return this.GetElement<IControllerTemplateHat>(174);
            }
        }
        IControllerTemplateHat IHOTASTemplate.stickHat2
        {
            // RVA: 0x3873D0 VA: 0x1803873D0
            get
            {
                return this.GetElement<IControllerTemplateHat>(175);
            }
        }
        IControllerTemplateHat IHOTASTemplate.stickHat3
        {
            // RVA: 0x387410 VA: 0x180387410
            get
            {
                return this.GetElement<IControllerTemplateHat>(176);
            }
        }
        IControllerTemplateHat IHOTASTemplate.stickHat4
        {
            // RVA: 0x387450 VA: 0x180387450
            get
            {
                return this.GetElement<IControllerTemplateHat>(177);
            }
        }
        IControllerTemplateThrottle IHOTASTemplate.throttle1
        {
            // RVA: 0x387650 VA: 0x180387650
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(178);
            }
        }
        IControllerTemplateThrottle IHOTASTemplate.throttle2
        {
            // RVA: 0x387690 VA: 0x180387690
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(179);
            }
        }
        IControllerTemplateThumbStick IHOTASTemplate.throttleMiniStick
        {
            // RVA: 0x387F10 VA: 0x180387F10
            get
            {
                return this.GetElement<IControllerTemplateThumbStick>(180);
            }
        }
        IControllerTemplateHat IHOTASTemplate.throttleHat1
        {
            // RVA: 0x387E10 VA: 0x180387E10
            get
            {
                return this.GetElement<IControllerTemplateHat>(181);
            }
        }
        IControllerTemplateHat IHOTASTemplate.throttleHat2
        {
            // RVA: 0x387E50 VA: 0x180387E50
            get
            {
                return this.GetElement<IControllerTemplateHat>(182);
            }
        }
        IControllerTemplateHat IHOTASTemplate.throttleHat3
        {
            // RVA: 0x387E90 VA: 0x180387E90
            get
            {
                return this.GetElement<IControllerTemplateHat>(183);
            }
        }
        IControllerTemplateHat IHOTASTemplate.throttleHat4
        {
            // RVA: 0x387ED0 VA: 0x180387ED0
            get
            {
                return this.GetElement<IControllerTemplateHat>(184);
            }
        }
        // RVA: 0x3852E0 VA: 0x1803852E0
        public HOTASTemplate(object payload) : base(payload)
        {
        }
        // RVA: 0x388290 VA: 0x180388290
        static HOTASTemplate()
        {
            Guid guid1 = new Guid("061a00cf-d8c2-4f8d-8cb5-a15a010bc53e");
            HOTASTemplate.typeGuid = guid1;
        }
    }
}
