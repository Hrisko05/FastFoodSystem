namespace FastFoodSystem
{
    public class KidsDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
        {
            return originalPrice * 0.80; 
        }
    }
}