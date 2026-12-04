using System;
using System.IO;
using System.Collections.Generic;

namespace RestaurantOrderingSystem;

public class Customer
{
    private string _name;
    private string _phoneNumber;
    private List<Order> _orderHistory;

    public Customer(string name, string phoneNumber)
    {
        _name = name;
        _phoneNumber = phoneNumber;
        _orderHistory = new List<Order>();
    }

    public Order CreateOrder()
    {
        return new Order(_orderHistory.Count + 1);
    }

    public void AddOrder(Order order)
    {
        _orderHistory.Add(order);
    }

    public void DisplayOrderHistory()
    {
        Console.WriteLine($"{_name} has placed {_orderHistory.Count} order(s).");
    }

    public string GetName()
    {
        return _name;
    }
}
