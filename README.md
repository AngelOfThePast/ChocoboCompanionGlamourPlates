# Chocobo Companion Glamour Plates

A [Dalamud](https://dalamud.dev) plugin for FINAL FANTASY XIV that gives your chocobo companion its own glamour plates.

## What it does

- Save what your chocobo is wearing as a glamour plate, then rename, renumber, update or search your plates.
- Browse and search every barding set you own, and add barding sets to your plates.
- See at a glance which bardings of your chosen glamour are on and which are missing.

## How to use it

1. Open the Companion window. Your plates appear beside it.
2. Click **Apply Glamour** on a plate or barding set to choose it.
3. Open the head, body or legs list on the Appearance tab and click **Apply Glamour Barding**.

Each click changes one barding, and only to bardings you own. Nothing is changed on its own.

## Settings

Use `/cgpconfig` or `/cgpcfg` to sort plates and barding sets, change plate numbers, or hide barding sets.

## Code layout

| Folder | Contents |
| --- | --- |
| `Barding` | Bardings, barding sets, plates and the game's barding data |
| `Game` | Everything that reads from or clicks in the game |
| `Settings` | Saved settings and plates |
| `Windows` | The plugin's windows and their parts |

## License

[MIT](LICENSE)
