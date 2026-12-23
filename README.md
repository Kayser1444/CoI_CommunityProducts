# Community Products

Community Products is a dependency for Captain of Industry mods. The catalog defines shared commodities for compatible mods. Producers and recipes can use the same product ID across mods. All product IDs remain registered even when hidden from pickers. Consuming mods define how players produce, process, and use it.

## Use products in a mod

Declare "CommunityProducts >= 0.2.1" for the nuclear and fusion products, "CommunityProducts >= 0.2.0" for automatic filtering, "CommunityProducts >= 0.1.6" for Natural gas, "CommunityProducts >= 0.1.2" for the two sardine products or "CommunityProducts >= 0.1.0" for Fish alone under mod_dependencies in the consuming mod's manifest. Construct a ProductProto.ID from the shared product ID and use it in recipes or look up the product in the prototype database. The manifest dependency supplies the load order and a separate assembly reference is unnecessary.

### Product visibility

Storage and other pickers that use the game’s UI unlock list hide unused CP products. CP checks recipes, food, crops, terrain materials, world mines, contracts, quick trades, research unlocks and existing stock at session start. A dependency or ID lookup alone does not signal use.

For products handled only by custom code, mark each product during prototype registration. This also covers products first created after the game starts.

```csharp
var fish = registrator.PrototypesDb.GetOrThrow<ProductProto>(
    new ProductProto.ID("CommunityProducts.CP_Fish"));
((INotInitializedProto)fish).AddTags(Tag.Create<ProductProto>("CommunityProducts.InUse"));
```

Use `Mafi.Core.Products` and `Mafi.Core.Prototypes`. The tag does not bypass research.

- `cp_status` lists visibility and the first detected use of each product.
- `cp_show_all` restores unused products hidden by CP for the current session.
- `cp_hide_unused` resumes automatic filtering.

Reopen the picker after switching modes. These commands leave research, recipes and simulation unlocks unchanged. The filter uses the private UI unlock cache. If the game changes that field, CP skips filtering and logs a warning.

### Catalog

