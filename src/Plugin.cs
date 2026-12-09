using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace FoglessFoothold
{
    /// <summary>
    /// Keeps Dark Fog ground bases off the starting planet early on, at any Dark Fog setting.
    ///
    /// - New game: each hive in the home system normally sends one relay to the starting planet at creation (that is
    ///   where the 2-3 starting bases at high settings come from). Those relays are removed; the other planets keep
    ///   theirs, placed exactly as in the base game.
    /// - First 2 hours of game time (any game, new or loaded, while the mod is loaded): a relay that picks the starting
    ///   planet on its own gives up that pick and searches again. A relay summoned by a Holo Beacon set to attract
    ///   Dark Fog relays still lands. After that, the base game rules apply.
    ///
    /// The new-game screen shows a banner saying the mod is on and what it does.
    ///
    /// Space attacks on the starting planet are left as in the base game. Nothing is written to the save: remove the
    /// mod and the game is vanilla again.
    /// </summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInProcess("DSPGAME.exe")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "buffylvr.dsp.foglessfoothold";
        public const string Name = "FoglessFoothold";
        public const string Version = "1.0.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<float> ProtectMinutes;

        private void Awake()
        {
            Log = Logger;
            ProtectMinutes = Config.Bind("General", "ProtectMinutes", 120f,
                "Minutes of game time from the start of a game during which Dark Fog relays don't land on the " +
                "starting planet unless summoned by a Holo Beacon. 0 = only remove the starting bases.");
            new Harmony(Guid).PatchAll(typeof(Patches));
            Log.LogInfo($"{Name} {Version}: starting planet protected for {ProtectMinutes.Value:0.#} game minutes");
        }

        private void OnGUI()
        {
            try { Banner.Draw(); }
            catch (System.Exception e) { if (!bannerFailed) { bannerFailed = true; Log.LogWarning("banner: " + e); } }
        }

        private static bool bannerFailed;

        internal static bool Protecting => GameMain.gameTick < (long)(ProtectMinutes.Value * 3600f);
    }

    internal static class Patches
    {
        /// <summary>New game: remove the relays the home system's hives send to the starting planet.</summary>
        [HarmonyPostfix, HarmonyPatch(typeof(EnemyDFHiveSystem), nameof(EnemyDFHiveSystem.CreateNativeRelays))]
        private static void CreateNativeRelays_Postfix(EnemyDFHiveSystem __instance)
        {
            int birth = __instance.galaxy?.birthPlanetId ?? 0;
            if (birth == 0 || __instance.relays == null || __instance.sector == null) return;
            var doomed = new List<int>();
            DFRelayComponent[] buffer = __instance.relays.buffer;
            for (int i = 1; i < __instance.relays.cursor; i++)
            {
                DFRelayComponent r = buffer[i];
                if (r != null && r.id == i && r.targetAstroId == birth && r.enemyId > 0) doomed.Add(r.enemyId);
            }
            foreach (int enemyId in doomed) __instance.sector.RemoveEnemyFinal(enemyId);
            if (doomed.Count > 0)
                Plugin.Log.LogInfo($"removed {doomed.Count} starting-planet relay(s) of hive {__instance.hiveAstroId}");
        }

        /// <summary>Early game: a relay's own pick of the starting planet is dropped (it searches again later);
        /// relays summoned by a Holo Beacon (dstMarkerId set) are left alone.</summary>
        [HarmonyPostfix, HarmonyPatch(typeof(DFRelayComponent), nameof(DFRelayComponent.SearchTargetPlaceProcess))]
        private static void SearchTargetPlaceProcess_Postfix(DFRelayComponent __instance, ref bool __result)
        {
            if (__instance.dstMarkerId > 0 || __instance.searchAstroId == 0) return;
            int birth = GameMain.galaxy?.birthPlanetId ?? 0;
            if (birth == 0 || __instance.searchAstroId != birth || !Plugin.Protecting) return;
            __instance.ResetSearchStates();
            __result = false;
        }
    }
}
