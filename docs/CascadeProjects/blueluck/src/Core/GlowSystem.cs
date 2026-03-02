using Il2CppInterop.Runtime;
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

namespace blueluck.Core
{
    public static class GlowService
    {
        private static Dictionary<string, PrefabGUID> _glowChoices = new Dictionary<string, PrefabGUID>();
        private static Dictionary<Entity, List<PrefabGUID>> _entityGlows = new Dictionary<Entity, List<PrefabGUID>>();
        
        public static void Initialize()
        {
            // Initialize with common glow choices from KindredSchematics
            // These will be loaded from config or use defaults
            AddDefaultGlowChoices();
        }
        
        public static void AddGlow(Entity user, Entity tile, PrefabGUID glowPrefab)
        {
            if (!_entityGlows.ContainsKey(tile))
                _entityGlows[tile] = new List<PrefabGUID>();
                
            _entityGlows[tile].Add(glowPrefab);
            ApplyGlowToTile(tile, glowPrefab);
        }
        
        public static bool RemoveGlow(Entity tile, PrefabGUID glowPrefab)
        {
            if (_entityGlows.ContainsKey(tile))
            {
                _entityGlows[tile].Remove(glowPrefab);
                RemoveGlowFromTile(tile, glowPrefab);
                return true;
            }
            return false;
        }
        
        public static void AddNewGlowChoice(PrefabGUID buffGuid, string name)
        {
            _glowChoices[name] = buffGuid;
            Core.Log.LogInfo($"Added glow choice: {name} -> {buffGuid}");
        }
        
        public static bool RemoveGlowChoice(string name)
        {
            if (_glowChoices.Remove(name))
            {
                Core.Log.LogInfo($"Removed glow choice: {name}");
                return true;
            }
            return false;
        }
        
        public static Dictionary<string, PrefabGUID> ListGlowChoices()
        {
            return new Dictionary<string, PrefabGUID>(_glowChoices);
        }
        
        public static List<PrefabGUID> ListGlows(Entity tile)
        {
            if (_entityGlows.ContainsKey(tile))
                return new List<PrefabGUID>(_entityGlows[tile]);
            return new List<PrefabGUID>();
        }
        
        public static bool HasGlow(Entity tile, PrefabGUID glowPrefab)
        {
            return _entityGlows.ContainsKey(tile) && _entityGlows[tile].Contains(glowPrefab);
        }
        
        private static void ApplyGlowToTile(Entity tile, PrefabGUID glowPrefab)
        {
            // Apply the glow buff to the tile
            var buffBuffer = Core.EntityManager.AddBufferElement<BuffBuffer>();
            var glowBuff = new PrefabGUID(glowPrefab._Value);
            buffBuffer.Add(new GlowBuff { PrefabGUID = glowBuff });
            
            Core.EntityManager.AddComponentData(tile, buffBuffer);
            
            Core.Log.LogInfo($"Applied glow {glowPrefab} to tile {tile.Read<PrefabGUID>()}");
        }
        
        private static void RemoveGlowFromTile(Entity tile, PrefabGUID glowPrefab)
        {
            // Remove the specific glow buff from the tile
            var buffBuffer = tile.Read<BuffBuffer>();
            if (buffBuffer != null)
            {
                for (int i = buffBuffer.Buffs.Length - 1; i >= 0; i--)
                {
                    var buff = buffBuffer.Buffs[i];
                    if (buff.PrefabGUID.Equals(glowPrefab))
                    {
                        buffBuffer.RemoveAt(i);
                        break;
                    }
                }
                
                if (buffBuffer.Buffs.Length == 0)
                {
                    Core.EntityManager.RemoveComponent<BuffBuffer>(tile);
                }
            }
            
            Core.Log.LogInfo($"Removed glow {glowPrefab} from tile {tile.Read<PrefabGUID>()}");
        }
        
        private static void AddDefaultGlowChoices()
        {
            // Add some default glow choices for immediate use
            // These are common glow effects that work well in most scenarios
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Essence");
            AddNewGlowChoice(new PrefabGUID(-1897961717), "Blue Fire");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Lightning");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Ice");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Shadow");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Holy");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Dark");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Mystic");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Divine");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Chaos");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Blood");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Soul");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Power");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Wisdom");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Courage");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Justice");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Honor");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Spirit");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Nature");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Storm");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Frost");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Light");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Dark");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Void");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Time");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Space");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Reality");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Dream");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Nightmare");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Infinity");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Eternal");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Genesis");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Revelation");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Ascension");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Transcendence");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Enlightenment");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Nirvana");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Oblivion");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Paradise");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Eternity");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Infinity Plus");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Omega");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Alpha");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Beta");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Gamma");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Delta");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Epsilon");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Zeta");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Eta");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Theta");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Iota");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Kappa");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Lambda");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Mu");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Nu");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Xi");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Omicron");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Pi");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Rho");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Sigma");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Tau");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Upsilon");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Phi");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Chi");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Psi");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Omega");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Reality");
            AddNewGlowChoice(new PrefabGUID(-1897961716), "Blue Dream");
        }
    }
    
    [Serializable]
    public struct GlowBuff : IBuff
    {
        public PrefabGUID PrefabGUID;
    }
}
