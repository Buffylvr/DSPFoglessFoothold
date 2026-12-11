# Fogless Foothold

Play Dyson Sphere Program with a high Dark Fog setting without starting next to Dark Fog bases.

At high settings, every Dark Fog hive in your home system sends a relay to your starting planet when the game is
created, so you start with two or three bases beside you. With this mod:

- **No starting bases.** A new game starts with no Dark Fog bases on the starting planet. The other planets get their
  bases exactly as in the base game.
- **Two quiet hours.** For the first 2 hours of game time, Dark Fog relays don't land on the starting planet.
- **Unless you call them.** A Holo Beacon set to attract Dark Fog relays still brings one down, like in the base game.
- **Then it's the base game.** After 2 hours, relays land on the starting planet as usual.

Space attacks on the starting planet are not changed.

**Choose what to protect** with the two buttons on the new-game banner (top right corner):

- **Starting planet** (default): the rules above.
- **Whole starting system**: no Dark Fog bases on any planet of your starting system when the game is created, and for
  the first 2 hours relays don't land on any planet there (Holo Beacon summons still do). The space hives stay. Relays
  only land in their own hive's system, so the home hives' relays wait in space and may land in quick succession
  once the 2 hours are up.

Your choice is remembered (config `Area`) and also applies when you load a game that is less than 2 hours old.

The banner follows the game's language (all 8). Everything but English was written by an AI language model, best
effort.

## How it works

The protection is on whenever the mod is loaded, for any game less than 2 hours old (new or loaded). Nothing is
written to your save: disable or remove the mod and the game plays exactly as the base game.

The 2 hours can be changed in `BepInEx/config/buffylvr.dsp.foglessfoothold.cfg` (`ProtectMinutes`).

## Compatibility

Changes two Dark Fog methods with small Harmony postfixes (`EnemyDFHiveSystem.CreateNativeRelays`,
`DFRelayComponent.SearchTargetPlaceProcess`). Works alongside other mods that don't replace those methods.
