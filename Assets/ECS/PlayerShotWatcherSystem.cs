using Unity.Entities;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    // Remove BurstCompile because we are accessing a MonoBehaviour
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial struct PlayerShotWatcherSystem : ISystem
    {
        public void OnUpdate(ref SystemState state)
        {
            
            UnityEngine.Debug.Log("PlayerShotWatcherSystem is running");

            // Get the ScoreManager instance from the scene
            ScoreManager scoreManager = ScoreManager.Instance;
            if (scoreManager == null) return; // Safety check

            // Loop through all BaseWeapon components in the ECS world
            foreach (var (baseWeapon, entity) in SystemAPI.Query<RefRW<BaseWeapon>>().WithEntityAccess())
            {
                // Calculate how many new shots were fired since last frame
                uint newShots = baseWeapon.ValueRO.TotalShotsCount - baseWeapon.ValueRO.LastVisualTotalShotsCount;

                if (newShots > 0)
                {
                    // Increment the player's score by the number of new shots
                    scoreManager.AddScore((int)newShots);

                    // Update the last processed shot count
                    baseWeapon.ValueRW.LastVisualTotalShotsCount = baseWeapon.ValueRO.TotalShotsCount;
                }
            }
        }
    }
}
