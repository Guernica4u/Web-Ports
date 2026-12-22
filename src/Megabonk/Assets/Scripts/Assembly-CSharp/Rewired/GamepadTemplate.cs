// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5236

using System;

namespace Rewired
{

    public sealed partial class GamepadTemplate : ControllerTemplate, IGamepadTemplate, IControllerTemplate
    {
        public static Guid typeGuid; // static @0x0
        public const int elementId_leftStickX = 0;
        public const int elementId_leftStickY = 1;
        public const int elementId_rightStickX = 2;
        public const int elementId_rightStickY = 3;
        public const int elementId_actionBottomRow1 = 4;
        public const int elementId_a = 4;
        public const int elementId_actionBottomRow2 = 5;
        public const int elementId_b = 5;
        public const int elementId_actionBottomRow3 = 6;
        public const int elementId_c = 6;
        public const int elementId_actionTopRow1 = 7;
        public const int elementId_x = 7;
        public const int elementId_actionTopRow2 = 8;
        public const int elementId_y = 8;
        public const int elementId_actionTopRow3 = 9;
        public const int elementId_z = 9;
        public const int elementId_leftShoulder1 = 10;
        public const int elementId_leftBumper = 10;
        public const int elementId_leftShoulder2 = 11;
        public const int elementId_leftTrigger = 11;
        public const int elementId_rightShoulder1 = 12;
        public const int elementId_rightBumper = 12;
        public const int elementId_rightShoulder2 = 13;
        public const int elementId_rightTrigger = 13;
        public const int elementId_center1 = 14;
        public const int elementId_back = 14;
        public const int elementId_center2 = 15;
        public const int elementId_start = 15;
        public const int elementId_center3 = 16;
        public const int elementId_guide = 16;
        public const int elementId_leftStickButton = 17;
        public const int elementId_rightStickButton = 18;
        public const int elementId_dPadUp = 19;
        public const int elementId_dPadRight = 20;
        public const int elementId_dPadDown = 21;
        public const int elementId_dPadLeft = 22;
        public const int elementId_leftStick = 23;
        public const int elementId_rightStick = 24;
        public const int elementId_dPad = 25;
        IControllerTemplateButton IGamepadTemplate.actionBottomRow1
        {
            // RVA: 0x385FE0 VA: 0x180385FE0
            get
            {
                return this.GetElement<IControllerTemplateButton>(4);
            }
        }
        IControllerTemplateButton IGamepadTemplate.a
        {
            // RVA: 0x385FA0 VA: 0x180385FA0
            get
            {
                return this.GetElement<IControllerTemplateButton>(4);
            }
        }
        IControllerTemplateButton IGamepadTemplate.actionBottomRow2
        {
            // RVA: 0x386020 VA: 0x180386020
            get
            {
                return this.GetElement<IControllerTemplateButton>(5);
            }
        }
        IControllerTemplateButton IGamepadTemplate.b
        {
            // RVA: 0x386160 VA: 0x180386160
            get
            {
                return this.GetElement<IControllerTemplateButton>(5);
            }
        }
        IControllerTemplateButton IGamepadTemplate.actionBottomRow3
        {
            // RVA: 0x386060 VA: 0x180386060
            get
            {
                return this.GetElement<IControllerTemplateButton>(6);
            }
        }
        IControllerTemplateButton IGamepadTemplate.c
        {
            // RVA: 0x3861E0 VA: 0x1803861E0
            get
            {
                return this.GetElement<IControllerTemplateButton>(6);
            }
        }
        IControllerTemplateButton IGamepadTemplate.actionTopRow1
        {
            // RVA: 0x3860A0 VA: 0x1803860A0
            get
            {
                return this.GetElement<IControllerTemplateButton>(7);
            }
        }
        IControllerTemplateButton IGamepadTemplate.x
        {
            // RVA: 0x386620 VA: 0x180386620
            get
            {
                return this.GetElement<IControllerTemplateButton>(7);
            }
        }
        IControllerTemplateButton IGamepadTemplate.actionTopRow2
        {
            // RVA: 0x3860E0 VA: 0x1803860E0
            get
            {
                return this.GetElement<IControllerTemplateButton>(8);
            }
        }
        IControllerTemplateButton IGamepadTemplate.y
        {
            // RVA: 0x386660 VA: 0x180386660
            get
            {
                return this.GetElement<IControllerTemplateButton>(8);
            }
        }
        IControllerTemplateButton IGamepadTemplate.actionTopRow3
        {
            // RVA: 0x386120 VA: 0x180386120
            get
            {
                return this.GetElement<IControllerTemplateButton>(9);
            }
        }
        IControllerTemplateButton IGamepadTemplate.z
        {
            // RVA: 0x3866A0 VA: 0x1803866A0
            get
            {
                return this.GetElement<IControllerTemplateButton>(9);
            }
        }
        IControllerTemplateButton IGamepadTemplate.leftShoulder1
        {
            // RVA: 0x3863A0 VA: 0x1803863A0
            get
            {
                return this.GetElement<IControllerTemplateButton>(10);
            }
        }
        IControllerTemplateButton IGamepadTemplate.leftBumper
        {
            // RVA: 0x386360 VA: 0x180386360
            get
            {
                return this.GetElement<IControllerTemplateButton>(10);
            }
        }
        IControllerTemplateAxis IGamepadTemplate.leftShoulder2
        {
            // RVA: 0x3863E0 VA: 0x1803863E0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(11);
            }
        }
        IControllerTemplateAxis IGamepadTemplate.leftTrigger
        {
            // RVA: 0x386460 VA: 0x180386460
            get
            {
                return this.GetElement<IControllerTemplateAxis>(11);
            }
        }
        IControllerTemplateButton IGamepadTemplate.rightShoulder1
        {
            // RVA: 0x3864E0 VA: 0x1803864E0
            get
            {
                return this.GetElement<IControllerTemplateButton>(12);
            }
        }
        IControllerTemplateButton IGamepadTemplate.rightBumper
        {
            // RVA: 0x3864A0 VA: 0x1803864A0
            get
            {
                return this.GetElement<IControllerTemplateButton>(12);
            }
        }
        IControllerTemplateAxis IGamepadTemplate.rightShoulder2
        {
            // RVA: 0x386520 VA: 0x180386520
            get
            {
                return this.GetElement<IControllerTemplateAxis>(13);
            }
        }
        IControllerTemplateAxis IGamepadTemplate.rightTrigger
        {
            // RVA: 0x3865A0 VA: 0x1803865A0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(13);
            }
        }
        IControllerTemplateButton IGamepadTemplate.center1
        {
            // RVA: 0x386220 VA: 0x180386220
            get
            {
                return this.GetElement<IControllerTemplateButton>(14);
            }
        }
        IControllerTemplateButton IGamepadTemplate.back
        {
            // RVA: 0x3861A0 VA: 0x1803861A0
            get
            {
                return this.GetElement<IControllerTemplateButton>(14);
            }
        }
        IControllerTemplateButton IGamepadTemplate.center2
        {
            // RVA: 0x386260 VA: 0x180386260
            get
            {
                return this.GetElement<IControllerTemplateButton>(15);
            }
        }
        IControllerTemplateButton IGamepadTemplate.start
        {
            // RVA: 0x3865E0 VA: 0x1803865E0
            get
            {
                return this.GetElement<IControllerTemplateButton>(15);
            }
        }
        IControllerTemplateButton IGamepadTemplate.center3
        {
            // RVA: 0x3862A0 VA: 0x1803862A0
            get
            {
                return this.GetElement<IControllerTemplateButton>(16);
            }
        }
        IControllerTemplateButton IGamepadTemplate.guide
        {
            // RVA: 0x386320 VA: 0x180386320
            get
            {
                return this.GetElement<IControllerTemplateButton>(16);
            }
        }
        IControllerTemplateThumbStick IGamepadTemplate.leftStick
        {
            // RVA: 0x386420 VA: 0x180386420
            get
            {
                return this.GetElement<IControllerTemplateThumbStick>(23);
            }
        }
        IControllerTemplateThumbStick IGamepadTemplate.rightStick
        {
            // RVA: 0x386560 VA: 0x180386560
            get
            {
                return this.GetElement<IControllerTemplateThumbStick>(24);
            }
        }
        IControllerTemplateDPad IGamepadTemplate.dPad
        {
            // RVA: 0x3862E0 VA: 0x1803862E0
            get
            {
                return this.GetElement<IControllerTemplateDPad>(25);
            }
        }
        // RVA: 0x3852E0 VA: 0x1803852E0
        public GamepadTemplate(object payload) : base(payload)
        {
        }
        // RVA: 0x3866E0 VA: 0x1803866E0
        static GamepadTemplate()
        {
            Guid guid1 = new Guid("83b427e4-086f-47f3-bb06-be266abd1ca5");
            GamepadTemplate.typeGuid = guid1;
        }
    }
}
