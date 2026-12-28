# Auto Reforge Plus - Client Side

An independent MIT-licensed fork for tModLoader 1.4.4, maintained by swmarly. Its internal mod name is `AutoReforgePlusClient`. Install it on your client to use it in single player or when joining a dedicated server. The server and other players need no copy of the mod.

Open **Reforge** at the Goblin Tinkerer and put an eligible item in the panel. Search by localized modifier name, select one or more targets, then click the reforge button. With an empty target selection, the button performs a single reforge. Right-click the search box to clear it. The roll uses normal probabilities, costs, discounts, and tModLoader hooks.

Set the reforge speed in Mod Configuration. Drag the panel to move it, lock it in place with the lock button, and scroll over the coin counters to set a reserve. The configuration can also show the vanilla reforge menu alongside the mod panel.

The modifier list discovers registered prefixes for every item category. It uses the loader's applicability checks and each modded prefix's declared roll chance. Other mods can expose a custom pool with `Mod.Call("RegisterReforgePool", provider)`, where the provider is a `Func<Item, IEnumerable<int>>` that returns all candidates for an item or `null` when it does not handle that item. A custom hook can narrow or replace the actual roll pool without exposing it to tModLoader. In that case, a listed prefix can be applicable to the item but unavailable from its current roll pool. Search text entry requires a keyboard. The new internal name gives this fork its own configuration file, so settings from either upstream installation need to be reapplied.

## Credits and license

- SadOnion created [Auto Reforge](https://github.com/SadOnion/AutoReforge).
- lingcraft created [Auto Reforge Plus](https://github.com/lingcraft/AutoReforgePlus).
- DarkLight66 created [GadgetBox](https://github.com/DarkLight66/GadgetBox), credited by the original mod.

This release is maintained independently of the upstream developers. The complete [MIT license](LICENSE) and inherited copyright notices are included in the source and the `.tmod`. The mod icons and lock graphics were drawn for this fork.

## Build

Compile against the installed stable tModLoader libraries with the .NET 8 SDK. The project defaults to compile-only mode.

```powershell
dotnet build AutoReforgePlusClient.sln -c Release -p:TmlDirectory="<path to tModLoader>"
```

## Build in tModLoader

The source folder name determines the mod's internal name. Open **Workshop ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬â„¢ Develop Mods ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬â„¢ Open Sources** and place this checkout directly at `ModSources/AutoReforgePlusClient`. The `build.txt`, `icon.png`, and `AutoReforgePlusClient.csproj` files must all be at that folder's root.

Select **Build + Reload** on the `AutoReforgePlusClient` row. This compiles the source with tModLoader's own compiler and creates `AutoReforgePlusClient.tmod`. Check that **Manage Mods** shows **Auto Reforge Plus - Client Side** version **1.0.2** with the custom icon.

## Publish

In **Develop Mods**, choose **Publish** on the `AutoReforgePlusClient` row. Review the name, description, tags, and preview image (`icon_workshop.png`), select **Public**, and confirm the upload. Accept the Steam Workshop agreement if prompted.

To publish the prepared portable package instead, copy `AutoReforgePlusClient.tmod` into the local Mods directory, enable it, and choose **Publish** without rebuilding. Keep the correctly named source checkout in ModSources so the publisher can find the preview image.
