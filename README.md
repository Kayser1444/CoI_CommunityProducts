# Community Products

Community Products is a dependency for Captain of Industry mods. The catalog defines shared commodities for compatible mods. Producers and recipes can use the same product ID across mods. Fish is available by default. Consuming mods define how players produce, process, and use it.

## Use products in a mod

Declare "CommunityProducts >= 0.1.6" for Natural gas, "CommunityProducts >= 0.1.2" for the two sardine products or "CommunityProducts >= 0.1.0" for Fish alone under mod_dependencies in the consuming mod's manifest. Construct a ProductProto.ID from the shared product ID and use it in recipes or look up the product in the prototype database. The manifest dependency supplies the load order and a separate assembly reference is unnecessary.

Current shared products:
- `CommunityProducts.CP_PaddyRice` — Paddy Rice (loose cargo, harvested rice grain for milling).
- `CommunityProducts.CP_WhiteRice` — White Rice (unit cargo, milled rice packed in sacks).
- `CommunityProducts.CP_Berries` (v0.1.3) — wild Berries for gathering, food, and processing mods.
- `CommunityProducts.CP_Fish` — Fish (raw caught fish; intended producers: fishing mods such as KPIE and Modern Fishing; consumers: processing/food mods).
- `CommunityProducts.CP_SardineFillets` — Sardine fillets (filleted sardines; intended producers: fishing docks/processing mods such as Modern Fishing; consumers: canneries and food production mods).
- `CommunityProducts.CP_CannedSardines` — Canned sardines (preserved tinned sardines; intended producers: fish factories/canneries such as Modern Fishing; consumers: settlement food mods and trade contracts).
- `CommunityProducts.CP_LithiumOre` (v0.1.5) — Lithium ore (loose cargo, raw lithium-bearing rock mined from ore deposits; intended producers: mining/world-map deposit mods such as Recipes++; consumers: lithium refining and chemical processing mods).
- `CommunityProducts.CP_RefinedLithium` (v0.1.5) — Refined lithium (loose cargo, processed lithium metal granules refined from ore or brine; intended producers: lithium refining/evaporation mods such as Recipes++; consumers: battery, electronics, and advanced manufacturing mods).
- `CommunityProducts.CP_NaturalGas` (v0.1.6) — Natural gas (fluid, raw untreated gas as extracted from underground deposits; distinct from vanilla Fuel Gas, which is the refined product; intended producers: gas wells and World Map rigs in geology/extraction mods such as Geology & Reservoir Engineering; consumers: gas treatment into Fuel Gas, boilers, generators, flares, and ship fuel in energy and chemistry mods).

## Cargo graphics guidelines

Use the [cargo graphics guidelines](docs/dev/cargo-graphics-guidelines.md) to match vanilla cargo on belts, design stacks and loose piles, and verify triangle counts and LODs in game.

## Texture guidelines

- Cap cargo textures at **512×512** and product icons at **256×256** in Unity. Use smaller maps when the detail holds up in game. Keep higher-resolution source art when it helps future edits and set the limits in the Unity importer.
- Use Unity's **Normal Quality** texture compression for the Windows build. Use **BC1 (DXT1)** for opaque color maps and **BC3 (DXT5)** or **BC7** when a color map needs alpha. Import normal maps as **Normal Map** and packed masks as linear textures with sRGB off.
- Keep mipmaps on for world-space cargo textures to improve sampling at a distance. Turn them off for icons used only in the UI. Reuse shared maps and materials where they fit, and include only maps used by the shipped assets.
- Verify the size and compression of the imported textures for **Standalone Windows**, then rebuild the bundle and compare its size with the previous build. Check the icon in the UI and the cargo at near and far zoom. During release packaging, compare the ZIP size too. Document any higher-resolution or uncompressed texture with its in-game benefit and the measured size increase.

## Build the draft

1. Run dotnet build -c Debug from this folder. The DLL is copied beside manifest.json.
2. Open the Unity folder in Unity 6000.3.19f1 and choose **Community Products > Build Fish Asset Bundle**. This deploys the runtime bundle and its manifest beside the DLL.

## Standalone verification

The bundle built in Unity 6000.3.19f1 with no external bundle dependencies.
A fresh New Haven game in Captain of Industry 0.8.8d (b633) ran with Community
Products 0.1.0 as its only mod and no DLC. The live catalog returned
CommunityProducts.CP_Fish as unlocked and countable and reported KPIE_Fish
as unknown. The game served the expected Fish icon as a PNG. The crate
prefab was included in the bundle. This test did not place Fish cargo in
the world or exercise KPIE save migration.

## KPIE migration

Kayser's Pre-Industrial Era uses Community Products Fish when the library is
enabled and supplies its own Fish otherwise. To migrate an existing KPIE save,
enable Community Products in the save's **Mods & DLCs** screen and load the save.
Keep Community Products enabled after saving the migrated game.
