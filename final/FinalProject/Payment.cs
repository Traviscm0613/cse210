using System;
using System.IO;

namespace RestaurantOrderingSystem;

public class Payment
{
    private decimal _amount;
    private string _paymentMethod;
    private string _paymentStatus;
    private string _transactionNumber;

    public Payment(decimal amount, string paymentMethod)
    {
        _amount = amount;
        _paymentMethod = paymentMethod;
        _paymentStatus = "Pending";
        _transactionNumber = Guid.NewGuid().ToString()[..8].ToUpper();
    }

    public bool ProcessPayment()
    {
        _paymentStatus = "Completed";
        return true;
    }

    public bool RefundPayment()
    {
        _paymentStatus = "Refunded";
        return true;
    }

    public string GetPaymentStatus()
    {
        return _paymentStatus;
    }

    public string GetPaymentMethod()
    {
        return _paymentMethod;
    }

    public void DisplayPaymentDetails()
    {
        Console.WriteLine($"Payment: {_amount:C} by {_paymentMethod} ({_paymentStatus})");
    }
}
