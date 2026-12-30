using System;
using System.Collections.Generic;
using System.Reflection;

namespace RainbowMage.OverlayPlugin.NetworkProcessors
{
    [AttributeUsage(AttributeTargets.Field)]
    internal abstract class ActorControlPacketAttribute : Attribute
    {
        public bool EmitLogLine { get; }

        protected ActorControlPacketAttribute(bool emitLogLine)
        {
            EmitLogLine = emitLogLine;
        }
    }

    /// <summary>Marks an ActorControl category and enables log line 273 by default.</summary>
    internal sealed class ActorControlAttribute : ActorControlPacketAttribute
    {
        public ActorControlAttribute(bool emitLogLine = true) : base(emitLogLine) { }
    }

    /// <summary>Marks an ActorControlSelf category and enables log line 274 by default.</summary>
    internal sealed class ActorControlSelfAttribute : ActorControlPacketAttribute
    {
        public ActorControlSelfAttribute(bool emitLogLine = true) : base(emitLogLine) { }
    }

    // ActorControl and ActorControlSelf share the same client-side handler.
    // ActorControl carries 4 parameters, while ActorControlSelf carries 8.
    // Some categories use both packet types with identical parameter semantics, e.g.:
    // 0x00C8 ZoneIn:
    //   ActorControl for other players,
    //   ActorControlSelf for the local player.
    // 0x0207 SetCutsceneFlags:
    //   ActorControl when in a party (including the local player),
    //   ActorControlSelf when solo.
    // The distinction appears to depend on how the server distributes the update.

    internal static class LineActorControlCommon
    {
        public static HashSet<Server_ActorControlCategory> GetCategories<TAttribute>() where TAttribute : ActorControlPacketAttribute
        {
            var categories = new HashSet<Server_ActorControlCategory>();
            foreach (var field in typeof(Server_ActorControlCategory).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (field.GetCustomAttribute<TAttribute>()?.EmitLogLine == true)
                    categories.Add((Server_ActorControlCategory)field.GetValue(null));
            }
            return categories;
        }
    }

    public enum Server_ActorControlCategory : ushort
    {
        // Examples omit trailing zeros. IDs, coordinates, angles and sequence numbers may vary.

        /// <summary>
        /// Changes the state of an NPC body part.<br />
        /// · a1: Part index (0–5).<br />
        /// · a2: Part state (0-2), defined by BNpcParts.<br />
        /// · a3: Entity ID used in the part destruction message.<br />
        /// · a4: Whether to display the part destruction message.
        /// </summary>
        /// <remarks>
        /// Titan EX: Wait for Titan to expose the core.<br />
        /// Params: (0, 1, 0x400027AD)
        /// </remarks>
        [ActorControl]
        SetNpcPartState = 0x001E, // 30

        /// <summary>
        /// Updates model state, scale, attributes and animations together.<br />
        /// · a1: ModelState ID. Bit 31 clears existing action timelines first.<br />
        /// · a2: ModelScale ID.<br />
        /// · a3: Attribute values (bits 0–3) and write mask (bits 4–7).<br />
        /// · a4: Animation indices for groups 0 (bits 0–3) and 1 (bits 4–7).
        /// </summary>
        /// <remarks>
        /// Titan EX: Wait for Titan to expose the core.<br />
        /// Params: (0, 0, 0, 1)
        /// </remarks>
        [ActorControl]
        SetModelAppearance = 0x001F, // 31

        /// <summary>
        /// Changes the scale of the actor’s model.<br />
        /// · a1: ModelScale ID. 0 restores the base scale.
        /// </summary>
        /// <remarks>
        /// Snowcloak (Lv 50): Let the Yeti’s breath hit a snowball during the second boss fight.<br />
        /// Params: (0xB)
        /// </remarks>
        [ActorControl]
        SetModelScale = 0x0030, // 48

        /// <summary>
        /// Toggles individual model attributes.<br />
        /// · a1: Attribute values (bits 0–3) and write mask (bits 4–7). Only masked attributes change.
        /// </summary>
        /// <remarks>
        /// E12S: After the first Junction Titan or Junction Shiva (at 33 s).<br />
        /// Params: (0x30) followed by (0x32)
        /// </remarks>
        [ActorControl]
        SetModelAttributes = 0x0031, // 49

