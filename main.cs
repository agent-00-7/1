using System;

class Program
{
    static void Main(string[] args)
    {
        Product product1 = new Product(1, 100, "Product 1");
        Console.WriteLine(product1.ToString());

        Product product2 = new Product(2, 200, "Product 2", "Product 2 Description", "Product 2 Image",
                                       "Product 2 Category", Availability.OUT_OF_STOCK, "Brand 2");
        Console.WriteLine(product2.ToString());
    }
}
