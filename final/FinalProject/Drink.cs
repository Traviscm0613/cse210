using System;
using System.IO;

namespace RestaurantOrderingSystem;

public class Drink : MenuItem
{
    // Add your own drink-specific fields here.
    // Example: private bool _isSugarFree;
    private string _size;
    private bool _isCarbonated;

    public Drink(string name, decimal price, string description)
        : base(name, price, description)
    {
        _size = "Medium";
        _isCarbonated = false;

        // Add your own default drink values here.
    }

    public void SetSize(string size)
    {
        _size = size;
    }

    public string GetSize()
    {
        return _size;
    }

    // Add your own drink methods here.

    public override string GetItemType()
    {
        return "Drink";
    }
}
