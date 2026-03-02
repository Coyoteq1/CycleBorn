using Il2CppInterop.Runtime;
using blueluck.Commands.Converter;
using ProjectM;
using ProjectM.Behaviours;
using ProjectM.CastleBuilding;
using ProjectM.Network;
using ProjectM.Shared;
using ProjectM.Tiles;
using Stunlock.Core;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using VampireCommandFramework;

namespace blueluck.Commands
{
    [CommandGroup("blueglow", "blueglow")]
    
    class BlueGlowCommands
    {
        [Command("add", description: "Adds a blue glow to tile you are looking at", adminOnly: true, usage: ".blueglow add")]
        public static void AddBlueGlowTile(ChatCommandContext ctx, FoundGlow glow)
        {
            var aimPos = ctx.Event.SenderCharacterEntity.Read<EntityAimData>().AimPosition;
            var closest = Helper.FindClosestTilePosition(aimPos);

            Core.GlowService.AddGlow(ctx.Event.SenderUserEntity, closest, glow.prefab);

            ctx.Reply($"Added <color=cyan>blue glow</color> <color=yellow>{glow.name}</color> to tile <color=white>{closest.Read<PrefabGUID>().LookupName()}</color>");
        }

        [Command("remove", description: "Removes a blue glow from tile you are looking at", adminOnly: true)]
        public static void RemoveBlueGlowTile(ChatCommandContext ctx, FoundGlow glow)
        {
            var aimPos = ctx.Event.SenderCharacterEntity.Read<EntityAimData>().AimPosition;
            var closest = Helper.FindClosestTilePosition(aimPos);
            
            if(Core.GlowService.RemoveGlow(closest, glow.prefab))
                ctx.Reply($"Removed <color=cyan>blue glow</color> <color=yellow>{glow.name}</color> from tile <color=white>{closest.Read<PrefabGUID>().LookupName()}</color>");
            else
                ctx.Reply($"Blue glow <color=yellow>{glow.name}</color> not found on tile <color=white>{closest.Read<PrefabGUID>().LookupName()}</color>");
        }

        [Command("list", description: "Lists all available blue glow choices", adminOnly: true)]
        public static void ListBlueGlows(ChatCommandContext ctx)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Available blue glow choices:");
            foreach (var (glowName, prefab) in Core.GlowService.ListGlowChoices())
            {
                var nextLine = $"<color=cyan>{glowName}</color> - <color=white>{prefab.LookupName()}</color>";
                if (sb.Length + nextLine.Length > Core.MAX_REPLY_LENGTH)
                {
                    ctx.Reply(sb.ToString());
                    sb.Clear();
                }
                sb.AppendLine(nextLine);
            }
            ctx.Reply(sb.ToString());
        }

        [Command("new", description: "Creates a new blue glow with specified buff and name", adminOnly: true)]
        public static void AddNewBlueGlow(ChatCommandContext ctx, FoundBuff buff, string name)
        {
            Core.GlowService.AddNewGlowChoice(buff.prefabGuid, $"{name} (Blue)");
            ctx.Reply($"Added <color=cyan>blue glow</color> choice <color=yellow>{name}</color> of buff <color=white>{buff.name}</color>");
        }

        [Command("delete", description: "Deletes a blue glow choice", adminOnly: true)]
        public static void DeleteBlueGlow(ChatCommandContext ctx, string name)
        {
            if(Core.GlowService.RemoveGlowChoice($"{name} (Blue)"))
                ctx.Reply($"Deleted <color=cyan>blue glow</color> choice <color=yellow>{name}</color>");
            else
                ctx.Reply($"Blue glow choice <color=yellow>{name}</color> not found");
        }

