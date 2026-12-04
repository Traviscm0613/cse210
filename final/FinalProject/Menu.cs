using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantOrderingSystem;

public class Menu
{
    private List<MenuItem> _items;

    public Menu()
    {
        _items = new List<MenuItem>();
    }

    public void AddItem(MenuItem item)
    {
        _items.Add(item);
    }

    public void RemoveItem(MenuItem item)
    {
        _items.Remove(item);
    }

    public void DisplayMenu()
    {
        Console.WriteLine("\n--- MENU ---");
        foreach (MenuItem item in _items)
        {
            item.DisplayDetails();
        }
    }

    public MenuItem? FindItem(string name)
    {
        return _items.FirstOrDefault(item =>
            item.GetName().Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}
