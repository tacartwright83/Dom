using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class Program
{
    public static void Main(string[] args)
    {
        // original items, used for reset
        var originalItems = new List<Item>
        {
            new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
            new Item {Name = "Aged Brie", SellIn = 2, Quality = 0},
            new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
            new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
            new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80},
            new Item {Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 15, Quality = 20},
            new Item {Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 10, Quality = 49},
            new Item {Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 49},
            new Item {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}
        };

        // working list
        var items = CloneItems(originalItems);
        var app = new GildedRose(items);

        // logging off by default
        Logger.Enabled = false;

        while (true)
        {
            Console.WriteLine("1. Show items");
            Console.WriteLine("2. Run one day");
            Console.WriteLine("3. Run N days");
            Console.WriteLine("4. Reset items");
            Console.WriteLine("5. Exit");
            Console.WriteLine("6. Toggle logging");

            var input = Console.ReadLine();

            if (input == "1")
            {
                PrintItems(items);
            }
            else if (input == "2")
            {
                Logger.Log("Running one day");
                app.UpdateQuality();
                PrintItems(items);
            }
            else if (input == "3")
            {
                Console.Write("Days: ");
                var d = int.Parse(Console.ReadLine());
                for (int x = 0; x < d; x++)
                {
                    Logger.Log($"Running day {x + 1}");
                    app.UpdateQuality();
                }
                PrintItems(items);
            }
            else if (input == "4")
            {
                items = CloneItems(originalItems);
                app = new GildedRose(items);
                Console.WriteLine("Items reset.");
            }
            else if (input == "5")
            {
                break;
            }
            else if (input == "6")
            {
                Logger.Enabled = !Logger.Enabled;
                Console.WriteLine("Logging: " + (Logger.Enabled ? "ON" : "OFF"));
            }
        }
    }

    private static List<Item> CloneItems(List<Item> source)
    {
        var list = new List<Item>();
        foreach (var i in source)
        {
            list.Add(new Item
            {
                Name = i.Name,
                SellIn = i.SellIn,
                Quality = i.Quality
            });
        }
        return list;
    }

    private static void PrintItems(IList<Item> items)
    {
        Console.WriteLine("name, sellIn, quality");
        foreach (var i in items)
        {
            Console.WriteLine($"{i.Name}, {i.SellIn}, {i.Quality}");
        }
        Console.WriteLine();
    }
}
