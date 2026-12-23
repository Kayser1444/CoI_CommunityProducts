using Mafi;
using Mafi.Collections.ImmutableCollections;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace CommunityProducts;

/// <summary>
/// Nuclear and fusion products first made for Fusion Horizon: heavy water and its pressurized
/// forms, deuterium, tritium, helium, fusion fuel and plasma (fluids), and CANDU and DUPIC fuel
/// rods, their spent fuel, industrial isotopes, depleted fission products, plasma modules and
/// Medical supplies IV (unit cargo).
///
/// Names, descriptions, colors, storability, radioactivity and belt quantity are the ones
/// Fusion Horizon 0.3.0 registered under its own IDs (Product_heavy_water and so on). Fusion
/// Horizon keeps its recipes, buildings and research, the Medical supplies IV healthcare values
/// and the decay of Depleted fission products, and loads its old saves through its own migration.
///
/// The unit products use the cargo meshes and albedo maps of Fusion Horizon's prefabs, now drawn
/// through mesh families like the other Community Products cargo. Fusion Horizon's materials had
/// no normal or smoothness map, so all seven share a flat normal map and a matte smoothness map.
/// </summary>
internal static class NuclearAndFusionProducts
{
    internal static readonly ProductProto.ID HeavyWater = new("CommunityProducts.CP_HeavyWater");
    internal static readonly ProductProto.ID HeavyWaterHigh = new("CommunityProducts.CP_HeavyWaterHigh");
    internal static readonly ProductProto.ID HeavyWaterHighTritium = new("CommunityProducts.CP_HeavyWaterHighTritium");
    internal static readonly ProductProto.ID HeavyWaterSuperPressurized = new("CommunityProducts.CP_HeavyWaterSuperPressurized");
    internal static readonly ProductProto.ID Deuterium = new("CommunityProducts.CP_Deuterium");
    internal static readonly ProductProto.ID Helium = new("CommunityProducts.CP_Helium");
    internal static readonly ProductProto.ID HeliumHigh = new("CommunityProducts.CP_HeliumHigh");
    internal static readonly ProductProto.ID Tritium = new("CommunityProducts.CP_Tritium");
    internal static readonly ProductProto.ID FusionCoreFuel = new("CommunityProducts.CP_FusionCoreFuel");
    internal static readonly ProductProto.ID PlasmaDirty = new("CommunityProducts.CP_PlasmaDirty");
    internal static readonly ProductProto.ID RefinedPlasma = new("CommunityProducts.CP_RefinedPlasma");
    internal static readonly ProductProto.ID Plasma = new("CommunityProducts.CP_Plasma");
    internal static readonly ProductProto.ID CanduRod = new("CommunityProducts.CP_CanduRod");
    internal static readonly ProductProto.ID DupicRod = new("CommunityProducts.CP_DupicRod");
    internal static readonly ProductProto.ID DupicSpentFuel = new("CommunityProducts.CP_DupicSpentFuel");
    internal static readonly ProductProto.ID IndustrialIsotopes = new("CommunityProducts.CP_IndustrialIsotopes");
    internal static readonly ProductProto.ID DepletedFissionProducts = new("CommunityProducts.CP_DepletedFissionProducts");
    internal static readonly ProductProto.ID PlasmaModule = new("CommunityProducts.CP_PlasmaModule");
    internal static readonly ProductProto.ID MedicalSupplies4 = new("CommunityProducts.CP_MedicalSupplies4");

    private static readonly ProductMeshFamilyProto.ID CanduRodMesh = new("CommunityProducts.CP_CanduRodMesh");
    private static readonly ProductMeshFamilyProto.ID DupicRodMesh = new("CommunityProducts.CP_DupicRodMesh");
    private static readonly ProductMeshFamilyProto.ID DupicSpentFuelMesh = new("CommunityProducts.CP_DupicSpentFuelMesh");
    private static readonly ProductMeshFamilyProto.ID IndustrialIsotopesMesh = new("CommunityProducts.CP_IndustrialIsotopesMesh");
    private static readonly ProductMeshFamilyProto.ID DepletedFissionProductsMesh = new("CommunityProducts.CP_DepletedFissionProductsMesh");
    private static readonly ProductMeshFamilyProto.ID PlasmaModuleMesh = new("CommunityProducts.CP_PlasmaModuleMesh");
    private static readonly ProductMeshFamilyProto.ID MedicalSupplies4Mesh = new("CommunityProducts.CP_MedicalSupplies4Mesh");

