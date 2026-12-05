# Community Products contributor instructions

## Keep the library data-only

- Use the existing `DataOnlyMod` entry point to register shared product prototypes and their presentation assets. Community Products must load on its own with the base game.
- Add a product when multiple mods can use the same commodity. Explain the intended producers and consumers in the contribution and check the existing catalog before adding a new ID.
- Keep production, recipes, buildings, vehicles, food rules, research, and progression in consuming mods. Keep runtime patches, services, and consumer-specific save migrations in those mods as well.
- Consuming mods should declare `CommunityProducts` as a manifest dependency and look up the product by ID. An optional dependency makes sense when the consumer has a working fallback.

## Names and compatibility

- Name new product IDs `CommunityProducts.CP_<ProductName>` using PascalCase after `CP_`. Use product keys like `CP_Fish` and `CP_DriedFish`. Give new supporting prototype IDs the same namespace and prefix, for example `CommunityProducts.CP_DriedFishMesh`.
- Once a prototype ships on Captain of Industry Hub, its ID and availability are permanent compatibility commitments. Never rename or remove that prototype, including supporting prototypes such as mesh families. Other mods may look up those IDs during initialization, and existing saves may store references to them. Missing IDs can prevent dependent mods from initializing and cause saves to fail to load.
- If a product needs a replacement, add it under a new ID and retain the original prototype under its published ID. Treat a product's type, unit, and meaning as part of the shared contract. Coordinate changes to these with maintainers and consuming mods.
- Use natural player-facing names without prefixes. Add English name and description strings and update the shipped files in `Translations/` for the new keys. Fish uses `CommunityProducts.CP_Fish__name` and `CommunityProducts.CP_Fish__desc`.

## Product assets

- Put new Unity assets under `Unity/Assets/CommunityProducts/<ProductName>/`. Use descriptive `CP_` names for new project-owned assets, such as `CP_DriedFish.png` and `CP_DriedFishCrate.prefab`. If an existing asset moves, update its references together.
- Follow the [cargo graphics guidelines](docs/dev/cargo-graphics-guidelines.md). Use comparable vanilla cargo to set belt coverage, footprint, height, and storage fit. Count triangles on the imported mesh and keep each cargo mesh within the **500 / 100 / 12** LOD budgets and a full close-up stack **under 500 triangles**. Reuse shared meshes and put surface detail into textures where practical.
- Commit source assets and their Unity `.meta` files together. Record who made each asset, where it came from, and its applicable terms in `ASSET_PROVENANCE.md`. Keep runtime bundles self-contained and out of Git, along with compiled DLLs, Unity caches, and release ZIPs.

## Textures

- Follow the [texture guidelines in the README](README.md#texture-guidelines). Default to compressed cargo maps at **512×512 or smaller** and UI icons at **256×256 or smaller**. Set the limits in Unity so the bundle uses the intended dimensions even when the source art is larger.
- Use Normal Quality compression for Standalone Windows. Keep cargo mipmaps enabled and disable them for UI-only icons. Reuse common maps and include only the maps the shipped assets use.
- Verify the imported dimensions and compression, compare bundle sizes after a rebuild, and check the art at its in-game display scale. Compare ZIP sizes during release packaging. Document any exception with its visual benefit and measured size increase.

## Hub catalog

- Include both images in every new product row when publishing the Hub description. Use a transparent **128×128 PNG** for the product icon and a transparent **64×64 PNG** for the cargo preview. Follow the [Hub catalog image guidelines](docs/dev/cargo-graphics-guidelines.md#hub-catalog-images).

## Verify the contribution

- Build the C# project in Debug. If presentation assets changed, rebuild the bundle in the Unity Editor version recorded in `Unity/ProjectSettings/ProjectVersion.txt` and check `mafi_bundles.manifest` lists the bundle.
- Load Community Products by itself and check that the new product registers and its icon loads. For new cargo art, check the mesh and stacking in game. When a consuming mod already integrates the product, verify that it resolves the same ID.
- Update the README when changing how mod authors consume the library. Keep packaging and publication separate from ordinary contributions.
