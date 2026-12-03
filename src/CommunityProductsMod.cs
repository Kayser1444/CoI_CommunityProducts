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
    private static readonly ProductProto.ID SardineFillets = new("CommunityProducts.CP_SardineFillets");
    private static readonly ProductMeshFamilyProto.ID SardineFilletsMesh = new("CommunityProducts.CP_SardineFilletsMesh");
    private static readonly ProductProto.ID CannedSardines = new("CommunityProducts.CP_CannedSardines");
    private static readonly ProductMeshFamilyProto.ID CannedSardinesMesh = new("CommunityProducts.CP_CannedSardinesMesh");

    private static readonly ProductProto.ID Berries = new("CommunityProducts.CP_Berries");
    private static readonly ProductMeshFamilyProto.ID BerriesMesh = new("CommunityProducts.CP_BerriesMesh");

    private const string BerriesAssets = "Assets/CommunityProducts/Berries/";
    private const string Assets = "Assets/CommunityProducts/Fish/";
    private const string SardineFilletsAssets = "Assets/CommunityProducts/SardineFillets/";
    private const string CannedSardinesAssets = "Assets/CommunityProducts/CannedSardines/";
    private const CountableProductStackingMode Stacking = CountableProductStackingMode.StackedAlternating180;

    public CommunityProductsMod(ModManifest manifest) : base(manifest)
    {
    }

    public override void RegisterPrototypes(ProtoRegistrator registrator)
    {
        var db = registrator.PrototypesDb;
        db.Add(new ProductMeshFamilyProto(
            BerriesMesh,
            Proto.Str.Empty,
            ImmutableArray.Create(
                new ProductLodMesh(0, BerriesAssets + "CP_BerriesCrate.prefab", authoredAtFinalSize: true),
                new ProductLodMesh(1, BerriesAssets + "CP_BerriesCrateLod.prefab", authoredAtFinalSize: true)),
            Stacking,
            allowPackingNoise: true,
            castShadows: true));

        db.Add(new CountableProductProto(
            Berries,
            Proto.CreateStr(Berries, "Berries", "Wild berries.", "Raw berry commodity"),
            new CountableProductProto.Gfx(
                BerriesAssets + "CP_Berries.png",
                BerriesMesh,
                new ProductTextures(
                    BerriesAssets + "CP_Berries-albedo.png",
                    Assets + "Berries-normals.png",
                    Assets + "Berries-smoothmetal.png"),
                packingModeOverride: Stacking),
            sourceProduct: Ids.Products.Biomass,
            sourceProductQuantity: PartialQuantity.One));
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

        db.Add(new ProductMeshFamilyProto(
            SardineFilletsMesh,
            Proto.Str.Empty,
            ImmutableArray.Create(
                new ProductLodMesh(0, SardineFilletsAssets + "CP_SardineFillets-LOD0.obj", authoredAtFinalSize: true),
                new ProductLodMesh(1, SardineFilletsAssets + "CP_SardineFillets-LOD1.obj", authoredAtFinalSize: true),
                new ProductLodMesh(2, SardineFilletsAssets + "CP_SardineFillets-LOD2.obj", authoredAtFinalSize: true)),
            CountableProductStackingMode.Auto,
            allowPackingNoise: true,
            castShadows: true));

        db.Add(new CountableProductProto(
            SardineFillets,
            Proto.CreateStr(SardineFillets, "Sardine fillets", "Freshly filleted sardines ready for food production.", "Filleted sardine commodity"),
            new CountableProductProto.Gfx(
                SardineFilletsAssets + "CP_SardineFillets.png",
                SardineFilletsMesh,
                new ProductTextures(
                    SardineFilletsAssets + "CP_SardineFillets-albedo.png",
                    SardineFilletsAssets + "CP_SardineFillets-normals.png",
                    SardineFilletsAssets + "CP_SardineFillets-smoothmetal.png")),
            sourceProduct: Ids.Products.Biomass,
            sourceProductQuantity: PartialQuantity.One));

        db.Add(new ProductMeshFamilyProto(
            CannedSardinesMesh,
            Proto.Str.Empty,
            ImmutableArray.Create(
                new ProductLodMesh(0, CannedSardinesAssets + "CP_CannedSardines-LOD0.obj", authoredAtFinalSize: true),
                new ProductLodMesh(1, CannedSardinesAssets + "CP_CannedSardines-LOD1.obj", authoredAtFinalSize: true),
                new ProductLodMesh(2, CannedSardinesAssets + "CP_CannedSardines-LOD2.obj", authoredAtFinalSize: true)),
            CountableProductStackingMode.Auto,
            allowPackingNoise: true,
            castShadows: true));

        db.Add(new CountableProductProto(
            CannedSardines,
            Proto.CreateStr(CannedSardines, "Canned sardines", "Preserved sardines packed in tins for long-term food storage.", "Canned sardine commodity"),
            new CountableProductProto.Gfx(
                CannedSardinesAssets + "CP_CannedSardines.png",
                CannedSardinesMesh,
                new ProductTextures(
                    CannedSardinesAssets + "CP_CannedSardines-albedo.png",
                    CannedSardinesAssets + "CP_CannedSardines-normals.png",
                    CannedSardinesAssets + "CP_CannedSardines-smoothmetal.png")),
            sourceProduct: Ids.Products.Biomass,
            sourceProductQuantity: PartialQuantity.One));
    }
}