    private const string Assets = "Assets/CommunityProducts/";
    private const string SharedCargo = Assets + "NuclearCargo/";
    private const string BarrelMesh = SharedCargo + "CP_Barrel-LOD0.obj";
    private const string PuckMesh = SharedCargo + "CP_Puck-LOD0.obj";
    private const string BoxMesh = SharedCargo + "CP_Box-LOD0.obj";
    private const string FlatNormals = SharedCargo + "CP_Flat-normals.png";
    private const string MatteSmoothMetal = SharedCargo + "CP_Matte-smoothmetal.png";

    /// <summary>Units carried together on a belt, as in Fusion Horizon.</summary>
    private static readonly Quantity MaxQuantityOnBelt = new(3);

    /// <summary>Same as vanilla Spent Fuel.</summary>
    private const int SpentFuelRadioactivity = 2;

    /// <summary>Same as vanilla Fission Product.</summary>
    private const int FissionProductRadioactivity = 6;

    public static void Register(ProtosDb db)
    {
        AddFluid(db, HeavyWater, "Heavy Water",
            "Heavy Water is a deuterium\u2011enriched form of water used as a neutron moderator in advanced " +
            "nuclear reactors, enabling stable and efficient fission processes.",
            isStorable: true, canBeDiscarded: true,
            color: new ColorRgba(111, 175, 203), pipeColor: new ColorRgba(28, 84, 104), pipeAccentColor: new ColorRgba(143, 232, 255));

        AddFluid(db, HeavyWaterHigh, "Heavy Water (High)",
            "Heavy Water (High) is a form of deuterium-water maintained at high pressures in the " +
            "primary circuit of a CANDU reactor, where it serves as both a moderator and a coolant, " +
            "exiting the reactor as a dense, hot, and energized fluid after absorbing heat from the " +
            "core.",
            isStorable: false, canBeDiscarded: false,
            color: new ColorRgba(120, 191, 208), pipeColor: new ColorRgba(28, 84, 104), pipeAccentColor: new ColorRgba(245, 177, 134));

        AddFluid(db, HeavyWaterHighTritium, "Heavy Water (High, Tritium-rich)",
            "A high-pressure form of heavy water drawn from the coolant loop of a CANDU 3 reactor. " +
            "Prolonged neutron exposure has enriched it with dissolved tritium, so it must be processed " +
            "by a Tritium Separator to recover the tritium and Super-Pressurized Heavy Water before " +
            "either can be reused.",
            isStorable: false, canBeDiscarded: false,
            color: new ColorRgba(125, 140, 199), pipeColor: new ColorRgba(70, 60, 120), pipeAccentColor: new ColorRgba(196, 157, 212));

        AddFluid(db, HeavyWaterSuperPressurized, "Heavy Water (Super-Pressurized)",
            "An even denser, super-pressurized form of heavy water, recovered by a Tritium Separator " +
            "alongside pure Tritium when splitting the tritium-rich coolant drawn from a CANDU 3 " +
            "reactor. Its extra pressure lets a heat exchanger raise ordinary water all the way to " +
            "super-pressurized steam.",
            isStorable: false, canBeDiscarded: false,
            color: new ColorRgba(64, 224, 196), pipeColor: new ColorRgba(12, 92, 82), pipeAccentColor: new ColorRgba(255, 199, 89));

        AddFluid(db, Deuterium, "Deuterium",
            "Deuterium is the heavy isotope of hydrogen, which exists in gaseous form as D₂ molecules. " +
            "It is a light, stable, and non-radioactive gas used in nuclear and scientific applications " +
            "due to its unique isotopic properties.",
            isStorable: true, canBeDiscarded: false,
            color: new ColorRgba(67, 211, 219), pipeColor: new ColorRgba(40, 111, 216), pipeAccentColor: new ColorRgba(195, 207, 247));

        AddFluid(db, Helium, "Helium",
            "Helium is an extremely light, inert, and non-reactive noble gas. It is stable, " +
            "non-flammable, and is used in cryogenic, scientific, and industrial applications due to " +
            "its low density and complete lack of chemical reactivity.",
            isStorable: true, canBeDiscarded: true,
            color: new ColorRgba(138, 156, 160), pipeColor: new ColorRgba(71, 149, 154), pipeAccentColor: new ColorRgba(5, 66, 54));

        AddFluid(db, HeliumHigh, "Helium (High)",
            "Helium (High) at High Pressure is a compressed noble gas brought to high temperatures " +
            "while retaining its complete chemical inertness. Under these conditions, it becomes an " +
            "extremely stable thermal fluid, ideal for advanced cooling systems, heat transfer, and " +
            "industrial processes that require a light, clean gas resistant to extreme temperatures.",
            isStorable: false, canBeDiscarded: false,
            color: new ColorRgba(138, 156, 160), pipeColor: new ColorRgba(71, 149, 154), pipeAccentColor: new ColorRgba(245, 177, 134));

        AddFluid(db, Tritium, "Tritium",
            "Tritium is a radioactive isotope of hydrogen, consisting of one proton and two neutrons. " +
            "It is a light, unstable gas that emits weak beta radiation and is used in nuclear and " +
            "scientific applications, as well as in the production of self-sustaining light sources.",
            isStorable: true, canBeDiscarded: false,
            color: new ColorRgba(130, 77, 194), pipeColor: new ColorRgba(176, 39, 166), pipeAccentColor: new ColorRgba(196, 157, 212));

        AddFluid(db, FusionCoreFuel, "Fusion Core Fuel",
            "Fusion Core Fuel is an advanced fuel for fusion reactors, consisting of an optimized " +
            "mixture of deuterium and tritium. It provides high energy density and enables highly " +
            "efficient fusion reactions, serving as the foundation for next-generation energy systems.",
            isStorable: true, canBeDiscarded: false,
            color: new ColorRgba(141, 63, 227), pipeColor: new ColorRgba(58, 95, 138), pipeAccentColor: new ColorRgba(252, 196, 255));

        AddFluid(db, PlasmaDirty, "Plasma Dirty",
            "An ionized fluid extracted from a fusion reactor, containing gaseous impurities such as " +
            "deuterium, helium, and tritium. The mixture exhibits unstable behavior and irregular " +
            "luminosity due to the presence of light nuclei that have not fully fused. It is used as a " +
            "byproduct of the process or for studies of isotopic recombination.",
            isStorable: false, canBeDiscarded: false,
            color: new ColorRgba(115, 0, 138), pipeColor: new ColorRgba(61, 90, 132), pipeAccentColor: new ColorRgba(43, 50, 61));

        AddFluid(db, RefinedPlasma, "Refined Plasma",
            "High-pressure plasma obtained by purifying raw plasma. It still contains residual " +
            "impurities and helium, making it more stable but not sufficiently pure. It requires a " +
            "further refining step before it can be used in non-nuclear industrial processes.",
            isStorable: false, canBeDiscarded: false,
            color: new ColorRgba(185, 0, 222), pipeColor: new ColorRgba(95, 143, 212), pipeAccentColor: new ColorRgba(0, 62, 157));

        AddFluid(db, Plasma, "Plasma",
            "Fully purified plasma obtained from the final stage of refining treated plasma. It is free " +
            "of impurities and has a stable composition, making it suitable for use in advanced " +
            "industrial processes.",
            isStorable: true, canBeDiscarded: true,
            color: new ColorRgba(226, 88, 255), pipeColor: new ColorRgba(163, 0, 163), pipeAccentColor: new ColorRgba(255, 133, 169));

        AddUnit(db, CanduRod, CanduRodMesh, BarrelMesh, "CANDU Rod",
            "A CANDU fuel rod consisting of compacted uranium-bearing material enclosed in a sturdy " +
            "steel cladding, ready for use in heavy-water reactors.");

        AddUnit(db, DupicRod, DupicRodMesh, BarrelMesh, "DUPIC Rod",
            "A fuel rod fabricated directly from spent light-water-reactor fuel via the OREOX process — " +
            "repeated oxidation/reduction cycles that mechanically pulverize and re-sinter the spent " +
            "fuel into new pellets, without ever chemically separating out plutonium. Still fissile " +
            "enough for a heavy-water-moderated CANDU reactor, though less refined than dedicated CANDU " +
            "or MOX rods. Usable only in CANDU II and CANDU III reactors.");

        AddUnit(db, DupicSpentFuel, DupicSpentFuelMesh, BarrelMesh, "DUPIC Spent Fuel",
            "Spent fuel discharged from a DUPIC Rod burned in a CANDU II or III reactor. Having already " +
            "been irradiated once in a light-water reactor before being refabricated into a DUPIC Rod, " +
            "its isotopic composition is too degraded for the simple mechanical OREOX process to " +
            "recycle a second time — it can no longer be reprocessed back into more DUPIC Rods. It can " +
            "still be reprocessed into Blanket Fuel for a Fast Breeder Reactor's breeding blanket, same " +
            "as regular Spent Fuel or Spent MOX.", radioactivity: SpentFuelRadioactivity);

        AddUnit(db, IndustrialIsotopes, IndustrialIsotopesMesh, PuckMesh, "Industrial Isotopes",
            "A refined mix of fission platinum-group metals (ruthenium, rhodium, palladium) and sealed " +
            "radioactive sources (caesium-137, strontium-90), separated out from Fission Products. " +
            "Stable and safe to store and transport as-is, unlike short-lived medical isotopes such as " +
            "technetium-99m. Used in advanced medical supply manufacturing.", radioactivity: SpentFuelRadioactivity);

        AddUnit(db, DepletedFissionProducts, DepletedFissionProductsMesh, BarrelMesh, "Depleted Fission Products",
            "The residual mix left over after Industrial Isotopes have been separated out of Fission " +
            "Products. Having lost its caesium-137/strontium-90 fraction — the isotopes that dominate " +
            "activity on a human timescale — it becomes safe to dispose of somewhat sooner than " +
            "untreated Fission Products, but must still be kept in radioactive waste storage until it " +
            "decays.", radioactivity: FissionProductRadioactivity);

        AddUnit(db, PlasmaModule, PlasmaModuleMesh, Assets + "PlasmaModule/CP_PlasmaModule-LOD0.obj", "Plasma Module",
            "A sealed glass-encased cartridge containing refined plasma, built to power advanced " +
            "medical equipment such as plasma scalpels and sterilization systems — plasma medicine " +
            "devices use sealed modules like this rather than raw plasma directly.");

        AddUnit(db, MedicalSupplies4, MedicalSupplies4Mesh, BoxMesh, "Medical Supplies IV",
            "The most advanced tier of medical supplies, combining Industrial Isotopes for nuclear " +
            "medicine (diagnostics, radiotherapy) with Plasma Modules for advanced plasma-based medical " +
            "equipment such as plasma scalpels and sterilization systems.");
    }

