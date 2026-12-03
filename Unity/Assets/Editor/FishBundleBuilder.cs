using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class FishBundleBuilder
{
    private const string BundleName = "community_products_fish";
    private const string BerriesAssets = "Assets/CommunityProducts/Berries/";
    private const string Assets = "Assets/CommunityProducts/Fish/";
    private const string SardineFilletsAssets = "Assets/CommunityProducts/SardineFillets/";
    private const string CannedSardinesAssets = "Assets/CommunityProducts/CannedSardines/";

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