Current shared products:
- `CommunityProducts.CP_PaddyRice` — Paddy rice (loose cargo, harvested rice grain for milling).
- `CommunityProducts.CP_WhiteRice` — White rice (unit cargo, milled rice packed in sacks).
- `CommunityProducts.CP_Berries` (v0.1.3) — Berries (wild berries for gathering, food, and processing mods).
- `CommunityProducts.CP_Fish` — Fish (raw caught fish; intended producers: fishing mods such as KPIE and Modern Fishing; consumers: processing/food mods).
- `CommunityProducts.CP_SardineFillets` — Sardine fillets (filleted sardines; intended producers: fishing docks/processing mods such as Modern Fishing; consumers: canneries and food production mods).
- `CommunityProducts.CP_CannedSardines` — Canned sardines (preserved tinned sardines; intended producers: fish factories/canneries such as Modern Fishing; consumers: settlement food mods and trade contracts).
- `CommunityProducts.CP_LithiumOre` (v0.1.5) — Lithium ore (loose cargo, raw lithium-bearing rock mined from ore deposits; intended producers: mining/world-map deposit mods such as Recipes++; consumers: lithium refining and chemical processing mods).
- `CommunityProducts.CP_RefinedLithium` (v0.1.5) — Refined lithium (loose cargo, processed lithium metal granules refined from ore or brine; intended producers: lithium refining/evaporation mods such as Recipes++; consumers: battery, electronics, and advanced manufacturing mods).
- `CommunityProducts.CP_NaturalGas` (v0.1.6) — Natural gas (fluid, raw untreated gas as extracted from underground deposits; distinct from vanilla Fuel Gas, which is the refined product; intended producers: gas wells and World Map rigs in geology/extraction mods such as Geology & Reservoir Engineering; consumers: gas treatment into Fuel Gas, boilers, generators, flares, and ship fuel in energy and chemistry mods).
- `CommunityProducts.CP_HeavyWater` (v0.2.1) — Heavy Water (fluid, deuterium-enriched water used as a reactor moderator; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: heavy-water reactors and deuterium extraction).
- `CommunityProducts.CP_HeavyWaterHigh` (v0.2.1) — Heavy Water (High) (fluid, not storable; hot high-pressure coolant leaving a CANDU core; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: steam generators).
- `CommunityProducts.CP_HeavyWaterHighTritium` (v0.2.1) — Heavy Water (High, Tritium-rich) (fluid, not storable; coolant enriched with tritium by long neutron exposure; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: tritium separation).
- `CommunityProducts.CP_HeavyWaterSuperPressurized` (v0.2.1) — Heavy Water (Super-Pressurized) (fluid, not storable; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: super-pressurized steam generation).
- `CommunityProducts.CP_Deuterium` (v0.2.1) — Deuterium (fluid; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: fusion fuel and isotope chemistry).
- `CommunityProducts.CP_Helium` (v0.2.1) — Helium (fluid; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: fusion cooling loops, cryogenics and venting).
- `CommunityProducts.CP_HeliumHigh` (v0.2.1) — Helium (High) (fluid, not storable; hot helium leaving a fusion reactor; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: steam generators).
- `CommunityProducts.CP_Tritium` (v0.2.1) — Tritium (fluid; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: fusion fuel).
- `CommunityProducts.CP_FusionCoreFuel` (v0.2.1) — Fusion Core Fuel (fluid, deuterium-tritium fuel mix; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: fusion reactors).
- `CommunityProducts.CP_PlasmaDirty` (v0.2.1) — Plasma Dirty (fluid, not storable; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: plasma refining).
- `CommunityProducts.CP_RefinedPlasma` (v0.2.1) — Refined Plasma (fluid, not storable; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: plasma production).
- `CommunityProducts.CP_Plasma` (v0.2.1) — Plasma (fluid; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: plasma modules, incinerators and advanced manufacturing).
- `CommunityProducts.CP_CanduRod` (v0.2.1) — CANDU Rod (unit cargo, natural-uranium fuel rod; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: heavy-water reactors).
- `CommunityProducts.CP_DupicRod` (v0.2.1) — DUPIC Rod (unit cargo, fuel rod refabricated from spent fuel; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: heavy-water reactors).
- `CommunityProducts.CP_DupicSpentFuel` (v0.2.1) — DUPIC Spent Fuel (unit cargo, radioactive; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: fast breeder blanket fuel and waste storage).
- `CommunityProducts.CP_IndustrialIsotopes` (v0.2.1) — Industrial Isotopes (unit cargo, radioactive; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: medical, research and manufacturing recipes).
- `CommunityProducts.CP_DepletedFissionProducts` (v0.2.1) — Depleted Fission Products (unit cargo, radioactive; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: waste storage).
- `CommunityProducts.CP_PlasmaModule` (v0.2.1) — Plasma Module (unit cargo, plasma sealed into a module that assembly plants can take; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: advanced assembly recipes).
- `CommunityProducts.CP_MedicalSupplies4` (v0.2.1) — Medical Supplies IV (unit cargo; intended producers: CANDU, fusion and reprocessing chains such as Fusion Horizon; consumers: healthcare and settlement mods; each consuming mod sets its own healthcare values).

## Cargo graphics guidelines

Use the [cargo graphics guidelines](docs/dev/cargo-graphics-guidelines.md) to match vanilla cargo on belts, design stacks and loose piles, and verify triangle counts and LODs in game.

## Texture guidelines

- Cap cargo textures at **512×512** and product icons at **256×256** in Unity. Use smaller maps when the detail holds up in game. Keep higher-resolution source art when it helps future edits and set the limits in the Unity importer.
- Use Unity's **Normal Quality** texture compression for the Windows build. Use **BC1 (DXT1)** for opaque color maps and **BC3 (DXT5)** or **BC7** when a color map needs alpha. Import standard normal maps as **Normal Map**. For standard loose cargo using the shared pile shader, import authored normal textures as **Default**, with sRGB off and **BC7** compression. Import packed masks as linear textures with sRGB off.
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