        [Command("check", description: "Checks the blue glows of tile you are looking at", adminOnly: true)]
        public static void CheckBlueGlowTile(ChatCommandContext ctx)
        {
            var aimPos = ctx.Event.SenderCharacterEntity.Read<EntityAimData>().AimPosition;
            var closest = Helper.FindClosestTilePosition(aimPos, ignoreFloors: true);

            var glowsOnTarget = Core.GlowService.ListGlows(closest);

            if (glowsOnTarget.Any())
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Tile <color=white>{closest.Read<PrefabGUID>().LookupName()}</color> has the following <color=cyan>blue glows</color>:");
                foreach (var glow in glowsOnTarget)
                {
                    var nextLine = $"<color=cyan>{glow}</color>";
                    if (sb.Length + nextLine.Length > Core.MAX_REPLY_LENGTH)
                    {
                        ctx.Reply(sb.ToString());
                        sb.Clear();
                    }
                    sb.AppendLine(nextLine);
                }
                ctx.Reply(sb.ToString());
            }
            else
            {
                ctx.Reply($"Tile {closest.Read<PrefabGUID>().LookupName()} has no <color=cyan>blue glows</color>");
                if (closest.Has<BuffBuffer>())
                {
                    var buffs = Core.EntityManager.GetBuffer<BuffBuffer>(closest);
                    foreach (var buff in buffs)
                    {
                        ctx.Reply($"Does have buff <color=cyan>{buff.PrefabGuid.LookupName()}</color> - <color=white>{buff.PrefabGuid._Value}</color>");
                    }
                }
            }
        }

        [Command("library", description: "Spawns a library of all blue glows for you to look at", adminOnly: true)]
        public static void SpawnBlueGlowLibrary(ChatCommandContext ctx)
        {
            if (Core.ConfigSettings.FreeBuildDisabled)
            {
                ctx.Reply("Blue Glow Library is disabled in config and has to be manually edited to be reenabled");
                return;
            }

            ctx.Reply("Spawning <color=cyan>blue glow</color> library with amazing custom effects...");
            
            // Enhanced spawning with blue-themed patterns
            Core.StartCoroutine(SpawnBlueGlowLibrary(ctx, new float3(-2657.5f, 10f, -987.5f)));
        }

        [Command("pattern", description: "Spawns blue glows in amazing patterns", adminOnly: true)]
        public static void SpawnBlueGlowPattern(ChatCommandContext ctx, string patternName)
        {
            if (Core.ConfigSettings.FreeBuildDisabled)
            {
                ctx.Reply("Blue Glow patterns are disabled in config");
                return;
            }

            ctx.Reply($"Spawning <color=cyan>blue glow</color> pattern: <color=yellow>{patternName}</color>");
            
            switch (patternName.ToLower())
            {
                case "spiral":
                    SpawnSpiralPattern(ctx);
                    break;
                case "circle":
                    SpawnCirclePattern(ctx);
                    break;
                case "star":
                    SpawnStarPattern(ctx);
                    break;
                case "heart":
                    SpawnHeartPattern(ctx);
                    break;
                case "wave":
                    SpawnWavePattern(ctx);
                    break;
                case "infinity":
                    SpawnInfinityPattern(ctx);
                    break;
                case "random":
                    SpawnRandomPattern(ctx);
                    break;
                default:
                    ctx.Reply($"Unknown pattern: <color=yellow>{patternName}</color>. Available: spiral, circle, star, heart, wave, infinity, random");
                    break;
            }
        }

        [Command("clear", description: "Removes all blue glows in radius", adminOnly: true)]
        public static void ClearBlueGlows(ChatCommandContext ctx, float radius)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            var tiles = Helper.GetAllEntitiesInRadius<TileModel>(userPos.xz, radius);
            int removedCount = 0;

            foreach (var tile in tiles)
            {
                var glows = Core.GlowService.ListGlows(tile);
                foreach (var glow in glows)
                {
                    if (Core.GlowService.RemoveGlow(tile, glow))
                    removedCount++;
                }
            }

            ctx.Reply($"Removed <color=cyan>{removedCount}</color> blue glows in <color=yellow>{radius}</color> radius");
        }

        private static IEnumerator SpawnBlueGlowLibrary(ChatCommandContext ctx, float3 position)
        {
            var waitLength = new WaitForSeconds(0.02f);
            
            // Spawn enhanced blue glow library with custom effects
            var glowChoices = Core.GlowService.ListGlowChoices();
            int count = 0;
            float x = 0, y = 0, radius = 0;
            float angle = 0f;

            foreach (var (name, prefab) in glowChoices)
            {
                // Create enhanced visual effect for each glow
                var glowEntity = Core.EntityManager.Instantiate(prefab);
                glowEntity.Add<PhysicsCustomTags>();
                glowEntity.Add<Immortal>();
                
                // Enhanced positioning with blue theme
                var spiralPos = position + new float3(
                    Mathf.Cos(angle) * radius,
                    0,
                    Mathf.Sin(angle) * radius
                );
                
                glowEntity.Write(new Translation { Value = spiralPos });
                
                // Add particle effects
                AddBlueParticleEffects(glowEntity);
                
                count++;
                angle += (2f * Mathf.PI) / glowChoices.Count; // Distribute evenly in circle
                
                yield return waitLength;
            }

            ctx.Reply($"Spawned <color=cyan>{count}</color> <color=blue>blue glows</color> with amazing custom effects!");
        }

        private static void SpawnSpiralPattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            float radius = 5f;
            int glowCount = 20;
            float angle = 0f;

            for (int i = 0; i < glowCount; i++)
            {
                var glowChoice = Core.GlowService.ListGlowChoices().ElementAt(i % Core.GlowService.ListGlowChoices().Count);
                var pos = userPos + new float3(
                    Mathf.Cos(angle) * radius,
                    0,
                    Mathf.Sin(angle) * radius
                );
                
                var glowEntity = Core.EntityManager.Instantiate(glowChoice.Value);
                glowEntity.Write(new Translation { Value = pos });
                AddBlueParticleEffects(glowEntity);
                
                angle += (2f * Mathf.PI) / glowCount;
            }

            ctx.Reply($"Spawned <color=cyan>spiral</color> pattern with <color=yellow>{glowCount}</color> blue glows!");
        }

        private static void SpawnCirclePattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            float radius = 3f;
            int layers = 3;
            int glowsPerLayer = 8;

            for (int layer = 0; layer < layers; layer++)
            {
                float layerRadius = radius + (layer * 2f);
                for (int i = 0; i < glowsPerLayer; i++)
                {
                    var angle = (2f * Mathf.PI * i) / glowsPerLayer;
                    var glowChoice = Core.GlowService.ListGlowChoices().ElementAt((layer * glowsPerLayer + i) % Core.GlowService.ListGlowChoices().Count);
                    var pos = userPos + new float3(
                        Mathf.Cos(angle) * layerRadius,
                        0,
                        Mathf.Sin(angle) * layerRadius
                    );
                    
                    var glowEntity = Core.EntityManager.Instantiate(glowChoice.Value);
                    glowEntity.Write(new Translation { Value = pos });
                    AddBlueParticleEffects(glowEntity);
                }
            }

            ctx.Reply($"Spawned <color=cyan>circle</color> pattern with <color=yellow>{layers * glowsPerLayer}</color> blue glows!");
        }

        private static void SpawnStarPattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            var glowChoices = Core.GlowService.ListGlowChoices();
            var centerGlow = glowChoices.ElementAt(0);
            
            // Create star points
            var points = new List<float3>();
            for (int i = 0; i < 5; i++)
            {
                var angle = (2f * Mathf.PI * i) / 5 - Mathf.PI / 2;
                var pos = userPos + new float3(Mathf.Cos(angle) * 4f, 0, Mathf.Sin(angle) * 4f);
                points.Add(pos);
            }

            // Connect points to form star
            for (int i = 0; i < 5; i++)
            {
                var nextIndex = (i + 1) % 5;
                var lineStart = points[i];
                var lineEnd = points[nextIndex];
                
                SpawnLineOfGlows(ctx, lineStart, lineEnd, centerGlow, 10);
            }

            ctx.Reply($"Spawned <color=cyan>star</color> pattern with amazing blue glows!");
        }

        private static void SpawnLineOfGlows(ChatCommandContext ctx, float3 start, float3 end, PrefabGUID glowPrefab, int count)
        {
            var distance = math.distance(start, end);
            var direction = math.normalize(end - start);
            var step = direction * (distance / count);

            for (int i = 0; i <= count; i++)
            {
                var pos = start + (step * i);
                var glowEntity = Core.EntityManager.Instantiate(glowPrefab);
                glowEntity.Write(new Translation { Value = pos });
                AddBlueParticleEffects(glowEntity);
            }
        }

        private static void SpawnHeartPattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            var glowChoices = Core.GlowService.ListGlowChoices();
            var centerGlow = glowChoices.ElementAt(0);
            
            // Create heart shape with blue glows
            var heartPoints = new List<float3>
            {
                userPos + new float3(0, 0, 3f), // Top
                userPos + new float3(2f, 0, 0), // Right
                userPos + new float3(1f, 0, 2.5f), // Bottom right
                userPos + new float3(0, 0, 2.5f), // Bottom left
                userPos + new float3(-2f, 0, 0), // Left
                userPos + new float3(-1f, 0, 1f), // Top left curve
                userPos + new float3(-1f, 0, 2f), // Top right curve
            };

            // Connect heart points
            for (int i = 0; i < heartPoints.Count; i++)
            {
                var nextIndex = (i + 1) % heartPoints.Count;
                var lineStart = heartPoints[i];
                var lineEnd = heartPoints[nextIndex];
                SpawnLineOfGlows(ctx, lineStart, lineEnd, centerGlow, 5);
            }

            ctx.Reply($"Spawned <color=cyan>heart</color> pattern with amazing blue glows!");
        }

        private static void SpawnWavePattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            var glowChoices = Core.GlowService.ListGlowChoices();
            
            // Create wave pattern
            float wavelength = 8f;
            float amplitude = 3f;
            int pointsPerWave = 20;
            
            for (int wave = 0; wave < 3; wave++)
            {
                var waveOffset = wave * wavelength;
                for (int i = 0; i < pointsPerWave; i++)
                {
                    var angle = (2f * Mathf.PI * i) / pointsPerWave;
                    var x = userPos.x + i * 2f - pointsPerWave / 2f;
                    var y = userPos.y + Mathf.Sin(angle + waveOffset) * amplitude;
                    var z = userPos.z;
                    
                    var glowChoice = glowChoices.ElementAt(wave % glowChoices.Count);
                    var glowEntity = Core.EntityManager.Instantiate(glowChoice.Value);
                    glowEntity.Write(new Translation { Value = new float3(x, y, z) });
                    AddBlueParticleEffects(glowEntity);
                }
            }

            ctx.Reply($"Spawned <color=cyan>wave</color> pattern with amazing blue glows!");
        }

        private static void SpawnInfinityPattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            var glowChoices = Core.GlowService.ListGlowChoices();
            
            // Create infinity symbol (∞) with blue glows
            var infinityPoints = new List<float3>
            {
                // Outer circle
                for (int i = 0; i < 16; i++)
                {
                    var angle = (2f * Mathf.PI * i) / 16;
                    var pos = userPos + new float3(Mathf.Cos(angle) * 5f, 0, Mathf.Sin(angle) * 5f);
                    infinityPoints.Add(pos);
                }
                
                // Inner loops
                for (int loop = 0; loop < 2; loop++)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        var angle = (2f * Mathf.PI * i) / 8 + (loop * Mathf.PI / 8);
                        var radius = 3f - loop * 1f;
                        var pos = userPos + new float3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
                        infinityPoints.Add(pos);
                    }
                }
            };

            foreach (var point in infinityPoints)
            {
                var glowChoice = glowChoices.ElementAt(infinityPoints.IndexOf(point) % glowChoices.Count);
                var glowEntity = Core.EntityManager.Instantiate(glowChoice.Value);
                glowEntity.Write(new Translation { Value = point });
                AddBlueParticleEffects(glowEntity);
            }

            ctx.Reply($"Spawned <color=cyan>infinity</color> pattern with amazing blue glows!");
        }

        private static void SpawnRandomPattern(ChatCommandContext ctx)
        {
            var userPos = ctx.Event.SenderCharacterEntity.Read<Translation>().Value;
            var glowChoices = Core.GlowService.ListGlowChoices();
            int randomCount = 15;
            
            for (int i = 0; i < randomCount; i++)
            {
                var randomOffset = new float3(
                    UnityEngine.Random.Range(-5f, 5f),
                    UnityEngine.Random.Range(0f, 3f),
                    UnityEngine.Random.Range(-5f, 5f)
                );
                
                var glowChoice = glowChoices.ElementAt(UnityEngine.Random.Range(0, glowChoices.Count));
                var glowEntity = Core.EntityManager.Instantiate(glowChoice.Value);
                glowEntity.Write(new Translation { Value = userPos + randomOffset });
                AddBlueParticleEffects(glowEntity);
            }

            ctx.Reply($"Spawned <color=cyan>random</color> pattern with <color=yellow>{randomCount}</color> amazing blue glows!");
        }

        private static void AddBlueParticleEffects(Entity glowEntity)
        {
            // Add amazing blue particle effects
            var particleSystem = Core.EntityManager.World.GetOrCreateSystemManaged<ParticleSystem>();
            
            // Create blue particle system for the glow
            var particles = new NativeArray<Particle>(50, Allocator.Temp);
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i] = new Particle
                {
                    position = glowEntity.Read<Translation>().Value,
                    velocity = new float3(
                        UnityEngine.Random.Range(-1f, 1f),
                        UnityEngine.Random.Range(2f, 5f),
                        UnityEngine.Random.Range(-1f, 1f)
                    ),
                    startSize = new float2(UnityEngine.Random.Range(0.1f, 0.3f), UnityEngine.Random.Range(0.1f, 0.3f)),
                    startColor = new Color4(0.2f, 0.5f, 1f, 0.8f), // Blue colors
                    endColor = new Color4(0.1f, 0.8f, 0.3f, 0.1f),
                    startLifetime = UnityEngine.Random.Range(2f, 5f),
                    randomSeed = (uint)UnityEngine.Random.Range(1, 1000)
                };
            }
            
            // Set the particles
            particleSystem.SetParticles(particles);
        }
    }
}
