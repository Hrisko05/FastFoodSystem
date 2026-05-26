namespace FastFoodSystem
{
  
    public class Burger : MenuItem
    {
      
        public override string GetDescription()
        {
            return "Classic Burger";
        }

        public override double GetPrice()
        {
            return 5.50; //цена
        }
    }
}