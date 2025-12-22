using Unity.Entities;
using Unity.NetCode;
using Unity.Collections;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// This system initializes the MobileInputState component on player entities.
    /// On the client, it's set based on the local player's device type.
    /// On the server, it's set based on the RPC data received from clients.
    /// </summary>
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation)]
    public partial struct InitializeMobileStateSystem : ISystem
    {
        private EntityQuery m_PlayerQueryWithoutMobileState;

        public void OnCreate(ref SystemState state)
        {
            m_PlayerQueryWithoutMobileState = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<FirstPersonPlayer>()
                .WithNone<MobileInputState>()
                .Build(state.EntityManager);
            
            state.RequireForUpdate(m_PlayerQueryWithoutMobileState);
        }

        public void OnUpdate(ref SystemState state)
        {
            var ecb = SystemAPI.GetSingletonRW<BeginSimulationEntityCommandBufferSystem.Singleton>()
                .ValueRW.CreateCommandBuffer(state.WorldUnmanaged);

            // Add MobileInputState to any player that doesn't have it
            foreach (var entity in m_PlayerQueryWithoutMobileState.ToEntityArray(Allocator.Temp))
            {
                // Check if this is the local player (has GhostOwnerIsLocal)
                if (state.EntityManager.HasComponent<GhostOwnerIsLocal>(entity))
                {
                    ecb.AddComponent(entity, new MobileInputState 
                    { 
                        IsMobileDevice = InputSystemManager.IsMobileDevice ? (byte)1 : (byte)0 
                    });
                }
                else
                {
                    // Default to non-mobile for remote players until updated
                    ecb.AddComponent(entity, new MobileInputState { IsMobileDevice = 0 });
                }
            }
        }
    }
}
