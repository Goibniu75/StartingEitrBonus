# Starting Eitr Bonus

Why don't you start with any Eitr? You are a dead Viking brought back to life by Odin that magicly respawns when you die. 

This is a small mod that adds a configurable base Eitr bonus. This mod patches Valheim's total food stat calculation and adds the configured amount to Eitr as a base bonus. 

You can set `BaseEitrBonus` to any value from `0` to `250`. The default config gives the player `25` Eitr as a base amount, the same base value as your starting health. Eating food that gives Eitr will add to this amount.

## Configuration

After the first launch, edit:
```text
BepInEx/config/badbatch.valheim.startingeitrbonus.cfg
```
or use the in-game configuration menu to change the values.

Options:
```ini
[General]
Enabled = true
BaseEitrBonus = 25

[Recipes]
Enabled = true
```

## Custom recipes

When `[Recipes] Enabled` is true, the cauldron can make:

| Recipe | Ingredients | Food stats | Eitr regeneration | Duration |
| --- | --- | --- | --- | --- |
| Dandelion Jam | 5 Dandelions, 5 Honey | 20 Health, 20 Stamina, 25 Eitr, 2 health regen | +1.5% | 20 minutes |
| Thistle Tea | 5 Dandelions, 5 Thistle | 25 Health, 25 Stamina, 35 Eitr, 2 health regen | +2% | 25 minutes |
| Sweet Thistle Pie | 3 Thistle, 2 Turnips, 5 Honey | 30 Health, 30 Stamina, 50 Eitr, 2 health regen | +2.5% | 30 minutes |

Sweet Thistle Pie is made as an unbaked pie and must be baked in an oven. Its baking time matches vanilla Lox Pie. If a named vanilla food prefab is unavailable, the mod uses another item prefab as a template and looks up the matching loaded vanilla icon separately. Recipe registration waits for `ZNetScene` to populate its prefab registry. Restart the game after changing the recipe setting.

Conflicts:
```text
If you are using another mod that changes the starting eitr amount, there might be conflicts. 
I have tested this mod with a few magic mods like Wizardry, RtDMythic, and EitrMagicExtended and did not have any problems.
If you any issues , please let me know and I will try to fix it.
```

Warning:
This mod is a learning experience for me. I'm not good at programming, so I used AI to help generate parts of the code and debugging.

Question, Complains, pointers or interested in turning this into something more useful? 
Head over to my discord page. [BadBatch Mod](https://discord.gg/a7DwPCt5U) 
or visit the [GitHub Repo](https://github.com/Goibniu75/StartingEitrBonus/tree/master)

```text
Revisions:
1.1.0 - *Bug Fix* Codex fixed custom recipe registration to work with Valheim Deep North Update.
1.0.9 - *Bug Fix* Waits for ZNetScene's prefab registry before checking recipe dependencies.
1.0.8 - *Bug Fix* Avoids depending on named vanilla food prefabs when registering custom recipes.
1.0.7 - *Bug Fix* Register custom recipes after vanilla item databases finish loading.
1.0.6 - *Bug Fix* Fixed vanilla prefab lookup for custom food recipes.
1.0.5 - Added Dandelion Jam, Thistle Tea, and Sweet Thistle Pie recipes.
1.0.4 - Updated code to work properly with Valheim Deep North Update.
1.0.3 - Verified that the mod works with Valheim Deep North Update. 
1.0.2 - Changed Max Eitr Bonus to 250. 
1.0.1 - Added Mod information to ReadMe file.
```
