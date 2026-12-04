namespace RestaurantOrderingSystem;

public class Receipt
{
    private Order _order;
    private Payment _payment;
    private int _receiptNumber;

    public Receipt(Order order, Payment payment)
    {
        _order = order;
        _payment = payment;
        _receiptNumber = Random.Shared.Next(1000, 9999);
    }

    public void PrintReceipt()
    {
        Console.WriteLine("\n--- RECEIPT ---");
        Console.WriteLine($"Receipt #{_receiptNumber}");
        _order.DisplayOrder();
        Console.WriteLine($"Tax: {CalculateTax():C}");
        Console.WriteLine($"Total: {(_order.CalculateTotal() + CalculateTax()):C}");
        _payment.DisplayPaymentDetails();
    }

    public decimal CalculateTax() => _order.CalculateTotal() * 0.07m;

    public void DisplayReceiptNumber() => Console.WriteLine($"Receipt #{_receiptNumber}");
}
