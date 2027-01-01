using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using VsDeathCounter.Core;
using VsDeathCounter.Core.Config;

namespace VsDeathCounter;

/// <summary>
/// The mod's entry point. Server-side only (design decision 4): the death message is built on the server, and
/// server-only mods aren't listed to clients, so players don't need to install anything.
/// </summary>
public sealed class VsDeathCounterModSystem : ModSystem
{
    private Harmony? _harmony;

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;

    public override void StartServerSide(ICoreServerAPI api)
    {
        // LoadModConfig returns null when the file doesn't exist and throws when it can't be parsed;
        // ConfigLoader handles both and never throws.
        ConfigLoadResult result = ConfigLoader.LoadOrCreate(
            () => api.LoadModConfig<DeathCounterConfig>(DeathCounterConfig.FileName),
            config => api.StoreModConfig<DeathCounterConfig>(config, DeathCounterConfig.FileName));

        // Always pass text as a "{0}" argument: the game's logger treats even the one-string overloads as a format
        // string, so a brace in Json.NET's error message would throw inside the logger and the line would be lost.
        if (result.Problem is not null)
        {
            Mod.Logger.Warning("{0}", result.Problem);
        }

        bool patchAttached = false;
        if (result.Config.Enabled)
        {
            // Read the suffix text now, while the lang tables still hold the server's assets. Lang.GetUnformatted
            // gives the server language, English if that has no entry, or the key itself if neither does.
            SuffixTemplate template = DeathSuffix.ResolveTemplate(Lang.GetUnformatted(DeathSuffix.LangKey));
            if (template.Problem is not null)
            {
                Mod.Logger.Warning("{0}", template.Problem);
            }

            _harmony = new Harmony(Mod.Info.ModID);
            string? patchProblem = DeathMessagePatch.TryApply(_harmony, Mod.Logger, template);
            if (patchProblem is null)
            {
                patchAttached = true;
            }
            else
            {
                Mod.Logger.Warning("{0}", patchProblem);
            }
        }

        Mod.Logger.Notification("{0}", StartupLine.For(Mod.Info.Version, result, patchAttached));
    }

    public override void Dispose()
    {
        // In singleplayer the game process outlives the world, so undo the patch when the world closes.
        _harmony?.UnpatchAll(_harmony.Id);
        _harmony = null;
        DeathMessagePatch.Reset();
        base.Dispose();
    }
}
