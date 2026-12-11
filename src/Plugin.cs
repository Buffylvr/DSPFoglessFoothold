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
    /// Two choices, picked with buttons on the new-game banner (saved in the config):
    /// - Starting planet: each hive in the home system normally sends one relay to the starting planet at creation (that
    ///   is where the 2-3 starting bases at high settings come from). Those relays are removed; the other planets keep
    ///   theirs. For the first 2 hours of game time a relay that picks the starting planet on its own searches again.
    /// - Starting system: every relay the home system's hives send to home planets at creation is removed (the space
    ///   hives stay), and for the first 2 hours relays can't land on any home planet. Relays only search their own
    ///   hive's system, so home relays wait in space and land after the 2 hours.
    /// A relay summoned by a Holo Beacon set to attract Dark Fog relays still lands. After 2 hours, base game rules.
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
        public const string Version = "1.1.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<float> ProtectMinutes;
        internal static ConfigEntry<ProtectArea> Area;

        private void Awake()
        {
            Log = Logger;
            ProtectMinutes = Config.Bind("General", "ProtectMinutes", 120f,
                "Minutes of game time from the start of a game during which Dark Fog relays don't land on the " +
                "starting planet unless summoned by a Holo Beacon. 0 = only remove the starting bases.");
            Area = Config.Bind("General", "Area", ProtectArea.StartingPlanet,
                "What is protected (chosen with the buttons on the new-game banner): StartingPlanet = no bases on the " +
                "starting planet, relays can't land there early; StartingSystem = no planetary bases anywhere in the " +
                "starting system (the space hives stay), relays can't land on any planet there early.");
            new Harmony(Guid).PatchAll(typeof(Patches));
            Log.LogInfo($"{Name} {Version}: protecting {Area.Value} for {ProtectMinutes.Value:0.#} game minutes");
        }

        private void OnGUI()
        {
            try { Banner.Draw(); }
            catch (System.Exception e) { if (!bannerFailed) { bannerFailed = true; Log.LogWarning("banner: " + e); } }
        }

        private static bool bannerFailed;

        internal static bool Protecting => GameMain.gameTick < (long)(ProtectMinutes.Value * 3600f);

        /// <summary>True for a planet the chosen area covers (astro ids: star id * 100 + planet number).</summary>
        internal static bool Covers(GalaxyData galaxy, int astroId)
        {
            if (galaxy == null || astroId <= 0) return false;
            if (Area.Value == ProtectArea.StartingSystem)
                return astroId % 100 != 0 && astroId / 100 == galaxy.birthStarId;
            return astroId == galaxy.birthPlanetId;
        }
    }

    public enum ProtectArea { StartingPlanet, StartingSystem }

    internal static class Patches
    {
        /// <summary>New game: remove the relays the home system's hives send to the starting planet.</summary>
        [HarmonyPostfix, HarmonyPatch(typeof(EnemyDFHiveSystem), nameof(EnemyDFHiveSystem.CreateNativeRelays))]
        private static void CreateNativeRelays_Postfix(EnemyDFHiveSystem __instance)
        {
            GalaxyData galaxy = __instance.galaxy;
            if (galaxy == null || galaxy.birthPlanetId == 0 || __instance.relays == null || __instance.sector == null) return;
            var doomed = new List<int>();
            DFRelayComponent[] buffer = __instance.relays.buffer;
            for (int i = 1; i < __instance.relays.cursor; i++)
            {
                DFRelayComponent r = buffer[i];
                if (r != null && r.id == i && r.enemyId > 0 && Plugin.Covers(galaxy, r.targetAstroId)) doomed.Add(r.enemyId);
            }
            foreach (int enemyId in doomed) __instance.sector.RemoveEnemyFinal(enemyId);
            if (doomed.Count > 0)
                Plugin.Log.LogInfo($"removed {doomed.Count} relay(s) of hive {__instance.hiveAstroId} ({Plugin.Area.Value})");
        }

        /// <summary>Early game: a relay's own pick of the starting planet is dropped (it searches again later);
        /// relays summoned by a Holo Beacon (dstMarkerId set) are left alone.</summary>
        [HarmonyPostfix, HarmonyPatch(typeof(DFRelayComponent), nameof(DFRelayComponent.SearchTargetPlaceProcess))]
        private static void SearchTargetPlaceProcess_Postfix(DFRelayComponent __instance, ref bool __result)
        {
            if (__instance.dstMarkerId > 0 || __instance.searchAstroId == 0) return;
            if (!Plugin.Protecting || !Plugin.Covers(GameMain.galaxy, __instance.searchAstroId)) return;
            __instance.ResetSearchStates();
            __result = false;
        }
    }
}
