public interface IBillable
{
    int CalculateBillAmount(int quantity);
    int CalculateShippingCost(int distance);
    
    
}
