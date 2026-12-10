using System;

class Vehicle
{
    public string registrationNumber;
    public static int count = 0;

    public Vehicle(string registrationNumber)
    {
        this.registrationNumber = registrationNumber;
        count++;
        Console.WriteLine($"Vehicle constructor called: {registrationNumber}");
    }

    public static void ShowCount()
    {
        Console.WriteLine($"Total vehicles created: {count}");
    }

    ~Vehicle()
    {
        Console.WriteLine($"Vehicle destructor called: {registrationNumber}");
    }
}

class DeliveryVan : Vehicle
{
    public string driverName;

    public DeliveryVan(string registrationNumber, string driverName) : base(registrationNumber)
    {
        this.driverName = driverName;
        Console.WriteLine($"DeliveryVan constructor called: {driverName}");
    }

    ~DeliveryVan()
    {
        Console.WriteLine($"DeliveryVan destructor called: {driverName}");
    }
}

class RefrigeratedVan : DeliveryVan
{
    public double coolingTemperature;

    public RefrigeratedVan(string registrationNumber, string driverName, double coolingTemperature)
        : base(registrationNumber, driverName)
    {
        this.coolingTemperature = coolingTemperature;
        Console.WriteLine($"RefrigeratedVan constructor called: {coolingTemperature} C");
    }

    ~RefrigeratedVan()
    {
        Console.WriteLine($"RefrigeratedVan destructor called: {coolingTemperature} C");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Registration: {registrationNumber}, driver: {driverName}, cooling temperature: {coolingTemperature} C");
    }
}

class Program
{
    public static void Main()
    {
        Console.WriteLine("--- Creating van 1 ---");
        RefrigeratedVan van1 = new RefrigeratedVan("DHA-11-2233", "Jamal", -4.5);
        Console.WriteLine("--- Creating van 2 ---");
        RefrigeratedVan van2 = new RefrigeratedVan("DHA-22-4455", "Rafiq", 2.0);

        Console.WriteLine("--- Details ---");
        van1.DisplayInfo();
        van2.DisplayInfo();

        Vehicle.ShowCount();

        Console.WriteLine("Constructor order: Vehicle -> DeliveryVan -> RefrigeratedVan (base first).");
        Console.WriteLine("Destructor messages may not appear: the garbage collector decides when objects");
        Console.WriteLine("are destroyed, and .NET does not run finalizers when the program exits.");
    }
}
