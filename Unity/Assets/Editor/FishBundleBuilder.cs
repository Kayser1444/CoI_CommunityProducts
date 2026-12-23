using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class FishBundleBuilder
{
    private const string BundleName = "community_products_fish";
    private const string PaddyRiceAssets = "Assets/CommunityProducts/PaddyRice/";
    private const string WhiteRiceAssets = "Assets/CommunityProducts/WhiteRice/";
    private const string LithiumOreAssets = "Assets/CommunityProducts/LithiumOre/";
    private const string RefinedLithiumAssets = "Assets/CommunityProducts/RefinedLithium/";
    private const string NaturalGasAssets = "Assets/CommunityProducts/NaturalGas/";
    private const string BerriesAssets = "Assets/CommunityProducts/Berries/";
    private const string Assets = "Assets/CommunityProducts/Fish/";
    private const string SardineFilletsAssets = "Assets/CommunityProducts/SardineFillets/";
    private const string CannedSardinesAssets = "Assets/CommunityProducts/CannedSardines/";
    private const string CommunityProductsAssets = "Assets/CommunityProducts/";
    private const string NuclearCargoAssets = "Assets/CommunityProducts/NuclearCargo/";

    [MenuItem("Community Products/Build Fish Asset Bundle")]
    private static void Build()
    {
        var output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "AssetBundleBuild"));
        Directory.CreateDirectory(output);

        var build = new AssetBundleBuild
        {
            assetBundleName = BundleName,
            assetNames = new[]
            {
                PaddyRiceAssets + "CP_PaddyRice.png",
                PaddyRiceAssets + "CP_PaddyRicePile.mat",
                LithiumOreAssets + "CP_LithiumOre.png",
                LithiumOreAssets + "CP_LithiumOrePile.mat",
                RefinedLithiumAssets + "CP_RefinedLithium.png",
                RefinedLithiumAssets + "CP_RefinedLithiumPile.mat",
                NaturalGasAssets + "CP_NaturalGas.png",
                WhiteRiceAssets + "CP_WhiteRice.png",
                WhiteRiceAssets + "CP_WhiteRice-albedo.png",
                WhiteRiceAssets + "CP_WhiteRice-normals.png",
                WhiteRiceAssets + "CP_WhiteRice-smoothmetal.png",
                WhiteRiceAssets + "CP_WhiteRiceSack-LOD0.obj",
                WhiteRiceAssets + "CP_WhiteRiceSack-LOD1.obj",
                WhiteRiceAssets + "CP_WhiteRiceSack-LOD2.obj",
                BerriesAssets + "CP_Berries.png",
                BerriesAssets + "CP_Berries-albedo.png",
                BerriesAssets + "CP_BerriesCrate.prefab",
                BerriesAssets + "CP_BerriesCrateLod.prefab",
                Assets + "Fish.png",
                Assets + "FishCrateProof.prefab",
                Assets + "FishCargo-albedo-v1.png",
                Assets + "Berries-normals.png",
                Assets + "Berries-smoothmetal.png",
                SardineFilletsAssets + "CP_SardineFillets.png",
                SardineFilletsAssets + "CP_SardineFillets-LOD0.obj",
                SardineFilletsAssets + "CP_SardineFillets-LOD1.obj",
                SardineFilletsAssets + "CP_SardineFillets-LOD2.obj",
                SardineFilletsAssets + "CP_SardineFillets-albedo.png",
                SardineFilletsAssets + "CP_SardineFillets-normals.png",
                SardineFilletsAssets + "CP_SardineFillets-smoothmetal.png",
                CannedSardinesAssets + "CP_CannedSardines.png",
                CannedSardinesAssets + "CP_CannedSardines-LOD0.obj",
                CannedSardinesAssets + "CP_CannedSardines-LOD1.obj",
                CannedSardinesAssets + "CP_CannedSardines-LOD2.obj",
                CannedSardinesAssets + "CP_CannedSardines-albedo.png",
                CannedSardinesAssets + "CP_CannedSardines-normals.png",
                CannedSardinesAssets + "CP_CannedSardines-smoothmetal.png",
                NuclearCargoAssets + "CP_Barrel-LOD0.obj",
                NuclearCargoAssets + "CP_Puck-LOD0.obj",
                NuclearCargoAssets + "CP_Box-LOD0.obj",
                NuclearCargoAssets + "CP_Flat-normals.png",
                NuclearCargoAssets + "CP_Matte-smoothmetal.png",
                CommunityProductsAssets + "HeavyWater/CP_HeavyWater.png",
                CommunityProductsAssets + "HeavyWaterHigh/CP_HeavyWaterHigh.png",
                CommunityProductsAssets + "HeavyWaterHighTritium/CP_HeavyWaterHighTritium.png",
                CommunityProductsAssets + "HeavyWaterSuperPressurized/CP_HeavyWaterSuperPressurized.png",
                CommunityProductsAssets + "Deuterium/CP_Deuterium.png",
                CommunityProductsAssets + "Helium/CP_Helium.png",
                CommunityProductsAssets + "HeliumHigh/CP_HeliumHigh.png",
                CommunityProductsAssets + "Tritium/CP_Tritium.png",
                CommunityProductsAssets + "FusionCoreFuel/CP_FusionCoreFuel.png",
                CommunityProductsAssets + "PlasmaDirty/CP_PlasmaDirty.png",
                CommunityProductsAssets + "RefinedPlasma/CP_RefinedPlasma.png",
                CommunityProductsAssets + "Plasma/CP_Plasma.png",
                CommunityProductsAssets + "CanduRod/CP_CanduRod.png",
                CommunityProductsAssets + "CanduRod/CP_CanduRod-albedo.png",
                CommunityProductsAssets + "DupicRod/CP_DupicRod.png",
                CommunityProductsAssets + "DupicRod/CP_DupicRod-albedo.png",
                CommunityProductsAssets + "DupicSpentFuel/CP_DupicSpentFuel.png",
                CommunityProductsAssets + "DupicSpentFuel/CP_DupicSpentFuel-albedo.png",
                CommunityProductsAssets + "IndustrialIsotopes/CP_IndustrialIsotopes.png",
                CommunityProductsAssets + "IndustrialIsotopes/CP_IndustrialIsotopes-albedo.png",
                CommunityProductsAssets + "DepletedFissionProducts/CP_DepletedFissionProducts.png",
                CommunityProductsAssets + "DepletedFissionProducts/CP_DepletedFissionProducts-albedo.png",
                CommunityProductsAssets + "PlasmaModule/CP_PlasmaModule.png",
                CommunityProductsAssets + "PlasmaModule/CP_PlasmaModule-albedo.png",
                CommunityProductsAssets + "MedicalSupplies4/CP_MedicalSupplies4.png",
                CommunityProductsAssets + "MedicalSupplies4/CP_MedicalSupplies4-albedo.png",
                CommunityProductsAssets + "PlasmaModule/CP_PlasmaModule-LOD0.obj",
            },
        };

        var manifest = BuildPipeline.BuildAssetBundles(
            output,
            new[] { build },
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.StrictMode,
            BuildTarget.StandaloneWindows64);

        if (manifest == null || manifest.GetAllDependencies(BundleName).Length != 0)
            throw new InvalidOperationException("The Fish bundle must build without external bundles.");

        var deployment = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "AssetBundles"));
        Directory.CreateDirectory(deployment);
        File.Copy(Path.Combine(output, BundleName), Path.Combine(deployment, BundleName), overwrite: true);
        File.WriteAllLines(Path.Combine(deployment, "mafi_bundles.manifest"), new[] { BundleName });
        Debug.Log($"Community Products deployed the Fish bundle to {deployment}.");
    }
}
