namespace FastFoodSystem
{
    public interface IDiscountStrategy
    {
       
        double ApplyDiscount(double originalPrice);
    }
}