        /// <summary>
        /// Selects an animation within a model’s animation group.<br />
        /// · a1: Animation group (0 or 1).<br />
        /// · a2: Animation index within the group.
        /// </summary>
        /// <remarks>
        /// E12S: After the first Junction Titan or Junction Shiva (at 33 s).<br />
        /// Params: (1, 2) for Titan or (1, 3) for Shiva.<br />
        /// <br />
        /// The Lunar Subterrane (Lv 90): The staves during Ruinous Confluence.<br />
        /// Params: (1, 0) on the first cast and (1, 1) on the second.
        /// </remarks>
        [ActorControl]
        SetAnimationState = 0x003E, // 62

        /// <summary>
        /// Changes the model state and updates its animation timeline.<br />
        /// · a1: ModelState ID.
        /// </summary>
        /// <remarks>
        /// Amaurot (Lv 80): The two Amaurotines knocked down by the meteor on the right at the entrance.<br />
        /// Params: (0)
        /// </remarks>
        [ActorControl]
        SetModelState = 0x003F, // 63

        /// <summary>
        /// Plays a visual effect at a fixed position.<br />
        /// · a1: VFX ID.<br />
        /// · a2: Encoded X.<br />
        /// · a3: Encoded Y.<br />
        /// · a4: Encoded Z.<br />
        /// · a5: Stop timer / ms.<br />
        /// · a6: Associated actor ID, 0xE0000000 for none.
        /// </summary>
        /// <remarks>
        /// Toto-Rak (Lv 24): Watch for the web after the final boss casts Sticky Web (0x2BA, at 28 s).<br />
        /// Params: (0xB3, 0x9BB8, 0x7AF8, 0x6D2A, 0xBB8, 0xE0000000)
        /// </remarks>
        [ActorControlSelf]
        PositionVFX = 0x00B7, // 183

        /// <summary>
        /// Plays a visual effect between two objects or on a single object.<br />
        /// · a1: VFX ID.<br />
        /// · a2: Source entity ID.<br />
        /// · a3: Target entity ID. May match the source.<br />
        /// · a4: Stop timer / ms.
        /// </summary>
        /// <remarks>
        /// Amaurot (Lv 80): The monster at the entrance vanish in purple VFX after the meteor lands.<br />
        /// Params: (0x2EB, 0x40005CDF, 0x40005CDF)
        /// </remarks>
        [ActorControl]
        TargetVFX = 0x00B8, // 184

        /// <summary>
        /// Launches the actor toward a specified position.<br />
        /// · a1: Encoded X (high 16 bits) and Y (low 16 bits).<br />
        /// · a2: Encoded Z (low 16 bits).<br />
        /// · a3: GimmickJump ID (low 8 bits) and movement flag (bit 16).<br />
        /// · a4: Movement acknowledgement sequence number.
        /// </summary>
        /// <remarks>
        /// Gold Saucer: Ride a fountain to the upper floor.<br />
        /// Params: (0x8B5481A9, 0x76F6, 0x1, 0x7A1)
        /// </remarks>
        [ActorControl]
        GimmickJump = 0x00DC, // 220

        /// <summary>
        /// Plays an action timeline and moves a remote actor.<br />
        /// · a1: Encoded X (high 16 bits) and Y (height, low 16 bits).<br />
        /// · a2: Encoded Z (high 16 bits) and heading (low 16 bits).<br />
        /// · a3: ActionTimelineMove ID (low 8 bits). ID 1 uses the encoded position as the destination.<br />
        /// · a4: ActionTimeline ID (low 16 bits).
        /// </summary>
        /// <remarks>
        /// E12S: Another player sliding on the ice.<br />
        /// Params: (0x81258999, 0x759DD7C5, 1, 0xECC)
        /// </remarks>
        [ActorControl]
        PlayRemoteTimelineMove = 0x00DF, // 223

        /// <summary>
        /// Knocks the local player back in an absolute direction.<br />
        /// · a1: Encoded direction (low 16 bits).<br />
        /// · a2: Distance / m * 10000.<br />
        /// · a3: Duration / s * 10000.
        /// </summary>
        /// <remarks>
        /// E4S: Get knocked back after Titan casts Geocrush (0x4113, at 68 s).<br />
        /// Params: (0xA68F, 0x493E0, 0x2710) -> (54.23°, 30 m, 1 s)
        /// </remarks>
        [ActorControlSelf]
        KnockBack = 0x00E1, // 225

