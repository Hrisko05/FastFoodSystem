namespace FastFoodSystem
{
    public class Pizza : MenuItem
    {
        public override string GetDescription()
        {
            return "Italian Pizza (Tomato sauce, Mozzarella, Oregano)";
        }

        public override double GetPrice()
        {
            return 8.90; 
        }
    }
}