# Community Products

Community Products is a dependency for Captain of Industry mods. The first draft defines one storable, countable commodity, Fish. Producers and recipes can use the same product ID across mods. Fish is available by default. Consuming mods define how players produce, process, and use it.

## Use Fish in a mod

Declare "CommunityProducts >= 0.1.0" in the consuming mod's manifest under mod_dependencies. Construct a ProductProto.ID from "CommunityProducts.CP_Fish" and use it in recipes or look up the product in the prototype database. The manifest dependency supplies the load order and a separate assembly reference is unnecessary.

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
