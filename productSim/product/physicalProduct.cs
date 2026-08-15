public class PhysicalProduct : Product
{
    public int ProductHeight { get; set; }
    public int ProductWidth { get; set; }
    public int ProductLength { get; set; }
    public int ProductWeight { get; set; }
    public int ProductQuantity { get; set; }

    public PhysicalProduct (int productId, string productName, string productDescription, int productPrice,
     Category productCategory, string productBrand, int productDurationDays, int productHeight,
      int productWidth, int productLength, int productWeight, int productQuantity) 
     
     : base(productId, productName, productDescription, productPrice, productCategory, productBrand, productDurationDays)
    {
        ProductHeight = productHeight;
        ProductWidth = productWidth;
        ProductLength = productLength;
        ProductWeight = productWeight;
        ProductQuantity = productQuantity;
    }
    //methods
    public void UpdateProductQuantity(int quantity)
    {
        if (ProductQuantity + quantity > 0)
        {
            ProductQuantity += quantity;
        }
        else
        {
            ProductQuantity = 0;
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
    
}