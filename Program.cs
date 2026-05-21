using System;
using System.Collections.Generic;

namespace Homework10;

class Item
{
    public string Name;
    public double Volume;

    public Item(string name, double volume)
    {
        Name = name;
        Volume = volume;
    }
}

class Backpack
{
    public string Color;
    public string Brand;
    public string Fabric;
    public double Weight;
    public double MaxVolume;

    List<Item> items = new List<Item>();

    double UsedVolume()
    {
        double total = 0;
        foreach (Item i in items)
            total += i.Volume;
        return total;
    }

    public event Action<string> ItemAdded;
    public event Action<string> ItemRemoved;
    public event Action<string> ItemChanged;

    public void AddItem(Item item)
    {
        if (UsedVolume() + item.Volume > MaxVolume)
            throw new Exception($"Not enough space! Used: {UsedVolume()}L, Max: {MaxVolume}L");

        items.Add(item);
        ItemAdded?.Invoke(item.Name);
    }

    public void RemoveItem(string name)
    {
        Item found = null;
        foreach (Item i in items)
            if (i.Name == name) found = i;

        if (found == null)
            throw new Exception($"Item '{name}' not found.");

        items.Remove(found);
        ItemRemoved?.Invoke(name);
    }

    public void ChangeItem(string name, string newName, double newVolume)
    {
        Item found = null;
        foreach (Item i in items)
            if (i.Name == name) found = i;

        if (found == null)
            throw new Exception($"Item '{name}' not found.");

        double volumeWithout = UsedVolume() - found.Volume;
        if (volumeWithout + newVolume > MaxVolume)
            throw new Exception($"Not enough space to update! Would use: {volumeWithout + newVolume}L, Max: {MaxVolume}L");

        found.Name = newName;
        found.Volume = newVolume;
        ItemChanged?.Invoke(newName);
    }

    public void Print()
    {
        Console.WriteLine($"\n{Brand} backpack ({Color}, {Fabric}, {Weight}kg)");
        Console.WriteLine($"Space: {UsedVolume()}/{MaxVolume}L");
        foreach (Item i in items)
            Console.WriteLine($"  - {i.Name} ({i.Volume}L)");
    }
}

class Program
{
    static void Main()
    {
        Backpack bp = new Backpack
        {
            Color = "Blue",
            Brand = "Adidas",
            Fabric = "Polyester",
            Weight = 1.2,
            MaxVolume = 10
        };

        bp.ItemAdded += name => Console.WriteLine($"Added: {name}");
        bp.ItemRemoved += name => Console.WriteLine($"Removed: {name}");
        bp.ItemChanged += name => Console.WriteLine($"Changed to: {name}");

        bp.AddItem(new Item("Laptop", 4.0));
        bp.AddItem(new Item("Jacket", 3.0));
        bp.AddItem(new Item("Book", 1.5));

        bp.RemoveItem("Book");

        bp.ChangeItem("Jacket", "Light Jacket", 2.0);

        bp.Print();

        Console.WriteLine("\n-- Adding something too big --");
        try
        {
            bp.AddItem(new Item("Tent", 8.0));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\n-- Making an item too big --");
        try
        {
            bp.ChangeItem("Light Jacket", "Winter Jacket", 9.0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}