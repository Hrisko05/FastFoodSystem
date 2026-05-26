namespace FastFoodSystem
{
    public class LoyalCustomerDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
        {
            return originalPrice * 0.90; 
        }
    }
}