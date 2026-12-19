# Keitetsu's Tweaks

A RimWorld 1.7 mod that bundles small gameplay tweaks from many different mods into one
personal mod. Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077).
Every tweak is off by default and is switched on or adjusted under
**Options → Mod settings → Keitetsu's Tweaks**. Options marked with * take
effect after a restart, the others immediately. The sections are grouped into tabs (Colony,
People, World, DLCs); DLC sections only show up when the DLC is active.

| Section | Tweaks |
|---|---|
| Items and food | stackable chunks, insect jelly isn't a meal, less desirable survival meals and pemmican, table search radius, hay doesn't need cooling, pretty precious metals, stronger steel |
| Buildings | no default storage settings, always refuel turrets, increased facility range, sterile tiles aren't ugly, full deconstruct return, no breakdowns, movable cryptosleep caskets, torches burn forever, deconstructible ancient ruins |
| Rooms and filth | room stat and space thresholds, filth vanishes with rain and time |
| Research | tech traversal: a tech level that grows with your research |
| Colonists | no mood penalty for banishing, endless recreation, no random relations, don't pack food, milder insulting sprees, lower prisoner expectations, skilled stonecutting |
| Apparel | hair over clothing, masks with hats |
| Plants and trees | tidy crop textures |
| Storyteller and quests | more traders and visitors with Randy, more varied quest rewards, show offered pawns, infestation-blocking floors, orbital trader and trader alerts, colony size, raid strategies |
| Royalty | gunlinks give mortar accuracy, anima grass never dies, meditation ignores nearby buildings, replantable anima trees, no backstory limits for meditation, higher royal apparel counts for lower titles |
| Ideology | all roles are capable, artists are production specialists, Gauranlen trees ignore nearby buildings, replantable Gauranlen trees, unlocked ideoligion buildings, no desired apparel, slave body straps for nudists, no meme limit, you look fine, proper suppression |
| Biotech | larger gene banks, polux trees ignore nearby buildings, replantable polux trees |
| Anomaly | movable monolith and obelisks, replantable harbinger trees, rain washes away gray flesh and revenant filth |
| Odyssey | replantable archean trees, cheap grav anchors |

The settings explain each tweak below its option.

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854556883) ·
[Source on Codeberg](https://codeberg.org/stotzem/KeitetsuTweaks)

## Known limitations

- The tweaks only cover vanilla and DLC content, not items or buildings from other mods.
- The increased facility range leaves the Anomaly containment buildings (inhibitors,
  harvesters) alone.
- Don't turn on the same tweak here and in FrozenSnowFox Tweaks or Tweaks Galore, and don't
  use endless recreation together with Endless Recreation.
- Tech traversal changes the tech level of the player faction def, which other mods may read
  too. Its research window options only affect the vanilla research window.
- Torches burn forever leaves braziers alone: the game refuels them in generated throne rooms.

## How it works

There are three kinds of tweaks:

- **XML patches** in `Patches/` change defs while the game loads. Each is wrapped in
  `KeitetsuTweaks.PatchOperationTweak` (`Source/PatchOperationTweak.cs`), which applies its
  operations only when a bool setting is on and fills in `{settingName}` placeholders with
  setting values. These settings are marked `[RequiresRestart]`.
- **Live def changes** (`Source/Tweaks/RoomStatThresholds.cs`, `TableSearchRadius.cs`,
  `FullDeconstructReturn.cs`) keep the vanilla values and reapply the setting at startup and
  whenever the settings are saved. A few def changes run once at startup instead
  (`WaitThisIsBetter.cs`, `AncientDeconstruction.cs`) and are marked `[RequiresRestart]`.
- **Harmony patches** (`Source/Tweaks/EndlessRecreation.cs`, `SmallPatches.cs`,
  `TechTraversal.cs` ...) change game code. All patches are applied at startup by
  `Harmony.PatchAll` and check their setting on every call, so they take effect immediately.
  The alerts in `TraderAlerts.cs` are found by the game itself and only show while their
  setting is on.

## Adding a tweak

1. Add a public field (bool, int, float or string) with a vanilla default to
   `Source/KeitetsuTweaksSettings.cs`; mark it `[RequiresRestart]` if an XML patch reads it.
   Saving and resetting work by reflection.
2. Add the patch: an operation in `Patches/`, or a class under `Source/Tweaks/` (a live def
   change or a Harmony patch).
3. Add its control to its section's method in `Source/SettingsWindow.cs`; a new section also
   needs an entry in `VisibleGroups()` and the strings `KeitetsuTweaks_Section_<key>` and
   `KeitetsuTweaks_Section_<key>_Desc` (its description under the sub-tabs).
4. Add `KeitetsuTweaks_<field>` and `KeitetsuTweaks_<field>_Desc` to `Languages/English/` and
   `Languages/German (Deutsch)/`.

## Building

Requires the [.NET SDK](https://dotnet.microsoft.com/download) (10 or newer). Game references
come from the `Krafs.Rimworld.Ref` NuGet package, so the
project builds without RimWorld installed. The DLL goes to `Assemblies/`.

### Linux

```bash
dotnet build -c Release
MODS=~/.local/share/Steam/steamapps/common/RimWorld/Mods
mkdir -p "$MODS/KeitetsuTweaks"
cp -r About Assemblies Languages Patches LICENSE "$MODS/KeitetsuTweaks/"
```

### Windows (PowerShell)

```powershell
dotnet build -c Release
$mods = "C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods"
New-Item -ItemType Directory -Force "$mods\KeitetsuTweaks" | Out-Null
Copy-Item -Recurse -Force About, Assemblies, Languages, Patches, LICENSE "$mods\KeitetsuTweaks\"
```

Adjust the Mods path if RimWorld is installed elsewhere.

## Contributing

Bug reports, ideas and pull requests are welcome on
[Codeberg](https://codeberg.org/stotzem/KeitetsuTweaks), or leave a comment on the Steam Workshop page.
Translations into other languages are welcome too: add `Languages/<Language>/` and open a pull request.

## Credits and license

Many tweaks are inspired by
[FrozenSnowFox Tweaks](https://steamcommunity.com/sharedfiles/filedetails/?id=2893432492) by
FrozenSnowFox and [Tweaks Galore](https://steamcommunity.com/sharedfiles/filedetails/?id=2695164414)
by Neronix17, endless recreation by
[Endless Recreation](https://steamcommunity.com/sharedfiles/filedetails/?id=3410477716) by
seobongzu; the patches here are written from scratch.
Licensed under the MIT License, see [LICENSE](LICENSE).
