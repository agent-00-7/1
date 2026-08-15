using System.ComponentModel.DataAnnotations;

public abstract class Product 

{
    //fields
    [Key]
    public int           ProductId           { get;  set; }
    public string        ProductName         { get;  set; }
    public string?       ProductDescription  { get;  set; }    
    public int          ProductPrice        { get;  set; }
    public Category      ProductCategory     { get;  set; }
    public DateTime      ProductCreatedAt    { get;  set; }
    public DateTime      ProductExpiredAt    { get;  set; }
    public string        ProductBrand        { get;  set; }
    public Availability? ProductAvailability { get;  set; } = Availability.AVAILABLE;

    public Product(int productId, string productName, string productDescription, int productPrice,
     Category productCategory, string productBrand, int productDurationDays)
    {
        ProductId = productId;
        ProductName = productName;
        ProductDescription = productDescription;
        ProductPrice = productPrice;
        ProductCategory = productCategory;
        ProductBrand = productBrand;
        ProductCreatedAt = DateTime.Now;
        ProductExpiredAt = ProductCreatedAt.AddDays(productDurationDays);
    }


    //methods
    public void ExtendProductExpiration(int additionalDaysInHours)
    {
        if (ProductExpiredAt < DateTime.Now)
        {
            ProductExpiredAt = DateTime.Now.AddHours(additionalDaysInHours);
        }
        else
        {
            ProductExpiredAt = ProductExpiredAt.AddHours(additionalDaysInHours);
       
        }
    }
    public bool IsProductExpired()
    {
        return ProductExpiredAt < DateTime.Now;
    }
    public bool IsProductAvailable()
    {
        return ProductAvailability == Availability.AVAILABLE;
    }
    

}
