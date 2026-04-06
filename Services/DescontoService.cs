public delegate decimal CalculateDelegate(decimal price);

public class DiscountService
{
    public decimal ApplyDiscount(decimal price)
    {
        return price * 0.9m;
    }
}