namespace FastFoodSystem
{
    public class NoDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
        {
            return originalPrice; 
        }
    }
}
