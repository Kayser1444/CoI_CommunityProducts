using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mafi;
using Mafi.Collections;
using Mafi.Core.Buildings.Farms;
using Mafi.Core.Buildings.Storages;
using Mafi.Core.Console;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Population;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;
using Mafi.Core.Research;
using Mafi.Core.UnlockingTree;
using Mafi.Core.World.Contracts;
using Mafi.Core.World.Entities;
using Mafi.Core.World.QuickTrade;
using Mafi.Unity.InputControl;

namespace CommunityProducts;

internal sealed class ProductVisibility
{
    private readonly Dictionary<ProductProto, string> m_products = new();
    private readonly HashSet<ProductProto> m_hidden = new();
    private readonly Set<Proto> m_uiUnlocks;
    private bool m_showAll;
#if DEBUG
    private System.Func<IEnumerable<ProductProto>> m_storageChoices;
#endif

    internal static void Initialize(DependencyResolver resolver)
    {
        if (!resolver.TryResolve<UnlockedProtosDbForUi>(out var ui)) return;

        // The UI copies unlocks from the simulation. Only edit that session-local copy.
        var field = typeof(UnlockedProtosDbForUi).GetField("m_unlockedProtos",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (!(field?.GetValue(ui) is Set<Proto> unlocks))
        {
            Log.Warning("[CP] Unknown UI unlock cache. Product filtering disabled.");
            return;
        }

        var filter = new ProductVisibility(unlocks, resolver.Resolve<ProtosDb>(), resolver.Resolve<IProductsManager>());
#if DEBUG
        var storages = resolver.Resolve<ProtosDb>().All<StorageProto>().ToArray();
        filter.m_storageChoices = () => storages.SelectMany(s => ui.FilterUnlocked(s.StorableProducts))
            .Where(filter.m_products.ContainsKey).Distinct();
#endif
        ui.OnUnlockedSetChangedForUi += filter.Refresh;
        filter.Refresh();
        resolver.Resolve<GameConsoleCommandsExecutor>().ScanObjectForConsoleCommands(filter, ignoreDuplicates: true);
        filter.Status();
    }

    private ProductVisibility(Set<Proto> unlocks, ProtosDb db, IProductsManager manager)
    {
        m_uiUnlocks = unlocks;
        foreach (var product in db.All<ProductProto>())
            if (product.Mod is CommunityProductsMod)
                m_products.Add(product, null);

        void Used(ProductProto product, string reason)
        {
            if (product != null && m_products.TryGetValue(product, out var current) && current == null)
                m_products[product] = reason;
        }

        foreach (var product in m_products.Keys.ToArray())
        {
            foreach (var tag in product.Tags.All())
                if (tag.Id == "CommunityProducts.InUse") Used(product, "tag");
            if (manager.GetStatsFor(product).StoredQuantityTotal.IsPositive) Used(product, "in stock");
        }
        foreach (var recipe in db.All<RecipeProto>())
        {
            foreach (var input in recipe.AllInputs) Used(input.Product, "recipe input");
            foreach (var output in recipe.AllOutputs) Used(output.Product, "recipe output");
        }
        foreach (var food in db.All<FoodProto>()) Used(food.Product, "food");
        foreach (var crop in db.All<CropProto>()) Used(crop.ProductProduced.Product, "crop");
        foreach (var material in db.All<TerrainMaterialProto>()) Used(material.MinedProduct, "terrain");
        foreach (var mine in db.All<WorldMapMineProto>()) Used(mine.ProducedProductPerStep.Product, "mine");
        foreach (var contract in db.All<ContractProto>())
            foreach (var product in contract.AllProducts) Used(product, "contract");
        foreach (var trade in db.All<QuickTradePairProto>())
        {
            Used(trade.ProductToBuy.Product, "trade");
            Used(trade.ProductToPayWith.Product, "trade");
        }
        foreach (var node in db.All<ResearchNodeProto>())
            foreach (var proto in ProtoUnlock.GetUnlockedProtos(node.Units.AsEnumerable()))
                if (proto is ProductProto product) Used(product, "research");
    }

    // The game repopulates the UI set on every research unlock.
    private void Refresh()
    {
        foreach (var pair in m_products)
        {
            var product = pair.Key;
            if (pair.Value != null) continue;
            if (!m_showAll)
            {
                if (m_uiUnlocks.Remove(product)) m_hidden.Add(product);
            }
            else if (m_hidden.Remove(product) && product.IsUnlockedAndAvailable)
                m_uiUnlocks.Add(product);
        }
    }

    [ConsoleCommand(true, false, "Show unused unlocked products for this session.", "cp_show_all")]
    private string ShowAll() => SetMode(true);

    [ConsoleCommand(true, false, "Hide unused Community Products.", "cp_hide_unused")]
    private string HideUnused() => SetMode(false);

    private string SetMode(bool showAll)
    {
        m_showAll = showAll;
        Refresh();
        return Status();
    }

    [ConsoleCommand(true, false, "List Community Products and their uses.", "cp_status")]
    private string Status()
    {
        var result = string.Join(", ", m_products.Select(pair =>
            $"{pair.Key.Id.Value} {(m_uiUnlocks.Contains(pair.Key) && pair.Key.IsAvailable ? "visible" : "hidden")} ({pair.Value ?? "unused"})"));
#if DEBUG
        Log.Info("[CP] Storage choices: " + string.Join(", ", m_storageChoices().Select(p => p.Id.Value)));
        Log.Info("[CP] " + result);
#endif
        return result;
    }
}
