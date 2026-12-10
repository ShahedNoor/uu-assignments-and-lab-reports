using System;

class Order
{
    public string customerName;
    public int orderId;
    public int itemCount;
    public double totalPrice;

    // Zero-argument constructor
    public Order()
    {
        customerName = "unknown";
        orderId = 0;
        itemCount = 0;
        totalPrice = 0.0;
    }

    // Two-argument constructor
    public Order(string customerName, int orderId)
    {
        this.customerName = customerName;
        this.orderId = orderId;
        itemCount = 0;
        totalPrice = 0.0;
    }

    // Three-argument constructor
    public Order(string customerName, int orderId, int itemCount)
    {
        this.customerName = customerName;
        this.orderId = orderId;
        this.itemCount = itemCount;
        totalPrice = 0.0;
    }

    // Four-argument constructor
    public Order(string customerName, int orderId, int itemCount, double totalPrice)
    {
        this.customerName = customerName;
        this.orderId = orderId;
        this.itemCount = itemCount;
        this.totalPrice = totalPrice;
    }

    // Copy Constructor
    public Order(Order org)
    {
        this.customerName = org.customerName;
        this.orderId = org.orderId;
        this.itemCount = org.itemCount;
        this.totalPrice = org.totalPrice;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Customer: {customerName}, order ID: {orderId}, items: {itemCount}, total: {totalPrice} Tk");
    }

    public void DisplayInfo(string zone)
    {
        Console.WriteLine($"Customer: {customerName}, order ID: {orderId}, items: {itemCount}, total: {totalPrice} Tk, zone: {zone}");
    }

    public void DisplayInfo(string zone, int days)
    {
        Console.WriteLine($"Customer: {customerName}, order ID: {orderId}, items: {itemCount}, total: {totalPrice} Tk, zone: {zone}, delivery in {days} days");
    }
}

class Program
{
    public static void Main()
    {
        Order order1 = new Order();
        Order order2 = new Order("Rahim", 1001);
        Order order3 = new Order("Karim", 1002, 3);
        Order order4 = new Order("Nadia", 1003, 5, 2450.75);

        Console.WriteLine("--- Constructors ---");
        order1.DisplayInfo();
        order2.DisplayInfo();
        order3.DisplayInfo();
        order4.DisplayInfo();

        Console.WriteLine("--- Overloaded DisplayInfo ---");
        order4.DisplayInfo();
        order4.DisplayInfo("Dhanmondi");
        order4.DisplayInfo("Dhanmondi", 2);

        // Alias (shallow copy) using assignment
        Order alias = order4;
        // Separate object (deep copy) using copy constructor
        Order copy = new Order(order4);

        alias.customerName = "Sadia";
        copy.orderId = 2005;

        Console.WriteLine("--- After changes ---");
        Console.Write("Original: ");
        order4.DisplayInfo();
        Console.Write("Alias:    ");
        alias.DisplayInfo();
        Console.Write("Copy:     ");
        copy.DisplayInfo();
    }
}
