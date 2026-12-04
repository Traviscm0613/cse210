using System;
using System.IO;

namespace RestaurantOrderingSystem;

public abstract class MenuItem
{
    private string _name;
    private decimal _price;
    private string _description;

    protected MenuItem(string name, decimal price, string description)
    {
        _name = name;
        _price = price;
        _description = description;
    }

    public string GetName()
    {
        return _name;
    }

    public decimal GetPrice()
    {
        return _price;
    }

    public string GetDescription()
    {
        return _description;
    }

    public void SetPrice(decimal price)
    {
        _price = price;
    }

    public virtual void DisplayDetails()
    {
        Console.WriteLine($"{_name} - {_price:C}: {_description} ({GetItemType()})");
    }

    public abstract string GetItemType();
}
