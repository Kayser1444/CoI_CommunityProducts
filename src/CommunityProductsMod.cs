using Mafi;
using Mafi.Base;
using Mafi.Collections.ImmutableCollections;
using Mafi.Core.Mods;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace CommunityProducts;

public sealed class CommunityProductsMod : DataOnlyMod
{
    private static readonly ProductProto.ID Fish = new("CommunityProducts.CP_Fish");
    private static readonly ProductMeshFamilyProto.ID FishMesh = new("CommunityProducts.FishMesh");

    private const string Assets = "Assets/CommunityProducts/Fish/";
    private const CountableProductStackingMode Stacking = CountableProductStackingMode.StackedAlternating180;

    public CommunityProductsMod(ModManifest manifest) : base(manifest)
    {
    }

    public override void RegisterPrototypes(ProtoRegistrator registrator)
    {
        var db = registrator.PrototypesDb;
        db.Add(new ProductMeshFamilyProto(
            FishMesh,
            Proto.Str.Empty,
            ImmutableArray.Create(new ProductLodMesh(0, Assets + "FishCrateProof.prefab", authoredAtFinalSize: true)),
            Stacking,
            allowPackingNoise: true,
            castShadows: true));

        db.Add(new CountableProductProto(
            Fish,
            Proto.CreateStr(Fish, "Fish", "Freshly caught fish.", "Raw fish commodity"),
            new CountableProductProto.Gfx(
                Assets + "Fish.png",
                FishMesh,
                new ProductTextures(
                    Assets + "FishCargo-albedo-v1.png",
                    Assets + "Berries-normals.png",
                    Assets + "Berries-smoothmetal.png"),
                packingModeOverride: Stacking),
            sourceProduct: Ids.Products.Biomass,
            sourceProductQuantity: PartialQuantity.One));
    }
}
