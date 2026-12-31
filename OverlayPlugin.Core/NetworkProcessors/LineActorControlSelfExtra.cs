using System;
using System.Collections.Generic;
using RainbowMage.OverlayPlugin.NetworkProcessors.PacketHelper;

namespace RainbowMage.OverlayPlugin.NetworkProcessors
{
    class LineActorControlSelfExtra : LineBaseSubMachina<LineActorControlSelfExtra.ActorControlSelfExtraPacket>
    {
        public const uint LogFileLineID = 274;
        public const string LogLineName = "ActorControlSelfExtra";
        public const string MachinaPacketName = "ActorControlSelf";

        private static readonly HashSet<Server_ActorControlCategory> AllowedActorControlCategories =
            LineActorControlCommon.GetCategories<ActorControlSelfAttribute>();

        internal class ActorControlSelfExtraPacket : MachinaPacketWrapper
        {
            public override string ToString(long epoch, uint ActorID)
            {
                var category = Get<Server_ActorControlCategory>("category");

                if (!AllowedActorControlCategories.Contains(category)) return null;

                var param1 = Get<UInt32>("param1");
                var param2 = Get<UInt32>("param2");
                var param3 = Get<UInt32>("param3");
                var param4 = Get<UInt32>("param4");
                var param5 = Get<UInt32>("param5");
                var param6 = Get<UInt32>("param6");

                return $"{ActorID:X8}|{(ushort)category:X4}|{param1:X}|{param2:X}|{param3:X}|{param4:X}|{param5:X}|{param6:X}";
            }
        }
        public LineActorControlSelfExtra(TinyIoCContainer container)
            : base(container, LogFileLineID, LogLineName, MachinaPacketName) { }
    }
}