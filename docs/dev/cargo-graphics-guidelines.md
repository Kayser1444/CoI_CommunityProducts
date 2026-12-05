# Cargo graphics guidelines

Use a vanilla product of the same cargo type as your scale template. Put the
new product and the vanilla reference side by side on the same belt tier and
check them at the same camera angle. Match how much of the belt slot the cargo
fills, how high it sits, and how much clearance it leaves.

## Unit cargo on flat belts

- Fill the slot footprint about as much as the reference cargo does. Match the
  reference's height per unit and check that all mesh detail levels sit on the
  belt at the same height. A unit can depict several physical packages. Judge
  the footprint and height of the whole bundle.
- Use the reference height appropriate to the package. Vanilla Cement is about
  **0.33 m per unit**. White Rice is **0.31 m** after slightly compressing the
  sacks and uses Cement as its reference.
- Compare one-, two-, and three-unit loads on T1, T2, and T3 belts. Check both
  the top view and the profile. Stacked packages should appear supported, with
  broad contact surfaces and a little variation in alignment where it suits the
  packaging. Check the same cargo on unit storage shelves and a flatbed truck.
- Pack sacks close enough that their edges appear to touch. Add a narrow contact
  shadow to the color texture to show the seam between sacks. Use textures for
  stitching, folds, lettering, and other features that do not change the
  silhouette. White Rice uses two interlocking layers of five sacks with shaded
  seams to keep each sack visible in a packed bundle.

## Loose cargo on U-shaped belts

- Match the width, length, and profile of the appropriate vanilla belt pile.
  Check how much of the slot the pile fills at each belt tier and how its shape
  scales with the amount carried. Reuse an existing pile mesh family when its
  shape fits. Paddy Rice uses the same smooth-pile meshes and LODs as potatoes.
- Check the material in loose storage as well as on belts. Set the surface
  detail to the real relative size of the material. Paddy Rice should read as
  finer grain than potatoes even when their belt piles share the same geometry.
  Judge this from normal play distance and close up.
- For standard loose storage, match the reference material's texture dimensions,
  formats, and color space exactly so the game can put it in the same texture
  array. Paddy Rice uses a 512×512 BC1 color map, a 512×512 linear BC7 normal
  texture, and a 256×256 linear BC3 mask, all with mipmaps. Verify the actual
  imported Windows formats in Unity. See the [texture guidelines](../../README.md#texture-guidelines).

## Triangle budgets and LOD

- Count triangles on the imported Unity mesh for one rendered cargo unit or
  loose pile. The mesh budget is **500 at LOD0, 100 at LOD1, and 12 at LOD2**.
  Keep a full visible stack **under 500 cargo triangles at the closest LOD**.
  If the renderer repeats the same mesh three times, that means at most
  **166 triangles per unit**. White Rice uses **160 / 100 / 12 triangles per
  unit** and draws **480 triangles** when three units stack at LOD0.
- Keep the same overall footprint and height when switching meshes. Reduce
  detail in steps and preserve the silhouette and identifying colors. A far
  mesh can use the bundle outline with the individual packages baked into the
  color texture.
- Check near, mid, and far zoom in game. Cargo switches LOD by screen density
  in pixels per metre, so the apparent transition distance varies with zoom,
  field of view, and resolution. A family that reuses vanilla meshes should
  use the vanilla LOD ladder unless there is a specific reason to change it.

## Hub catalog images

Prepare both images for every new product before publishing its Hub table row.
Use the approved product icon in a **128×128 PNG** and render the final in-game
cargo mesh and material in a **64×64 PNG**. Keep the background transparent in
both images and center the subject with a small margin.

Follow the Hub maintenance workflow to checkpoint the current Markdown and
upload the two PNGs. Add the Hub image URLs to the product's Icon and Cargo
preview cells. Reload the public table and verify that both images are in the
correct row and load at the intended dimensions.

## Review a cargo asset

1. Record the vanilla reference, imported triangle counts, and full-stack
   triangle count in [ASSET_PROVENANCE.md](../../ASSET_PROVENANCE.md).
2. Rebuild the Unity bundle and load Community Products on its own to confirm
   the product and icon load. Use a disposable sandbox and the local Community
   Products Test Mod for production and display checks.
3. Compare belt coverage, height, and stacking with the vanilla reference.
   Inspect shelves or a loose storage bin and the appropriate truck body.
   Zoom out to check the LOD transitions and keep screenshots where they help
   reviewers compare the result.
