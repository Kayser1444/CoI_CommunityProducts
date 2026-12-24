using Mafi;
using Mafi.Base;
using Mafi.Collections.ImmutableCollections;
using Mafi.Core.GameLoop;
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

    private static readonly ProductProto.ID PaddyRice = new("CommunityProducts.CP_PaddyRice");
    private static readonly ProductMeshFamilyProto.ID PaddyRiceMesh = new("CommunityProducts.CP_PaddyRiceMesh");
    private static readonly ProductProto.ID WhiteRice = new("CommunityProducts.CP_WhiteRice");
    private static readonly ProductMeshFamilyProto.ID WhiteRiceMesh = new("CommunityProducts.CP_WhiteRiceMesh");

    private static readonly ProductProto.ID LithiumOre = new("CommunityProducts.CP_LithiumOre");
    private static readonly ProductMeshFamilyProto.ID LithiumOreMesh = new("CommunityProducts.CP_LithiumOreMesh");
    private static readonly ProductProto.ID RefinedLithium = new("CommunityProducts.CP_RefinedLithium");
    private static readonly ProductMeshFamilyProto.ID RefinedLithiumMesh = new("CommunityProducts.CP_RefinedLithiumMesh");

    private static readonly ProductProto.ID NaturalGas = new("CommunityProducts.CP_NaturalGas");

    private const string PaddyRiceAssets = "Assets/CommunityProducts/PaddyRice/";
    private const string WhiteRiceAssets = "Assets/CommunityProducts/WhiteRice/";
    private const string LithiumOreAssets = "Assets/CommunityProducts/LithiumOre/";
    private const string RefinedLithiumAssets = "Assets/CommunityProducts/RefinedLithium/";
    private const string NaturalGasAssets = "Assets/CommunityProducts/NaturalGas/";
    private const string BerriesAssets = "Assets/CommunityProducts/Berries/";
    private const string Assets = "Assets/CommunityProducts/Fish/";
    private const string SardineFilletsAssets = "Assets/CommunityProducts/SardineFillets/";
    private const string CannedSardinesAssets = "Assets/CommunityProducts/CannedSardines/";
    private const CountableProductStackingMode Stacking = CountableProductStackingMode.StackedAlternating180;

    public CommunityProductsMod(ModManifest manifest) : base(manifest)
    {
    }

    public override void EarlyInit(DependencyResolver resolver)
    {
        resolver.Resolve<IGameLoopEvents>().RegisterRendererInitState(
            this, () => ProductVisibility.Initialize(resolver));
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

        RegisterRice(db);
        RegisterLithium(db);
        RegisterNaturalGas(db);
        NuclearAndFusionProducts.Register(db);
    }

    private static void RegisterRice(ProtosDb db)
    {
        // Potatoes use the smooth loose pile. Share its LODs and keep the existing Community Products family ID.
        var potatoPile = db.GetOrThrow<ProductMeshFamilyProto>(Ids.Products.MeshFamilies.PileSmooth);
        db.Add(new ProductMeshFamilyProto(
            PaddyRiceMesh,
            Proto.Str.Empty,
            potatoPile.LodMeshes,
            CountableProductStackingMode.Auto,
            allowPackingNoise: false,
            castShadows: false));

        db.Add(new LooseProductProto(
            PaddyRice,
            Proto.CreateStr(PaddyRice, "Paddy rice", "Harvested rice grain with the husk still on, ready for milling.", "Unhulled rice grain"),
            isDumpedOnTerrainByDefault: false,
            isStorable: true,
            graphics: new LooseProductProto.Gfx(
                PaddyRiceAssets + "CP_PaddyRicePile.mat",
                ColorRgba.Empty,
                PaddyRiceMesh,
                particleColor: new ColorRgba(177, 130, 59),
                customIconPath: PaddyRiceAssets + "CP_PaddyRice.png"),
            sourceProduct: Ids.Products.Biomass,
            sourceProductQuantity: PartialQuantity.One));

        db.Add(new ProductMeshFamilyProto(
            WhiteRiceMesh,
            Proto.Str.Empty,
            ImmutableArray.Create(
                new ProductLodMesh(0, WhiteRiceAssets + "CP_WhiteRiceSack-LOD0.obj", authoredAtFinalSize: true),
                new ProductLodMesh(1, WhiteRiceAssets + "CP_WhiteRiceSack-LOD1.obj", authoredAtFinalSize: true),
                new ProductLodMesh(2, WhiteRiceAssets + "CP_WhiteRiceSack-LOD2.obj", authoredAtFinalSize: true)),
            CountableProductStackingMode.Stacked,
            allowPackingNoise: true,
            castShadows: true));

        db.Add(new CountableProductProto(
            WhiteRice,
            Proto.CreateStr(WhiteRice, "White rice", "Milled rice with the husk and bran removed, packed in sacks.", "Bagged milled rice"),
            new CountableProductProto.Gfx(
                WhiteRiceAssets + "CP_WhiteRice.png",
                WhiteRiceMesh,
                new ProductTextures(
                    WhiteRiceAssets + "CP_WhiteRice-albedo.png",
                    WhiteRiceAssets + "CP_WhiteRice-normals.png",
                    WhiteRiceAssets + "CP_WhiteRice-smoothmetal.png"),
                packingModeOverride: CountableProductStackingMode.Stacked),
            sourceProduct: Ids.Products.Biomass,
            sourceProductQuantity: PartialQuantity.One));
    }

    private static void RegisterLithium(ProtosDb db)
    {
        var roughPile = db.GetOrThrow<ProductMeshFamilyProto>(Ids.Products.MeshFamilies.PileRough);
        db.Add(new ProductMeshFamilyProto(
            LithiumOreMesh,
            Proto.Str.Empty,
            roughPile.LodMeshes,
            CountableProductStackingMode.Auto,
            allowPackingNoise: false,
            castShadows: false));

        db.Add(new LooseProductProto(
            LithiumOre,
            Proto.CreateStr(LithiumOre, "Lithium ore", "Raw lithium-bearing rock mined from ore deposits, ready for processing.", "Raw lithium ore"),
            isDumpedOnTerrainByDefault: false,
            isStorable: true,
            graphics: new LooseProductProto.Gfx(
                LithiumOreAssets + "CP_LithiumOrePile.mat",
                ColorRgba.Empty,
                LithiumOreMesh,
                particleColor: new ColorRgba(124, 148, 162),
                customIconPath: LithiumOreAssets + "CP_LithiumOre.png")));

        var smoothPile = db.GetOrThrow<ProductMeshFamilyProto>(Ids.Products.MeshFamilies.PileSmooth);
        db.Add(new ProductMeshFamilyProto(
            RefinedLithiumMesh,
            Proto.Str.Empty,
            smoothPile.LodMeshes,
            CountableProductStackingMode.Auto,
            allowPackingNoise: false,
            castShadows: false));

        db.Add(new LooseProductProto(
            RefinedLithium,
            Proto.CreateStr(RefinedLithium, "Refined lithium", "Processed lithium metal granules refined from lithium ore or brine.", "Refined lithium commodity"),
            isDumpedOnTerrainByDefault: false,
            isStorable: true,
            graphics: new LooseProductProto.Gfx(
                RefinedLithiumAssets + "CP_RefinedLithiumPile.mat",
                ColorRgba.Empty,
                RefinedLithiumMesh,
                particleColor: new ColorRgba(192, 208, 220),
                customIconPath: RefinedLithiumAssets + "CP_RefinedLithium.png")));
    }

    private static void RegisterNaturalGas(ProtosDb db)
    {
        // Raw gas as extracted. Vanilla Fuel Gas remains the treated product, so consuming mods can convert one into the other.
        db.Add(new FluidProductProto(
            NaturalGas,
            Proto.CreateStr(NaturalGas, "Natural gas", "Raw, untreated natural gas as extracted from underground deposits.", "Raw natural gas"),
            isStorable: true,
            canBeDiscarded: true,
            isWaste: false,
            graphics: new FluidProductProto.Gfx(
                prefabPath: Option<string>.None,
                customIconPath: NaturalGasAssets + "CP_NaturalGas.png",
                color: new ColorRgba(64, 187, 229, 255),
                transportColor: new ColorRgba(50, 200, 235, 255),
                transportAccentColor: new ColorRgba(170, 230, 250, 255))));
    }
}
