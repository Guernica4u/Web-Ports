// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5239

using System;

namespace Rewired
{

    public sealed partial class FlightYokeTemplate : ControllerTemplate, IFlightYokeTemplate, IControllerTemplate
    {
        public static Guid typeGuid; // static @0x0
        public const int elementId_rotateYoke = 0;
        public const int elementId_yokeZ = 1;
        public const int elementId_leftPaddle = 59;
        public const int elementId_rightPaddle = 60;
        public const int elementId_lever1Axis = 2;
        public const int elementId_lever1MinDetent = 64;
        public const int elementId_lever2Axis = 3;
        public const int elementId_lever2MinDetent = 65;
        public const int elementId_lever3Axis = 4;
        public const int elementId_lever3MinDetent = 66;
        public const int elementId_lever4Axis = 5;
        public const int elementId_lever4MinDetent = 67;
        public const int elementId_lever5Axis = 6;
        public const int elementId_lever5MinDetent = 68;
        public const int elementId_leftGripButton1 = 7;
        public const int elementId_leftGripButton2 = 8;
        public const int elementId_leftGripButton3 = 9;
        public const int elementId_leftGripButton4 = 10;
        public const int elementId_leftGripButton5 = 11;
        public const int elementId_leftGripButton6 = 12;
        public const int elementId_rightGripButton1 = 13;
        public const int elementId_rightGripButton2 = 14;
        public const int elementId_rightGripButton3 = 15;
        public const int elementId_rightGripButton4 = 16;
        public const int elementId_rightGripButton5 = 17;
        public const int elementId_rightGripButton6 = 18;
        public const int elementId_centerButton1 = 19;
        public const int elementId_centerButton2 = 20;
        public const int elementId_centerButton3 = 21;
        public const int elementId_centerButton4 = 22;
        public const int elementId_centerButton5 = 23;
        public const int elementId_centerButton6 = 24;
        public const int elementId_centerButton7 = 25;
        public const int elementId_centerButton8 = 26;
        public const int elementId_wheel1Up = 53;
        public const int elementId_wheel1Down = 54;
        public const int elementId_wheel1Press = 55;
        public const int elementId_wheel2Up = 56;
        public const int elementId_wheel2Down = 57;
        public const int elementId_wheel2Press = 58;
        public const int elementId_leftGripHatUp = 27;
        public const int elementId_leftGripHatUpRight = 28;
        public const int elementId_leftGripHatRight = 29;
        public const int elementId_leftGripHatDownRight = 30;
        public const int elementId_leftGripHatDown = 31;
        public const int elementId_leftGripHatDownLeft = 32;
        public const int elementId_leftGripHatLeft = 33;
        public const int elementId_leftGripHatUpLeft = 34;
        public const int elementId_rightGripHatUp = 35;
        public const int elementId_rightGripHatUpRight = 36;
        public const int elementId_rightGripHatRight = 37;
        public const int elementId_rightGripHatDownRight = 38;
        public const int elementId_rightGripHatDown = 39;
        public const int elementId_rightGripHatDownLeft = 40;
        public const int elementId_rightGripHatLeft = 41;
        public const int elementId_rightGripHatUpLeft = 42;
        public const int elementId_consoleButton1 = 43;
        public const int elementId_consoleButton2 = 44;
        public const int elementId_consoleButton3 = 45;
        public const int elementId_consoleButton4 = 46;
        public const int elementId_consoleButton5 = 47;
        public const int elementId_consoleButton6 = 48;
        public const int elementId_consoleButton7 = 49;
        public const int elementId_consoleButton8 = 50;
        public const int elementId_consoleButton9 = 51;
        public const int elementId_consoleButton10 = 52;
        public const int elementId_mode1 = 61;
        public const int elementId_mode2 = 62;
        public const int elementId_mode3 = 63;
        public const int elementId_yoke = 69;
        public const int elementId_lever1 = 70;
        public const int elementId_lever2 = 71;
        public const int elementId_lever3 = 72;
        public const int elementId_lever4 = 73;
        public const int elementId_lever5 = 74;
        public const int elementId_leftGripHat = 75;
        public const int elementId_rightGripHat = 76;
        IControllerTemplateButton IFlightYokeTemplate.leftPaddle
        {
            // RVA: 0x385930 VA: 0x180385930
            get
            {
                return this.GetElement<IControllerTemplateButton>(59);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightPaddle
        {
            // RVA: 0x385D30 VA: 0x180385D30
            get
            {
                return this.GetElement<IControllerTemplateButton>(60);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.leftGripButton1
        {
            // RVA: 0x385770 VA: 0x180385770
            get
            {
                return this.GetElement<IControllerTemplateButton>(7);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.leftGripButton2
        {
            // RVA: 0x3857B0 VA: 0x1803857B0
            get
            {
                return this.GetElement<IControllerTemplateButton>(8);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.leftGripButton3
        {
            // RVA: 0x3857F0 VA: 0x1803857F0
            get
            {
                return this.GetElement<IControllerTemplateButton>(9);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.leftGripButton4
        {
            // RVA: 0x385830 VA: 0x180385830
            get
            {
                return this.GetElement<IControllerTemplateButton>(10);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.leftGripButton5
        {
            // RVA: 0x385870 VA: 0x180385870
            get
            {
                return this.GetElement<IControllerTemplateButton>(11);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.leftGripButton6
        {
            // RVA: 0x3858B0 VA: 0x1803858B0
            get
            {
                return this.GetElement<IControllerTemplateButton>(12);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightGripButton1
        {
            // RVA: 0x385B70 VA: 0x180385B70
            get
            {
                return this.GetElement<IControllerTemplateButton>(13);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightGripButton2
        {
            // RVA: 0x385BB0 VA: 0x180385BB0
            get
            {
                return this.GetElement<IControllerTemplateButton>(14);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightGripButton3
        {
            // RVA: 0x385BF0 VA: 0x180385BF0
            get
            {
                return this.GetElement<IControllerTemplateButton>(15);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightGripButton4
        {
            // RVA: 0x385C30 VA: 0x180385C30
            get
            {
                return this.GetElement<IControllerTemplateButton>(16);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightGripButton5
        {
            // RVA: 0x385C70 VA: 0x180385C70
            get
            {
                return this.GetElement<IControllerTemplateButton>(17);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.rightGripButton6
        {
            // RVA: 0x385CB0 VA: 0x180385CB0
            get
            {
                return this.GetElement<IControllerTemplateButton>(18);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton1
        {
            // RVA: 0x3852F0 VA: 0x1803852F0
            get
            {
                return this.GetElement<IControllerTemplateButton>(19);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton2
        {
            // RVA: 0x385330 VA: 0x180385330
            get
            {
                return this.GetElement<IControllerTemplateButton>(20);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton3
        {
            // RVA: 0x385370 VA: 0x180385370
            get
            {
                return this.GetElement<IControllerTemplateButton>(21);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton4
        {
            // RVA: 0x3853B0 VA: 0x1803853B0
            get
            {
                return this.GetElement<IControllerTemplateButton>(22);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton5
        {
            // RVA: 0x3853F0 VA: 0x1803853F0
            get
            {
                return this.GetElement<IControllerTemplateButton>(23);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton6
        {
            // RVA: 0x385430 VA: 0x180385430
            get
            {
                return this.GetElement<IControllerTemplateButton>(24);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton7
        {
            // RVA: 0x385470 VA: 0x180385470
            get
            {
                return this.GetElement<IControllerTemplateButton>(25);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.centerButton8
        {
            // RVA: 0x3854B0 VA: 0x1803854B0
            get
            {
                return this.GetElement<IControllerTemplateButton>(26);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.wheel1Up
        {
            // RVA: 0x385DF0 VA: 0x180385DF0
            get
            {
                return this.GetElement<IControllerTemplateButton>(53);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.wheel1Down
        {
            // RVA: 0x385D70 VA: 0x180385D70
            get
            {
                return this.GetElement<IControllerTemplateButton>(54);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.wheel1Press
        {
            // RVA: 0x385DB0 VA: 0x180385DB0
            get
            {
                return this.GetElement<IControllerTemplateButton>(55);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.wheel2Up
        {
            // RVA: 0x385EB0 VA: 0x180385EB0
            get
            {
                return this.GetElement<IControllerTemplateButton>(56);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.wheel2Down
        {
            // RVA: 0x385E30 VA: 0x180385E30
            get
            {
                return this.GetElement<IControllerTemplateButton>(57);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.wheel2Press
        {
            // RVA: 0x385E70 VA: 0x180385E70
            get
            {
                return this.GetElement<IControllerTemplateButton>(58);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton1
        {
            // RVA: 0x385530 VA: 0x180385530
            get
            {
                return this.GetElement<IControllerTemplateButton>(43);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton2
        {
            // RVA: 0x385570 VA: 0x180385570
            get
            {
                return this.GetElement<IControllerTemplateButton>(44);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton3
        {
            // RVA: 0x3855B0 VA: 0x1803855B0
            get
            {
                return this.GetElement<IControllerTemplateButton>(45);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton4
        {
            // RVA: 0x3855F0 VA: 0x1803855F0
            get
            {
                return this.GetElement<IControllerTemplateButton>(46);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton5
        {
            // RVA: 0x385630 VA: 0x180385630
            get
            {
                return this.GetElement<IControllerTemplateButton>(47);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton6
        {
            // RVA: 0x385670 VA: 0x180385670
            get
            {
                return this.GetElement<IControllerTemplateButton>(48);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton7
        {
            // RVA: 0x3856B0 VA: 0x1803856B0
            get
            {
                return this.GetElement<IControllerTemplateButton>(49);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton8
        {
            // RVA: 0x3856F0 VA: 0x1803856F0
            get
            {
                return this.GetElement<IControllerTemplateButton>(50);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton9
        {
            // RVA: 0x385730 VA: 0x180385730
            get
            {
                return this.GetElement<IControllerTemplateButton>(51);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.consoleButton10
        {
            // RVA: 0x3854F0 VA: 0x1803854F0
            get
            {
                return this.GetElement<IControllerTemplateButton>(52);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.mode1
        {
            // RVA: 0x385AB0 VA: 0x180385AB0
            get
            {
                return this.GetElement<IControllerTemplateButton>(61);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.mode2
        {
            // RVA: 0x385AF0 VA: 0x180385AF0
            get
            {
                return this.GetElement<IControllerTemplateButton>(62);
            }
        }
        IControllerTemplateButton IFlightYokeTemplate.mode3
        {
            // RVA: 0x385B30 VA: 0x180385B30
            get
            {
                return this.GetElement<IControllerTemplateButton>(63);
            }
        }
        IControllerTemplateYoke IFlightYokeTemplate.yoke
        {
            // RVA: 0x385EF0 VA: 0x180385EF0
            get
            {
                return this.GetElement<IControllerTemplateYoke>(69);
            }
        }
        IControllerTemplateThrottle IFlightYokeTemplate.lever1
        {
            // RVA: 0x385970 VA: 0x180385970
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(70);
            }
        }
        IControllerTemplateThrottle IFlightYokeTemplate.lever2
        {
            // RVA: 0x3859B0 VA: 0x1803859B0
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(71);
            }
        }
        IControllerTemplateThrottle IFlightYokeTemplate.lever3
        {
            // RVA: 0x3859F0 VA: 0x1803859F0
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(72);
            }
        }
        IControllerTemplateThrottle IFlightYokeTemplate.lever4
        {
            // RVA: 0x385A30 VA: 0x180385A30
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(73);
            }
        }
        IControllerTemplateThrottle IFlightYokeTemplate.lever5
        {
            // RVA: 0x385A70 VA: 0x180385A70
            get
            {
                return this.GetElement<IControllerTemplateThrottle>(74);
            }
        }
        IControllerTemplateHat IFlightYokeTemplate.leftGripHat
        {
            // RVA: 0x3858F0 VA: 0x1803858F0
            get
            {
                return this.GetElement<IControllerTemplateHat>(75);
            }
        }
        IControllerTemplateHat IFlightYokeTemplate.rightGripHat
        {
            // RVA: 0x385CF0 VA: 0x180385CF0
            get
            {
                return this.GetElement<IControllerTemplateHat>(76);
            }
        }
        // RVA: 0x3852E0 VA: 0x1803852E0
        public FlightYokeTemplate(object payload) : base(payload)
        {
        }
        // RVA: 0x385F30 VA: 0x180385F30
        static FlightYokeTemplate()
        {
            Guid guid1 = new Guid("f311fa16-0ccc-41c0-ac4b-50f7100bb8ff");
            FlightYokeTemplate.typeGuid = guid1;
        }
    }
}
