public class Product
{
    //properties
    public int ProductId { get; private set; }
    public int ProductPrice { get; private set; }
    public string ProductName { get; private set; }
    public string? ProductDescription { get; private set; }
    public string? ProductImage { get; private set; }
    public string? ProductCategory { get; private set; }
    public Availability ProductAvailability { get; private set; }
    public DateTime ProductCreatedAt { get; private set; }
    public string ProductBrand { get; private set; }

    //constructor
    public Product(int productId, int productPrice, string productName, string? productDescription,
                   string? productImage, string? productCategory, Availability productAvailability, string productBrand)
    {
        ProductId = productId;
        ProductPrice = productPrice;
        ProductName = productName;
        ProductDescription = productDescription;
        ProductImage = productImage;
        ProductCategory = productCategory;
        ProductAvailability = productAvailability;
        ProductCreatedAt = DateTime.Now;
        ProductBrand = productBrand;
    }

    public Product(int productId, int productPrice, string productName)
        : this(productId, productPrice, productName, null, null, null, Availability.AVAILABLE, "Unknown")
    {
    }

    public override string ToString()
    {
        return $"ProductId: {ProductId} | ProductPrice: {ProductPrice} | ProductName: {ProductName} | " +
               $"ProductDescription: {ProductDescription} | ProductImage: {ProductImage} | " +
               $"ProductCategory: {ProductCategory} | Availability: {ProductAvailability} | " +
               $"Brand: {ProductBrand} | CreatedAt: {ProductCreatedAt}";
    }
}
