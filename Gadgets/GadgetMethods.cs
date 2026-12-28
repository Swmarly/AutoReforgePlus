using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace AutoReforgePlusClient.Gadgets;

internal enum ReforgeResult
{
    Stopped,
    Blocked,
    Rolled
}

internal static class GadgetMethods
{
    internal static int ReforgePrice(this Item item, Player player)
    {
        if (item.IsAir)
            return 0;

        int price = item.value * item.stack;
        bool canApplyDiscount = true;
        if (ItemLoader.ReforgePrice(item, ref price, ref canApplyDiscount))
        {
            if (canApplyDiscount && player.discountAvailable)
                price = (int)(price * 0.8);

            price = (int)(price * (double)player.currentShoppingSettings.PriceAdjustment) / 3;
        }

        return price;
    }

    // Follow the installed vanilla reforge transaction on the stored item instance.
    internal static ReforgeResult TryReforge(ref Item item, Player player, long reserve, bool silent)
    {
        // Some reforge hooks inspect the vanilla slot. Restore its contents even if a hook throws.
        Item vanillaItem = Main.reforgeItem;
        Main.reforgeItem = item;
        try
        {
            int price = item.ReforgePrice(player);
            if (price < 0 || !player.CanAfford(price + reserve))
                return ReforgeResult.Stopped;
            if (!ItemLoader.CanReforge(item))
                return ReforgeResult.Blocked;
            if (!player.BuyItem(price))
                return ReforgeResult.Stopped;

            ItemLoader.PreReforge(Main.reforgeItem);
            Main.reforgeItem.ResetPrefix();
            bool rolled = Main.reforgeItem.Prefix(-2);
            Main.reforgeItem.Center = player.Center;
            ItemLoader.PostReforge(Main.reforgeItem);
            PopupText.NewText(PopupTextContext.ItemReforge, Main.reforgeItem, Main.reforgeItem.stack, noStack: true);
            if (!silent)
                SoundEngine.PlaySound(SoundID.Item37);

            return rolled ? ReforgeResult.Rolled : ReforgeResult.Stopped;
        }
        finally
        {
            item = Main.reforgeItem;
            Main.reforgeItem = vanillaItem;
        }
    }
}