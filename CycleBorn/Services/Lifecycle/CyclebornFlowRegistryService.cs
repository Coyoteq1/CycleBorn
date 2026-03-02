using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using BepInEx;
using VAutomationCore.Core.Api;

namespace VLifecycle.Services.Lifecycle
{
    /// <summary>
    /// Loads CycleBorn flow definitions and registers them via Core's module flow registry API.
    /// </summary>
    public static class CyclebornFlowRegistryService
    {
        private const string DefaultModuleId = "cycleborn";
        private static string _moduleId = DefaultModuleId;

        public static string RegistryPath => Path.Combine(Paths.ConfigPath, "CycleBorn", "flows.registry.json");

        public static void Initialize()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RegistryPath) ?? Paths.ConfigPath);
            // Don't create default config - zones must have explicit flowId to run flows
            // This prevents accidental flow execution when no flow is configured
            if (!File.Exists(RegistryPath))
            {
                // Create minimal empty config file so server can run
                File.WriteAllText(RegistryPath, JsonSerializer.Serialize(new FlowRegistryConfig(), new JsonSerializerOptions { WriteIndented = true }));
            }

            Reload();
        }

        public static void Reload()
        {
            try
            {
                var config = JsonSerializer.Deserialize<FlowRegistryConfig>(File.ReadAllText(RegistryPath), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                }) ?? new FlowRegistryConfig();

                _moduleId = string.IsNullOrWhiteSpace(config.ModuleId) ? DefaultModuleId : config.ModuleId.Trim();
                var flows = new Dictionary<string, FlowDefinition>(StringComparer.OrdinalIgnoreCase);
                foreach (var pair in config.Flows ?? new Dictionary<string, FlowConfig>(StringComparer.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(pair.Key))
                    {
                        continue;
                    }

                    var steps = (pair.Value?.Steps ?? new List<FlowStepConfig>())
                        .Where(s => !string.IsNullOrWhiteSpace(s.Action))
                        .Select(s => new FlowStep(s.Action.Trim(), s.ContinueOnFailure, BuildArgs(s.Args)))
                        .ToArray();

                    flows[pair.Key.Trim()] = new FlowDefinition(pair.Key.Trim(), steps);
                }

                FlowService.RegisterModuleFlows(_moduleId, flows, replace: true);
                Plugin.Log.LogInfo($"[VLifecycle] Flow registry loaded. module={_moduleId} flows={flows.Count}");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"[VLifecycle] Flow registry reload failed: {ex.Message}");
            }
        }

        public static void Unregister()
        {
            FlowService.UnregisterModuleFlows(_moduleId);
        }

        private static object[] BuildArgs(List<string> args)
        {
            if (args == null || args.Count == 0)
            {
                return Array.Empty<object>();
            }

            return args.Where(a => !string.IsNullOrWhiteSpace(a)).Cast<object>().ToArray();
        }

        private sealed class FlowRegistryConfig
        {
            public string SchemaVersion { get; set; } = "1.0.0";
            public string ModuleId { get; set; } = DefaultModuleId;
            public Dictionary<string, FlowConfig> Flows { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        }

        private sealed class FlowConfig
        {
            public List<FlowStepConfig> Steps { get; set; } = new();
        }

        private sealed class FlowStepConfig
        {
            public string Action { get; set; } = string.Empty;
            public bool ContinueOnFailure { get; set; }
            public List<string> Args { get; set; } = new();
        }
    }
}
