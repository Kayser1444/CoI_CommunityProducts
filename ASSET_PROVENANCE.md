# Fish assets

The Fish icon, crate prefab, cargo material and albedo, and shared crate mesh, normal map and smoothness map were copied from Kayser's Pre-Industrial Era. They retain their Unity GUIDs so references inside the prefab and material resolve. The crate mesh and maps are included solely as dependencies for Fish. See KPIE's ASSET_PROVENANCE.md entries for the Fish product icon, Fisherman crate and cast/cargo refinement for the original authoring history.

KPIE's Fish provenance records COI-Keep for the icon source, crate and cargo
albedo, and applicable OpenAI service terms for generated imagery. The asset
copy is owner-authorized and carries those recorded terms forward. The copied
LICENSE.md preserves KPIE's repository-level COI-Open notice.

## Mod thumbnail

The temporary cream double-border thumbnail was generated with OpenAI ImageGen and exported as a 256 × 256 PNG. It uses original lettering and framing and includes no game artwork.

## Sardine fillets and Canned sardines assets

`CP_SardineFillets.png` and `CP_CannedSardines.png` are custom 2D product icons
created by Mori from Modern Fishing and contributed under the repository's
`LICENSE.md` terms.

The matching 3D LOD meshes and PBR textures (`CP_SardineFillets-LOD0..2.obj`,
`CP_CannedSardines-LOD0..2.obj`, and `-albedo`/`-normals`/`-smoothmetal.png`)
created by Mori from Modern Fishing under `LICENSE.md`:
- `CP_SardineFillets`: small 5-fillet pile (LOD0 `480` tris, LOD1 `72` tris, LOD2 `12` tris).
- `CP_CannedSardines`: single rounded tin can (LOD0 `456` tris, LOD1 `32` tris, LOD2 `12` tris).

## Berries assets

The Berries icon, crate prefabs, distant mesh, material, and albedo are copied
from Kayser's Pre-Industrial Era with their Unity metadata. The crates reuse the
existing Fish bundle's crate mesh and normal/smoothness textures where shared.
Both Berries meshes use 12 triangles. KPIE's Berries product provenance records
the original procedural berry art, the project-owned plank texture, the
ImageGen-generated icon, and COI-Keep terms.

## Rice assets

The Paddy rice and White rice icons were generated with OpenAI ImageGen from
the approved rice cargo concept. The White rice meshes, cargo textures, and
Paddy rice material are original Community Products assets created for this
mod under the repository license.

- Paddy rice references the same vanilla smooth-pile meshes and LODs as
  potatoes and retains its own fine-grained material.
- One White rice unit is rendered as ten sewn cloth sacks in two interlocking
  layers of five. The sacks have broad, square shoulders and the lower layer
  is compressed for a 0.31 m total unit height. The two nearest meshes use 160 and 100
  triangles per unit. A three-unit stack uses at most 480 triangles.
  The far mesh uses a 12-triangle
  silhouette with the group baked into its texture. A broad teal band sits
  between the red 白米 marking and the lower seam in portrait alignment.
  Vanilla stacking noise gives the stacked units a slight yaw and offset.

The cargo color and normal maps are 512×512 and use mipmaps. Paddy rice
uses the vanilla loose-storage formats for all three maps, including a BC7
normal map and a 256×256 DXT5 smoothness and metalness map. The icons
import at 256 pixels with an alpha channel and no mipmaps.

## Lithium ore and Refined lithium assets

`CP_LithiumOre.png` and `CP_RefinedLithium.png` are custom 2D product icons
and `CP_LithiumOre-*` / `CP_RefinedLithium-*` are original procedural loose
pile PBR maps (`512×512` RGB albedo, `512×512` linear BC7 seamless normal map,
`256×256` linear DXT5 smoothness/metalness map) contributed by Mori from
Recipes++ under the repository's `LICENSE.md` terms.

- Lithium ore (`CP_LithiumOreMesh`) reuses the vanilla `PileRough` loose-pile
  mesh family and LOD ladder with its own dark slate and spodumene ore material
  sharing the loose-pile shader.
- Refined lithium (`CP_RefinedLithiumMesh`) reuses the vanilla `PileSmooth`
  loose-pile mesh family and LOD ladder with its own silvery-cyan granular
  material sharing the loose-pile shader.
- Icons import at `256×256` DXT5 with alpha and no mipmaps; cargo textures match the
  vanilla loose-storage formats (`512×512` BC1 color, `512×512` linear BC7
  normal, `256×256` linear DXT5 smoothness/metalness, mipmaps enabled).

## Natural gas assets

`CP_NaturalGas.png` is the 64×64 Natural Gas product icon from Ulisse Wolf's
Geology & Reservoir Engineering (`Assets/Geothermal/NaturalGas.png`),
contributed by its author under the repository's `LICENSE.md` terms. It is a
recolored, hue-shifted variant of the vanilla Fuel Gas icon (same canister and
flame silhouette, shifted to blue). The vanilla artwork it derives from remains
MaFi Games' property; `LICENSE.md` grants no rights in game assets, and its use
here relies on the Captain of Industry Modding Policy.

- Natural gas is a fluid product and has no cargo mesh, cargo textures, or
  triangle budget. Pipes and tanks use the colors set in code, sampled from the
  icon.
- The icon imports with alpha and no mipmaps under the shared `256` icon cap,
  so it stays at its native `64×64`.
- `docs/other/coi-hub/natural-gas-icon-128.png` is the Hub catalog icon: the
  same art upscaled to `116×116` with premultiplied-alpha Lanczos resampling and
  centered on a transparent `128×128` canvas. It is not part of the game bundle.

## Nuclear and fusion product assets

The 12 product icons (`CP_<Product>.png`, 64 × 64) and the six cargo albedo
maps (`CP_<Product>-albedo.png`, 1024 × 1024 source, imported at 512) were
copied from Fusion Horizon by Ulisse Wolf (`Assets/FusionHorizon/ProductIcons`
and `Assets/FusionHorizon/RawMeshSource`), which is under the same COI-Open 1.0
license. Credit to Ulisse Wolf is kept under its condition 4.

No cargo mesh is copied. Fusion Horizon's product prefabs used meshes taken
from the game's files, so the unit products reference the game's own assets
instead: the vanilla Barrel (CANDU Rod, DUPIC Rod, DUPIC Spent Fuel, Depleted
Fission Products), Puck (Industrial Isotopes) and Box (Medical Supplies IV)
mesh families.

`NuclearCargo/CP_Flat-normals.png` and `NuclearCargo/CP_Matte-smoothmetal.png`
(64 × 64) are flat maps generated for this repository. They reproduce Fusion
Horizon's materials, which had no normal or smoothness map (Standard shader,
metallic 0, smoothness 0.5).

### Imported vanilla cargo geometry

Measured from the installed game bundle `shared_5bb6` by summing submesh
index counts and dividing by three. The close-up load uses three LOD0 units.
The separate vanilla stack mesh is listed independently.

| Vanilla family | LOD0 | LOD1 | LOD2 | Three units | Stack mesh |
| --- | ---: | ---: | ---: | ---: | ---: |
| Barrel | 60 | 22 | 10 | 180 | 16 |
| Puck | 60 | 22 | 10 | 180 | 10 |
| Box | 12 | — | — | 36 | 10 |

The vanilla Box family registers only LOD0. Barrel is 1 m high per unit
with triangular packing. Puck and Box are 0.33 m high per unit.
