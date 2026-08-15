using System.ComponentModel.DataAnnotations;

public class Bill
{
    [Key]
    public int BillId { get; set; }
    public DateTime BillCreatedAt { get; set; }
    public List<Order> Orders { get; set; }
    public Bill(int billId, DateTime billCreatedAt, List<Order> orders)
    {   
        BillId = billId;
        BillCreatedAt = billCreatedAt;
        Orders = orders;
    }
    public int CalculateTotal()
    {
        return Orders.Sum(order => order.CalculateBillAmount(order.Quantity) + order.CalculateShippingCost(order.Distance));
    }
    
public override string ToString()
{
    return string.Join("\n", Orders.Select(order => order.ToCompactString()));
}

}
