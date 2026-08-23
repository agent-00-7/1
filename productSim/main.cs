using System;

class Program
{
    static void Main(string[] args)
    {
        var digital = new DigitalProduct(
            1, "E-Book", "unkown ", 100,
            Category.digitalProduct, "XYZ", 30);

        var physical = new PhysicalProduct(
            2, "Laptop", "15 inch laptop", 800,
            Category.physicalProduct, "asus", 365,
            2, 35, 25, 2000, 10);

        var digitalOrder = new Order(101, digital, 2);
        var physicalOrder = new Order(102, physical, 1, 50);

        var bill = new Bill(1, DateTime.Now, new List<Order> { digitalOrder, physicalOrder });

        Console.WriteLine("DigitalProduct:");
        Console.WriteLine($"  {digital.ProductId} {digital.ProductName} ${digital.ProductPrice} {digital.ProductCategory} {digital.ProductAvailability}");
        Console.WriteLine($"  expired: {digital.IsProductExpired()}  available: {digital.IsProductAvailable()}");

        Console.WriteLine("\n PhysicalProduct:");
        Console.WriteLine($"  {physical.ProductId} {physical.ProductName} ${physical.ProductPrice} qty:{physical.ProductQuantity} weight:{physical.ProductWeight}");

        Console.WriteLine("\n Order (digital):");
        Console.WriteLine($"  {digitalOrder.toString()}");

        Console.WriteLine("\n Order (physical):");
        Console.WriteLine($"  {physicalOrder.toString()}");

        Console.WriteLine("\n Bll:");
        Console.WriteLine(bill.ToString());
        Console.WriteLine($"  total: {bill.CalculateTotal()}");
    }
}
