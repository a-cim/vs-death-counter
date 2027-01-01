using System;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using Vintagestory.API.Common;
using VsDeathCounter.Core;

namespace VsDeathCounter;

/// <summary>
/// Adds the death suffix to every death message with a Harmony postfix on the game's private
/// <c>ServerSystemEntitySimulation.GetDeathMessage(ConnectedClient client, DamageSource src)</c> (ADR 0001). The game
/// broadcasts and audit-logs the returned sentence. Mods that call the method themselves (grug-bot, for Discord) get
/// the same sentence: the game rolls a new random variant on every call, so the first finished sentence for each
/// death is remembered in a <see cref="OneDeathCache"/> and returned to every later call for that death.
/// </summary>
internal static class DeathMessagePatch
{
    private const string TargetTypeName = "Vintagestory.Server.ServerSystemEntitySimulation";
    private const string TargetMethodName = "GetDeathMessage";

    // ConnectedClient is internal to VintagestoryLib, so its public Player field is read by reflection.
    private static FieldInfo? _playerField;
    private static ILogger? _logger;

    // Read once at server start; see TryApply.
    private static SuffixTemplate? _template;

    // One finished sentence per player's latest death, so every call for the same death gets the same wording.
    private static OneDeathCache? _cache;

    // 0 = no postfix failure logged yet this run, 1 = logged. An int so Interlocked can flip it atomically.
    private static int _warned;

    /// <summary>Patches the game. Returns <c>null</c> on success, or one log line saying why it couldn't.</summary>
    /// <param name="template">
    /// The suffix text, read from the lang files at server start. It can't be looked up at death time: in
    /// singleplayer the client reloads the shared lang tables from its own assets when it joins, and the client never
    /// loads this server-only mod, so the key would be gone.
    /// </param>
    public static string? TryApply(Harmony harmony, ILogger logger, SuffixTemplate template)
    {
        try
        {
            Type? target = AccessTools.TypeByName(TargetTypeName);
            MethodInfo? original = target is null ? null : AccessTools.Method(target, TargetMethodName);
            if (original is null || original.ReturnType != typeof(string) || original.GetParameters().Length == 0)
            {
                return $"VS Death Counter could not find {TargetTypeName}.{TargetMethodName} in this game version, so death messages are unchanged.";
            }

            FieldInfo? playerField = AccessTools.Field(original.GetParameters()[0].ParameterType, "Player");
            if (playerField is null || !typeof(IPlayer).IsAssignableFrom(playerField.FieldType))
            {
                return $"VS Death Counter could not find the player in {TargetMethodName}'s arguments in this game version, so death messages are unchanged.";
            }

            _playerField = playerField;
            _logger = logger;
            _template = template;
            _cache = new OneDeathCache();
            _warned = 0;
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(DeathMessagePatch), nameof(Postfix)));
            return null;
        }
        catch (Exception e)
        {
            return $"VS Death Counter could not patch {TargetMethodName}, so death messages are unchanged. Cause: {e.Message.ReplaceLineEndings(" ")}";
        }
    }

    /// <summary>Forgets the patch state. Call after unpatching, so a later world in the same process starts clean.</summary>
    public static void Reset()
    {
        _playerField = null;
        _logger = null;
        _template = null;
        _cache = null;
        _warned = 0;
    }

    // __0 is the first argument (the ConnectedClient), taken by position so a renamed parameter doesn't break the patch.
    // Runs inside the game's death handling, so it must never throw: on any problem the death message stays as it is.
    private static void Postfix(object __0, ref string __result)
    {
        try
        {
            SuffixTemplate? template = _template;
            OneDeathCache? cache = _cache;
            if (template is null || cache is null
                || _playerField?.GetValue(__0) is not IPlayer player || player.WorldData is null)
            {
                WarnOnce("the dying player could not be found");
                return;
            }

            // The game count is read only, never written (ADR 0002). The game raises it before building the message,
            // and before raising PlayerDeath, so a relay's earlier call sees the same number as the game's call.
            int deathNumber = player.WorldData.Deaths;

            // The first call for this death (grug-bot's, if it's running) builds the sentence from its random variant;
            // every later call for the same death, including the game's own, gets that same sentence back.
            string freshSentence = __result;
            string suffix = template.Format(deathNumber);
            __result = cache.GetOrAdd(player.PlayerUID, deathNumber, () => DeathSuffix.Append(freshSentence, suffix));
        }
        catch (Exception e)
        {
            WarnOnce(e.Message.ReplaceLineEndings(" "));
        }
    }

    private static void WarnOnce(string cause)
    {
        if (Interlocked.Exchange(ref _warned, 1) == 0)
        {
            // Text goes in as a "{0}" argument: the logger treats a lone string as a format string (CODING_STANDARDS.md).
            _logger?.Warning("{0}", $"VS Death Counter could not add the death suffix, so this death message is unchanged. Further failures this run are not logged. Cause: {cause}");
        }
    }
}
