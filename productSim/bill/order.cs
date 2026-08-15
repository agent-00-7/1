using System.ComponentModel.DataAnnotations;
public class Order : IBillable
{   [Key]
    public int OrderId { get; set; }
    const double tax_rate = 0.2;
    const double shipping_rate = 0.1;

    public Product Product { get; set; }
    public int Quantity { get; set; }
    public int Distance { get; set; }

    public Order(int orderId, Product product, int quantity, int distance = 0)
    {
        OrderId = orderId;
        Product = product;
        Quantity = quantity;
        Distance = distance;
    }

    public int CalculateBillAmount(int quantity)
    {
        return (int)(Product.ProductPrice * Quantity * (1 + tax_rate));
    }

    public int CalculateShippingCost(int distance)
    {
        if (Product is not PhysicalProduct physicalProduct) return 0;
        else return (int)(physicalProduct.ProductWeight * shipping_rate * distance);
    }
public string toString()
{
    return $"OrderId: {OrderId}, Product: {Product.ProductName}, Quantity: {Quantity}, Distance: {Distance}, TotalBill: {CalculateBillAmount(Quantity) + CalculateShippingCost(Distance)}";
}
public string ToCompactString()
{
    return $"{OrderId},{Product.ProductName},{Quantity},{CalculateBillAmount(Quantity)+CalculateShippingCost(Distance)}";
}


}