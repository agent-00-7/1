public class PhysicalProduct : Product
{
    public int ProductHeight { get; set; }
    public int ProductWidth { get; set; }
    public int ProductLength { get; set; }
    public int ProductWeight { get; set; }
    public int ProductQuantity { get; set; }
    public int ProductShippingConstant { get; set; }

    public PhysicalProduct (int productId, string productName, string productDescription, int productPrice,
     Category productCategory, string productBrand, int productDurationDays, int productHeight,
      int productWidth, int productLength, int productWeight, int productQuantity, int productShippingConstant) 
     
     : base(productId, productName, productDescription, productPrice, productCategory, productBrand, productDurationDays)
    {
        ProductHeight = productHeight;
        ProductWidth = productWidth;
        ProductLength = productLength;
        ProductWeight = productWeight;
        ProductQuantity = productQuantity;
        ProductShippingConstant = productShippingConstant;
    }
    //methods
    public void UpdateProductQuantity(int quantity)
    {
        if (quantity > 0)
        {
            ProductQuantity += quantity;
            ProductAvailability = Availability.AVAILABLE;
        }
        else
        { 
            ProductAvailability = Availability.OUT_OF_STOCK;
        }
    }
    public void UpdateProductWeight(int weight)
    {
        if (ProductWeight + weight < 0)
        {
            ProductWeight = 0;
        }
        else
        {
            ProductWeight += weight;
        }
   
    }
    public int CalculateShippingCost(int distance)
    {
        if (distance > 0)
        {
            return ProductShippingConstant * distance;
        }
        else
        {
            return 0;
        }
    }

}