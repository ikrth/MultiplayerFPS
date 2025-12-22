using Unity.Entities;
using Unity.NetCode;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// Component that tracks if a player is connected from a mobile device.
    /// This is used to determine which UI controls to display and how to handle input.
    /// </summary>
    [GhostComponent]
    public struct MobileInputState : IComponentData
    {
        /// <summary>
        /// True if this player is on a mobile platform (Android/iOS)
        /// </summary>
        [GhostField]
        public byte IsMobileDevice;

        public bool IsMobile => IsMobileDevice != 0;
    }

    /// <summary>
    /// Client-side component to store local player's mobile status.
    /// This is synced from the client world to other players' ghost entities.
    /// </summary>
    public struct LocalPlayerMobileState : IComponentData
    {
        public bool IsMobileDevice;
    }
}
