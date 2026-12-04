using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantOrderingSystem;

public class Order
{
    private int _orderNumber;
    private List<MenuItem> _items;
    private string _status;
    private Discount? _discount;

    public Order(int orderNumber)
    {
        _orderNumber = orderNumber;
        _items = new List<MenuItem>();
        _status = "New";
    }

    public List<MenuItem> GetItems()
    {
        return _items;
    }

    public int GetOrderNumber()
    {
        return _orderNumber;
    }

    public void AddItem(MenuItem item)
    {
        _items.Add(item);
    }

    public void RemoveItem(MenuItem item)
    {
        _items.Remove(item);
    }

    public decimal CalculateSubtotal()
    {
        return _items.Sum(item => item.GetPrice());
    }

    public decimal CalculateTotal()
    {
        decimal subtotal = CalculateSubtotal();
        decimal discount = 0m;

        if (_discount != null)
        {
            discount = _discount.CalculateDiscount(subtotal);
        }

        return subtotal - discount;
    }

    public void ApplyDiscount(Discount discount)
    {
        _discount = discount;
    }

    public void ChangeStatus(string status)
    {
        _status = status;
    }

    public void DisplayOrder()
    {
        Console.WriteLine($"Order #{_orderNumber} - {_status}");
        foreach (MenuItem item in _items)
        {
            Console.WriteLine($"{item.GetName()}: {item.GetPrice():C}");
        }
    }
}
