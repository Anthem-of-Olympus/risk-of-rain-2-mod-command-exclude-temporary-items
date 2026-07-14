using System.Collections.Generic;
using RoR2;

namespace CommandExcludeTemporaryItems
{
    internal static class Utilities
    {
        private static readonly HashSet<ItemIndex> TemporaryItemIndices = new HashSet<ItemIndex>();
        private static bool _seeded;

        private static readonly string[] TemporaryItemInternalNames =
        {
            // Keep this list easy to expand as more temporary/consumable item internal names are identified.
            "RegeneratingScrap",
            "RegeneratingScrapConsumed"
        };

        internal static bool IsTemporaryItem(ItemDef item)
        {
            if (item == null)
            {
                return false;
            }

            if (item.isConsumed)
            {
                return true;
            }

            EnsureTemporaryItemSeed();
            return TemporaryItemIndices.Contains(item.itemIndex);
        }

        private static void EnsureTemporaryItemSeed()
        {
            if (_seeded)
            {
                return;
            }

            _seeded = true;

            foreach (var internalName in TemporaryItemInternalNames)
            {
                var itemIndex = ItemCatalog.FindItemIndex(internalName);
                if (itemIndex != ItemIndex.None)
                {
                    TemporaryItemIndices.Add(itemIndex);
                }
            }
        }
    }
}