        /// <summary>
        /// Warps the actor to a specified position and heading with an animation.<br />
        /// · a1: Encoded X (high 16 bits) and Y (height, low 16 bits).<br />
        /// · a2: Encoded Z (high 16 bits) and heading (low 16 bits).<br />
        /// · a3: ActionTimeline ID (low 16 bits), camera auto-rotation suppression (bit 16) and deferred movement (bit 17).<br />
        /// · a4: Movement acknowledgement sequence number.
        /// </summary>
        /// <remarks>
        /// P12N: Polyhedra warp to the edge after Paradeigma (at 48 s).<br />
        /// Params: (0x8FFF7FFF, 0x8B84D7F4, 0x20C8B, 0x19)
        /// </remarks>
        [ActorControl]
        WarpWithAnimation = 0x00F1, // 241

        /// <summary>
        /// Plays an action timeline on the actor.<br />
        /// · a1: ActionTimeline ID.
        /// </summary>
        /// <remarks>
        /// Amaurot (Lv 80): The two Amaurotines on the right stop and recoil at the entrance.<br />
        /// Params: (0x2D9)
        /// </remarks>
        [ActorControl]
        PlayActionTimeline = 0x0197, // 407

        /// <summary>
        /// Plays an animation on an event object.<br />
        /// · a1: Animation ID (low 16 bits).<br />
        /// · a2: Animation state (low 16 bits).
        /// </summary>
        /// <remarks>
        /// A6N: The metal door rotating at the entrance.<br />
        /// Params: (4, 8)
        /// </remarks>
        [ActorControl]
        EObjAnimation = 0x19D, // 413

        /// <summary>
        /// Updates the player's online status icon.<br />
        /// · a1: OnlineStatus ID.
        /// </summary>
        /// <remarks>
        /// Amaurot: Enter the duty and skip the opening cutscene.<br />
        /// Params: (0xF) for Viewing Cutscene, then (0x2B) for In Duty.
        /// </remarks>
        [ActorControl(false)]
        StatusUpdate = 0x01F8, // 504

        /// <summary>
        /// Displays a log message using the source and target actors.<br />
        /// · a1: LogMessage ID.<br />
        /// · a2: Target entity ID.<br />
        /// · a3–a6: Message params.
        /// </summary>
        /// <remarks>
        /// Open a treasure coffer containing a Windswept Shamshir and a Windswept Shield.<br />
        /// Params: (0x4D0, 0, 0x93E0) and (0x4D0, 0, 0x93F3)<br />
        /// <br />
        /// Gold Saucer: Sell Triple Triad cards for 800 MGP.<br />
        /// Params: (0x129D, 0, 0x320)<br />
        /// <br />
        /// Eureka: Die while Spirit of the Remembered is active.<br />
        /// Params: (0x236D, 0, 0x669)
        /// </remarks>
        [ActorControlSelf]
        ShowSourceTargetMessage = 0x020F, // 527

        /// <summary>
        /// Displays a log message using the local player as the source.<br />
        /// · a1: LogMessage ID.<br />
        /// · a2: Target entity ID.<br />
        /// · a3–a6: Message parameters.
        /// </summary>
        /// <remarks>
        /// Gold Saucer: Earn 15 MGP from a minigame.<br />
        /// Params: (0x129D, 0x10001234, 0xF)
        /// </remarks>
        [ActorControlSelf]
        ShowLocalSourceTargetMessage = 0x0210, // 528

        /// <summary>
        /// Interrupts a cast through an interrupt action such as Interject or Head Graze.<br />
        /// · a1: Interrupted action ID.<br />
        /// · a2: Interrupted cast bar display duration / s.<br />
        /// · a3: Entity ID of the interrupting actor.
        /// </summary>
        /// <remarks>
        /// Haukke Manor (Lv 28): Use Interject on the first boss Manor Claviger's Void Fire II (0x357).<br />
        /// Params: (0x357, 2, 0x10001234)
        /// </remarks>
        [ActorControl]
        InterruptActionCast = 0x05F2, // 1522

        /// <summary>
        /// Displays battle dialogue during a duty.<br />
        /// · a1: Whether to hide the speaker's name.<br />
        /// · a2: Text index resolved by the content director.<br />
        /// · a3: Display duration / ms.
        /// </summary>
        [ActorControl]
        ShowContentBattleTalk = 0x0834, // 2100

        // Note that these names are used directly as strings in `LineFateControl`
        // Changing them will necessitate updating the logic in that class
        [ActorControlSelf(false)]
        FateAdd = 0x0942, // 2370, technically "RefreshFateObjects"
        [ActorControlSelf(false)]
        FateRemove = 0x0935, // 2357
        [ActorControlSelf(false)]
        FateUpdate = 0x093C, // 2364
    }
}
