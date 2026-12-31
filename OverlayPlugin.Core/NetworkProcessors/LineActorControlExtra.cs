using System;
using System.Collections.Generic;
using RainbowMage.OverlayPlugin.NetworkProcessors.PacketHelper;

namespace RainbowMage.OverlayPlugin.NetworkProcessors
{
    class LineActorControlExtra : LineBaseSubMachina<LineActorControlExtra.ActorControlExtraPacket>
    {
        public const uint LogFileLineID = 273;
        public const string LogLineName = "ActorControlExtra";
        public const string MachinaPacketName = "ActorControl";

        private static readonly HashSet<Server_ActorControlCategory> AllowedActorControlCategories =
            LineActorControlCommon.GetCategories<ActorControlAttribute>();

        internal class ActorControlExtraPacket : MachinaPacketWrapper
        {
            public override string ToString(long epoch, uint ActorID)
            {
                var category = Get<Server_ActorControlCategory>("category");

                if (!AllowedActorControlCategories.Contains(category)) return null;

                var param1 = Get<UInt32>("param1");
                var param2 = Get<UInt32>("param2");
                var param3 = Get<UInt32>("param3");
                var param4 = Get<UInt32>("param4");

                return $"{ActorID:X8}|{(ushort)category:X4}|{param1:X}|{param2:X}|{param3:X}|{param4:X}";
            }
        }
        public LineActorControlExtra(TinyIoCContainer container)
            : base(container, LogFileLineID, LogLineName, MachinaPacketName) { }
    }
}