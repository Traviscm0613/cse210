using System;
using System.IO;
using System.Collections.Generic;

namespace RestaurantOrderingSystem;

public class FoodItem : MenuItem
{
    // Add your own food-specific fields here.
    // Example: private bool _hasCheese;
    private List<string> _ingredients;

    public FoodItem(string name, decimal price, string description)
        : base(name, price, description)
    {
        _ingredients = new List<string>();

        // Add your own default food values here.
    }

    public void AddIngredient(string ingredient)
    {
        _ingredients.Add(ingredient);
    }

    public void DisplayIngredients()
    {
        Console.WriteLine(string.Join(", ", _ingredients));
    }

    // Add your own food methods here.

    public override string GetItemType()
    {
        return "Food";
    }
}
