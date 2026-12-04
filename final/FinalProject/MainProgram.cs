namespace RestaurantOrderingSystem;

public class MainProgram
{
    private Menu _menu;
    private List<Order> _orders;
    private bool _running;

    public MainProgram()
    {
        _menu = new Menu();
        _orders = new List<Order>();
        _running = true;
        SeedMenu();
    }

    public static void Main(string[] args)
    {
        MainProgram program = new MainProgram();
        program.Run();
    }

    public void Run()
    {
        Console.WriteLine("Welcome to C# Corner Cafe!");

        while (_running)
        {
            DisplayMainMenu();
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    _menu.DisplayMenu();
                    break;
                case "2":
                    CreateOrder();
                    break;
                case "3":
                    DisplayActiveOrders();
                    break;
                case "4":
                    GenerateDailyReport();
                    break;
                case "5":
                    ExitProgram();
                    break;
                default:
                    Console.WriteLine("Please choose a valid option.");
                    break;
            }
        }
    }

    private void DisplayMainMenu()
    {
        Console.WriteLine("\n1. View menu");
        Console.WriteLine("2. Create an order");
        Console.WriteLine("3. View active orders");
        Console.WriteLine("4. View daily report");
        Console.WriteLine("5. Exit");
        Console.Write("Choose an option: ");
    }

    private void SeedMenu()
    {
        _menu.AddItem(new FoodItem("C# Burger", 8.99m, "Burger with lettuce and tomato"));
        _menu.AddItem(new FoodItem("Code Salad", 6.50m, "Fresh salad with house dressing"));
        _menu.AddItem(new Drink("Debug Cola", 2.25m, "Cold carbonated drink"));
        _menu.AddItem(new Dessert("Compile Cookie", 3.00m, "Warm chocolate chip cookie"));
    }

    private void CreateOrder()
    {
        Console.Write("Customer name: ");
        string name = Console.ReadLine() ?? "Guest";
        Customer customer = new Customer(name, "Not provided");
        Order order = customer.CreateOrder();

        _menu.DisplayMenu();
        Console.WriteLine("Enter item names one at a time. Type 'done' when finished.");

        while (true)
        {
            Console.Write("Item: ");
            string itemName = Console.ReadLine() ?? "";

            if (itemName.Equals("done", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            MenuItem? item = _menu.FindItem(itemName);
            if (item is null)
            {
                Console.WriteLine("That item was not found.");
            }
            else
            {
                order.AddItem(item);
                Console.WriteLine($"Added {item.GetName()}.");
            }
        }

        if (order.GetItems().Count == 0)
        {
            Console.WriteLine("No items were added. The order was cancelled.");
            return;
        }

        Console.WriteLine($"Subtotal: {order.CalculateSubtotal():C}");
        Console.Write("Payment method: ");
        string paymentMethod = Console.ReadLine() ?? "Unknown";

        Payment payment = new Payment(order.CalculateTotal(), paymentMethod);
        ProcessPayment(payment);
        _orders.Add(order);
        customer.AddOrder(order);

        Receipt receipt = new Receipt(order, payment);
        receipt.PrintReceipt();
    }

    private void ProcessPayment(Payment payment)
    {
        payment.ProcessPayment();
    }

    private void DisplayActiveOrders()
    {
        Console.WriteLine("\n--- ACTIVE ORDERS ---");

        if (_orders.Count == 0)
        {
            Console.WriteLine("There are no active orders.");
            return;
        }

        foreach (Order order in _orders)
        {
            order.DisplayOrder();
        }
    }

    private void GenerateDailyReport()
    {
        decimal total = 0m;

        foreach (Order order in _orders)
        {
            total += order.CalculateTotal();
        }

        Console.WriteLine($"\nDaily report: {_orders.Count} order(s), {total:C} in sales.");
    }

    private void ExitProgram()
    {
        _running = false;
        Console.WriteLine("Thank you for visiting C# Corner Cafe!");
    }
}
