using System;
using System.IO;

namespace RestaurantOrderingSystem;

public class Dessert : MenuItem
{
    // Add your own dessert-specific fields here.
    // Example: private bool _hasChocolate;

    public Dessert(string name, decimal price, string description)
        : base(name, price, description)
    {
        // Add your own default dessert values here.
    }

    // Add your own dessert methods here.

    public override string GetItemType()
    {
        return "Dessert";
    }
}
