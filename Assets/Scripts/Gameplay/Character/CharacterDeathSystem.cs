using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(ProjectilePredictionUpdateGroup))]
    [BurstCompile]
    public partial struct CharacterDeathServerSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<GameResources>();
            state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<Health, FirstPersonCharacterComponent>().WithDisabled<DelayedDespawn>().Build());
            state.RequireForUpdate<GameplayMaps>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            CharacterDeathServerJob serverJob = new CharacterDeathServerJob
            {
                Ecb = SystemAPI.GetSingletonRW<BeginSimulationEntityCommandBufferSystem.Singleton>().ValueRW
                    .CreateCommandBuffer(state.WorldUnmanaged),
                RespawnTime = SystemAPI.GetSingleton<GameResources>().RespawnTime,
                GameplayMaps = SystemAPI.GetSingletonBuffer<GameplayMaps>(),
                DelayedDespawnLookup = SystemAPI.GetComponentLookup<DelayedDespawn>(),
            };
            state.Dependency = serverJob.Schedule(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(Simulate))]
        [WithDisabled(typeof(DelayedDespawn))]
        public partial struct CharacterDeathServerJob : IJobEntity
        {
            public EntityCommandBuffer Ecb;
            public float RespawnTime;

            [ReadOnly]
            public DynamicBuffer<GameplayMaps> GameplayMaps;

            public ComponentLookup<DelayedDespawn> DelayedDespawnLookup;

            void Execute(Entity entity, in FirstPersonCharacterComponent character, in Health health,
                in GhostOwner ghostOwner)
            {
                if (health.IsDead())
                {
                    var map = GameplayMaps[ghostOwner.NetworkId];
                    if (map.ConnectionEntity != Entity.Null)
                    {
                        // Set up the server to perform local respawn for this client
                        Entity spawnCharacterRequestEntity = Ecb.CreateEntity();
                        Ecb.AddComponent(spawnCharacterRequestEntity,
                            new SpawnCharacter { ClientEntity = map.ConnectionEntity, Delay = RespawnTime });
                    }

                    // Activate delayed despawn
                    DelayedDespawnLookup.SetComponentEnabled(entity, true);
                }
            }
        }
    }

    /// <summary>
    /// Tracks kills for the leaderboard when a character dies.
    /// Runs server-side only and is not Burst-compiled to allow calling LeaderboardService.
    /// </summary>
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(CharacterDeathServerSystem))]
    public partial struct LeaderboardKillTrackerSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate(SystemAPI.QueryBuilder()
                .WithAll<Health, FirstPersonCharacterComponent, LastDamageSource, DelayedDespawn>()
                .Build());
        }

        public void OnUpdate(ref SystemState state)
        {
            var firstPersonPlayerLookup = SystemAPI.GetComponentLookup<FirstPersonPlayer>(true);
            var gameplayMapsBuffer = SystemAPI.GetSingletonBuffer<GameplayMaps>();

            foreach (var (health, character, damageSource, entity) in SystemAPI.Query<RefRO<Health>, RefRO<FirstPersonCharacterComponent>, RefRO<LastDamageSource>>()
                .WithAll<DelayedDespawn>()
                .WithEntityAccess())
            {
                // Only process once when the character just died
                if (health.ValueRO.IsDead() && character.ValueRO.HasProcessedDeath == 0)
                {
                    uint killerNetworkId = damageSource.ValueRO.SourceNetworkId;
                    Debug.Log($"[LEADERBOARD] Character {entity} died. Killer NetworkId: {killerNetworkId}, WeaponEntity: {damageSource.ValueRO.WeaponEntity}, Buffer length: {gameplayMapsBuffer.Length}");
                    
                    // Check if NetworkId is 0 (which is invalid)
                    if (killerNetworkId == 0)
                    {
                        Debug.LogWarning($"[LEADERBOARD] Killer NetworkId is 0 (invalid). Weapon entity may not have GhostOwner component set.");
                        continue;
                    }
                    
                    // Try to find the player entity by NetworkId from GameplayMaps
                    if (killerNetworkId < gameplayMapsBuffer.Length)
                    {
                        var playerMap = gameplayMapsBuffer[(int)killerNetworkId];
                        Debug.Log($"[LEADERBOARD] PlayerMap for NetworkId {killerNetworkId}: ConnectionEntity={playerMap.ConnectionEntity}, FirstPersonPlayersEntity={playerMap.FirstPersonPlayersEntity}, CharacterControllerEntity={playerMap.CharacterControllerEntity}");
                        
                        if (playerMap.FirstPersonPlayersEntity != Entity.Null)
                        {
                            if (firstPersonPlayerLookup.HasComponent(playerMap.FirstPersonPlayersEntity))
                            {
                                var killer = firstPersonPlayerLookup[playerMap.FirstPersonPlayersEntity];
                                string killerName = killer.Name.ToString();

                                // Increment server-side kill count (ghost-synced to all clients)
                                killer.KillCount += 1;
                                SystemAPI.SetComponent(playerMap.FirstPersonPlayersEntity, killer);

                                if (!string.IsNullOrWhiteSpace(killerName))
                                {
                                    Debug.Log($"[LEADERBOARD] ✓ {killerName} got a kill! (NetworkId: {killerNetworkId}) Count={killer.KillCount}");
                                }
                                else
                                {
                                    Debug.LogWarning($"[LEADERBOARD] Killer name was empty for NetworkId {killerNetworkId}!");
                                }
                            }
                            else
                            {
                                Debug.LogError($"[LEADERBOARD] FirstPersonPlayersEntity {playerMap.FirstPersonPlayersEntity} doesn't have FirstPersonPlayer component!");
                            }
                        }
                        else
                        {
                            Debug.LogError($"[LEADERBOARD] FirstPersonPlayersEntity is null for NetworkId {killerNetworkId}! GameplayMaps may not be initialized correctly.");
                        }
                    }
                    else
                    {
                        Debug.LogError($"[LEADERBOARD] Killer NetworkId {killerNetworkId} is out of bounds (buffer length: {gameplayMapsBuffer.Length})");
                    }
                }
            }
        }
    }

    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [BurstCompile]
    public partial struct CharacterDeathClientSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<FirstPersonCharacterComponent, DelayedDespawn>().Build());
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            CharacterDeathClientJob job = new CharacterDeathClientJob
            {
                Ecb = SystemAPI.GetSingletonRW<BeginSimulationEntityCommandBufferSystem.Singleton>().ValueRW
                    .CreateCommandBuffer(state.WorldUnmanaged),
                LocalToWorldLookup = SystemAPI.GetComponentLookup<LocalToWorld>(true),
            };
            state.Dependency = job.Schedule(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(FirstPersonCharacterComponent), typeof(DelayedDespawn))]
        public partial struct CharacterDeathClientJob : IJobEntity
        {
            public EntityCommandBuffer Ecb;
            [ReadOnly]
            public ComponentLookup<LocalToWorld> LocalToWorldLookup;

            void Execute(ref FirstPersonCharacterComponent character, ref VfxAttributeSettings vfxAttributeSettings)
            {
                if (character.HasProcessedDeath == 0)
                {
                    if (LocalToWorldLookup.TryGetComponent(character.DeathVfxSpawnPoint, out LocalToWorld deathVfxLtW))
                    {
                        Entity spawnVfxDeathRequestEntity = Ecb.CreateEntity();
                        Ecb.AddComponent(spawnVfxDeathRequestEntity,
                            new VfxHitRequest()
                        {
                            VfxHitType = VfxType.Death,
                            LowCount = vfxAttributeSettings.LowVfxSpawnCount,
                            MidCount = vfxAttributeSettings.MidVfxSpawnCount,
                            HighCount = vfxAttributeSettings.HighVfxSpawnCount,
                            Position = deathVfxLtW.Position,
                            HitNormal = new float3(0, 1, 0),
                        });
                    }

                    character.HasProcessedDeath = 1;
                }
            }
        }
    }
}