    private static void AddFluid(
        ProtosDb db, ProductProto.ID id, string name, string description,
        bool isStorable, bool canBeDiscarded,
        ColorRgba color, ColorRgba pipeColor, ColorRgba pipeAccentColor)
    {
        string folder = Assets + id.Value.Substring("CommunityProducts.CP_".Length) + "/";
        db.Add(new FluidProductProto(
            id,
            Proto.CreateStr(id, name, description, "Nuclear or fusion fluid"),
            isStorable: isStorable,
            canBeDiscarded: canBeDiscarded,
            isWaste: false,
            graphics: new FluidProductProto.Gfx(
                prefabPath: Option<string>.None,
                customIconPath: folder + id.Value.Substring("CommunityProducts.".Length) + ".png",
                color: color,
                transportColor: pipeColor,
                transportAccentColor: pipeAccentColor)));
    }

    private static void AddUnit(
        ProtosDb db, ProductProto.ID id, ProductMeshFamilyProto.ID meshFamily, string meshPath,
        string name, string description, int radioactivity = 0)
    {
        string key = id.Value.Substring("CommunityProducts.".Length);
        string folder = Assets + key.Substring("CP_".Length) + "/";
        db.Add(new ProductMeshFamilyProto(
            meshFamily,
            Proto.Str.Empty,
            ImmutableArray.Create(new ProductLodMesh(0, meshPath, authoredAtFinalSize: true)),
            CountableProductStackingMode.Auto,
            allowPackingNoise: false,
            castShadows: true));

        db.Add(new CountableProductProto(
            id,
            Proto.CreateStr(id, name, description, "Nuclear or fusion unit product"),
            new CountableProductProto.Gfx(
                folder + key + ".png",
                meshFamily,
                new ProductTextures(folder + key + "-albedo.png", FlatNormals, MatteSmoothMetal)),
            maxQuantityPerTransportedProduct: MaxQuantityOnBelt,
            isStorable: true,
            radioactivity: radioactivity,
            isWaste: false));
    }
}
