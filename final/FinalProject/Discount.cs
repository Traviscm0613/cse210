using System;
using System.IO;

namespace RestaurantOrderingSystem;

public class Discount
{
    private string _name;
    private decimal _percentage;
    private decimal _minimumAmount;

    public Discount(string name, decimal percentage, decimal minimumAmount = 0m)
    {
        _name = name;
        _percentage = percentage;
        _minimumAmount = minimumAmount;
    }

    public bool IsValid(decimal orderTotal)
    {
        return orderTotal >= _minimumAmount;
    }

    public decimal CalculateDiscount(decimal orderTotal)
    {
        return IsValid(orderTotal) ? orderTotal * _percentage : 0m;
    }

    public string GetDescription()
    {
        return _name;
    }
}
