using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class FishBundleBuilder
{
    private const string BundleName = "community_products_fish";
    private const string Assets = "Assets/CommunityProducts/Fish/";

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
                Assets + "Fish.png",
                Assets + "FishCrateProof.prefab",
                Assets + "FishCargo-albedo-v1.png",
                Assets + "Berries-normals.png",
                Assets + "Berries-smoothmetal.png",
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
