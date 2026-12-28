using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace AutoReforgePlusClient;

internal sealed class ReforgePools : ModSystem
{
    private readonly List<Func<Item, IEnumerable<int>>> providers = new();

    internal void Register(Func<Item, IEnumerable<int>> provider) => providers.Add(provider);

    internal IEnumerable<int> GetCandidates(Item item)
    {
        foreach (var provider in providers)
        {
            var candidates = provider(item);
            if (candidates != null)
                return candidates;
        }

        return GetRegisteredCandidates(item);
    }

    private static IEnumerable<int> GetRegisteredCandidates(Item item)
    {
        // CanApplyPrefix in the menu checks categories for standard prefixes and
        // consults each custom prefix's CanRoll predicate for this item.
        for (int prefix = 1; prefix < PrefixLoader.PrefixCount; prefix++)
        {
            ModPrefix modPrefix = PrefixLoader.GetPrefix(prefix);
            if (modPrefix == null || modPrefix.RollChance(item) > 0)
                yield return prefix;
        }
    }
}
