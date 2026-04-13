using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

public class GildedRoseTests
{
    private static Item Make(string name, int sellIn, int quality) =>
        new Item { Name = name, SellIn = sellIn, Quality = quality };

    private static Item RunOnce(Item item)
    {
        var items = new List<Item> { item };
        var app = new GildedRose(items);
        app.UpdateQuality();
        return items[0];
    }

    // -------------------------
    // Normal items
    // -------------------------

    [Fact]
    public void NormalItem_QualityAndSellInDropByOne()
    {
        var item = RunOnce(Make("foo", 10, 20));
        Assert.Equal(9, item.SellIn);
        Assert.Equal(19, item.Quality);
    }

    [Fact]
    public void NormalItem_QualityDropsTwiceAsFastAfterSellDate()
    {
        var item = RunOnce(Make("foo", 0, 10));
        Assert.Equal(-1, item.SellIn);
        Assert.Equal(8, item.Quality);
    }

    [Fact]
    public void NormalItem_QualityNeverNegative()
    {
        var item = RunOnce(Make("foo", 5, 0));
        Assert.Equal(0, item.Quality);
    }

    // -------------------------
    // Aged Brie
    // -------------------------

    [Fact]
    public void AgedBrie_IncreasesInQuality()
    {
        var item = RunOnce(Make("Aged Brie", 5, 10));
        Assert.Equal(11, item.Quality);
    }

    [Fact]
    public void AgedBrie_StillIncreasesAfterSellDate()
    {
        var item = RunOnce(Make("Aged Brie", 0, 10));
        Assert.Equal(12, item.Quality);
    }

    [Fact]
    public void AgedBrie_QualityCappedAt50()
    {
        var item = RunOnce(Make("Aged Brie", 5, 50));
        Assert.Equal(50, item.Quality);
    }

    // -------------------------
    // Backstage passes
    // -------------------------

    [Fact]
    public void BackstagePasses_IncreaseByOneNormally()
    {
        var item = RunOnce(Make("Backstage passes to a TAFKAL80ETC concert", 15, 20));
        Assert.Equal(21, item.Quality);
    }

    [Fact]
    public void BackstagePasses_IncreaseByTwo_When10DaysOrLess()
    {
        var item = RunOnce(Make("Backstage passes to a TAFKAL80ETC concert", 10, 20));
        Assert.Equal(22, item.Quality);
    }

    [Fact]
    public void BackstagePasses_IncreaseByThree_When5DaysOrLess()
    {
        var item = RunOnce(Make("Backstage passes to a TAFKAL80ETC concert", 5, 20));
        Assert.Equal(23, item.Quality);
    }

    [Fact]
    public void BackstagePasses_DropToZeroAfterConcert()
    {
        var item = RunOnce(Make("Backstage passes to a TAFKAL80ETC concert", 0, 20));
        Assert.Equal(0, item.Quality);
    }

    // -------------------------
    // Sulfuras
    // -------------------------

    [Fact]
    public void Sulfuras_DoesNotChange()
    {
        var item = RunOnce(Make("Sulfuras, Hand of Ragnaros", 5, 80));
        Assert.Equal(5, item.SellIn);
        Assert.Equal(80, item.Quality);
    }

    // -------------------------
    // Conjured items
    // -------------------------

    [Fact]
    public void ConjuredItems_DegradeTwiceAsFast()
    {
        // expected behaviour, even if not implemented yet
        var item = RunOnce(Make("Conjured Mana Cake", 3, 6));

        // current code does NOT do this, so this test will fail
        // but this is the correct rule per kata
        Assert.Equal(4, item.Quality);
    }

    [Fact]
    public void ConjuredItems_DegradeFourAfterSellDate()
    {
        var item = RunOnce(Make("Conjured Mana Cake", 0, 6));

        // again, expected behaviour
        Assert.Equal(2, item.Quality);
    }
}
