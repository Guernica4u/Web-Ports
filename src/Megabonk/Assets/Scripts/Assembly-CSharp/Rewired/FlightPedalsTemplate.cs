// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5240

using System;

namespace Rewired
{

    public sealed partial class FlightPedalsTemplate : ControllerTemplate, IFlightPedalsTemplate, IControllerTemplate
    {
        public static Guid typeGuid; // static @0x0
        public const int elementId_leftPedal = 0;
        public const int elementId_rightPedal = 1;
        public const int elementId_slide = 2;
        IControllerTemplateAxis IFlightPedalsTemplate.leftPedal
        {
            // RVA: 0x3851B0 VA: 0x1803851B0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(0);
            }
        }
        IControllerTemplateAxis IFlightPedalsTemplate.rightPedal
        {
            // RVA: 0x3851F0 VA: 0x1803851F0
            get
            {
                return this.GetElement<IControllerTemplateAxis>(1);
            }
        }
        IControllerTemplateAxis IFlightPedalsTemplate.slide
        {
            // RVA: 0x385230 VA: 0x180385230
            get
            {
                return this.GetElement<IControllerTemplateAxis>(2);
            }
        }
        // RVA: 0x3852E0 VA: 0x1803852E0
        public FlightPedalsTemplate(object payload) : base(payload)
        {
        }
        // RVA: 0x385270 VA: 0x180385270
        static FlightPedalsTemplate()
        {
            Guid guid1 = new Guid("f6fe76f8-be2a-4db2-b853-9e3652075913");
            FlightPedalsTemplate.typeGuid = guid1;
        }
    }
}
