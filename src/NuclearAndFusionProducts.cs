using Mafi;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace CommunityProducts;

/// <summary>
/// Heavy water, deuterium, tritium and helium: substances that any nuclear, fusion or cryogenics
/// mod can produce or consume. First made for Fusion Horizon, with the names, descriptions, colors
/// and storability of its version 0.3.0.
///
/// The intermediates of Fusion Horizon's own chains (pressurized coolants, plasma stages, fuel
/// rods and so on) stay in that mod until another mod asks to share them.
/// </summary>
internal static class NuclearAndFusionProducts
{
    internal static readonly ProductProto.ID HeavyWater = new("CommunityProducts.CP_HeavyWater");
    internal static readonly ProductProto.ID Deuterium = new("CommunityProducts.CP_Deuterium");
    internal static readonly ProductProto.ID Helium = new("CommunityProducts.CP_Helium");
    internal static readonly ProductProto.ID Tritium = new("CommunityProducts.CP_Tritium");

    private const string Assets = "Assets/CommunityProducts/";

    public static void Register(ProtosDb db)
    {
        AddFluid(db, HeavyWater, "Heavy Water",
            "Heavy Water is a deuterium\u2011enriched form of water used as a neutron moderator in advanced " +
            "nuclear reactors, enabling stable and efficient fission processes.",
            isStorable: true, canBeDiscarded: true,
            color: new ColorRgba(111, 175, 203), pipeColor: new ColorRgba(28, 84, 104), pipeAccentColor: new ColorRgba(143, 232, 255));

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

        AddFluid(db, Tritium, "Tritium",
            "Tritium is a radioactive isotope of hydrogen, consisting of one proton and two neutrons. " +
            "It is a light, unstable gas that emits weak beta radiation and is used in nuclear and " +
            "scientific applications, as well as in the production of self-sustaining light sources.",
            isStorable: true, canBeDiscarded: false,
            color: new ColorRgba(130, 77, 194), pipeColor: new ColorRgba(176, 39, 166), pipeAccentColor: new ColorRgba(196, 157, 212));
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
}
