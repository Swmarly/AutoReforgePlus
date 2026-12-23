# Auto Reforge Plus - Client Side

An independent MIT-licensed fork for tModLoader 1.4.4, maintained by swmarly. Its internal mod name is `AutoReforgePlusClient`. Install it on your client to use it in single player or when joining a dedicated server. The server and other players need no copy of the mod.

Open **Reforge** at the Goblin Tinkerer and put an eligible item in the panel. Search by localized modifier name, select one or more targets, then click the reforge button. With an empty target selection, the button performs a single reforge. Right-click the search box to clear it. The roll uses normal probabilities, costs, discounts, and tModLoader hooks.

Set the reforge speed in Mod Configuration. Drag the panel to move it, lock it in place with the lock button, and scroll over the coin counters to set a reserve. The configuration can also show the vanilla reforge menu alongside the mod panel.

The modifier list covers vanilla and modded prefixes exposed through normal eligibility APIs. Outcomes added solely by custom hooks may be absent from the list. Search text entry requires a keyboard. The new internal name gives this fork its own configuration file, so settings from either upstream installation need to be reapplied.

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

## Publish the prepared release

1. In tModLoader, open **Workshop → Develop Mods → Open Sources**. Put the [AutoReforgePlusClient source folder](AutoReforgePlusClient) directly in that directory. Use the folder as named and leave out generated `bin` and `obj` directories.
2. Put the prepared `AutoReforgePlusClient.tmod` in the local Mods directory and enable **Auto Reforge Plus - Client Side** in **Manage Mods**.
3. Return to **Develop Mods** and choose **Publish** on the `AutoReforgePlusClient` row. This publishes the prepared package. Its in-game description also serves as the Workshop description when the package has no machine-specific source path.
4. Review the name, tags, and preview image (`icon_workshop.png`), select **Public**, and confirm the upload. Accept the Steam Workshop agreement if prompted.
