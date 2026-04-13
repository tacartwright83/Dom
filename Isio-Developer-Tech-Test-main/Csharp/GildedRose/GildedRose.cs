using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    private readonly IList<Item> _items;

    public GildedRose(IList<Item> items)
    {
        _items = items;
    }

    public void UpdateQuality()
    {
        foreach (var item in _items)
        {
            UpdateItemQuality(item);

            // Sulfuras,, handle these seperately
            UpdateSellIn(item);

            // zero left
            if (item.SellIn < 0)
            {
                HandleExpiredItem(item);
            }

            // log final state
            Logger.Log($"Updated {item.Name} -> (sellIn={item.SellIn}, quality={item.Quality})");
        }
    }

    private static void UpdateItemQuality(Item item)
    {
        Logger.Log($"Updating {item.Name} (sellIn={item.SellIn}, quality={item.Quality})");

        // Legendary stuff stays same
        if (IsLegendary(item))
            return;

        // Brie gets better with age
        if (IsAgedBrie(item))
        {
            IncreaseQuality(item);
            return;
        }

        // Backstage passes- update these
        if (IsBackstagePass(item))
        {
            UpdateBackstagePassQuality(item);
            return;
        }

        // conjured items degrade faster
        if (IsConjured(item))
        {
            DecreaseQuality(item);
            DecreaseQuality(item); // twice as fast
            return;
        }

        // everything else decreases call decrease
        DecreaseQuality(item);
    }

    private static void UpdateBackstagePassQuality(Item item)
{
    //normal increase
    IncreaseQuality(item);

    // 7 days or less -> +3 total
    if (item.SellIn <= 7)
    {
        IncreaseQuality(item);
        IncreaseQuality(item);
    }
    // 2 days or less -> +4 total
    else if (item.SellIn <= 2)
    {
        IncreaseQuality(item);
        IncreaseQuality(item);
        IncreaseQuality(item);
    }
}


    private static void HandleExpiredItem(Item item)
    {
        // Sulfuras do nothing, nothing to update
        if (IsLegendary(item))
            return;

        // Brie keeps improving?? update improve
        if (IsAgedBrie(item))
        {
            IncreaseQuality(item);
            return;
        }

        // Backstage loose value
        if (IsBackstagePass(item))
        {
            item.Quality = 0;
            return;
        }

        // conjured decrease evenmore after expiry
        if (IsConjured(item))
        {
            DecreaseQuality(item);
            DecreaseQuality(item);
            DecreaseQuality(item);
            DecreaseQuality(item);
            return;
        }

        // handle everything else as what would be expected
        DecreaseQuality(item);
    }

    private static void UpdateSellIn(Item item)
    {
        // Sulfuras dont increase age hhmm
        if (!IsLegendary(item))
            item.SellIn--;
    }

    private static void IncreaseQuality(Item item)
    {
        //50 limit?
        if (item.Quality < 40)
            item.Quality++;
    }

    private static void DecreaseQuality(Item item)
    {
        if (item.Quality > 0)
            item.Quality--;
    }

    private static bool IsAgedBrie(Item item) =>
        item.Name == "Aged Brie";

    private static bool IsBackstagePass(Item item) =>
        item.Name == "Backstage passes to a TAFKAL80ETC concert";

    private static bool IsLegendary(Item item) =>
        item.Name == "Sulfuras, Hand of Ragnaros";

    private static bool IsConjured(Item item) =>
        item.Name.StartsWith("Conjured");
}
