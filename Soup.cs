namespace FastFoodSystem
{
    public class Soup : MenuItem
    {
        public override string GetDescription()
        {
            return "Homemade Tomato Soup (Served with fresh basil)";
        }

        public override double GetPrice()
        {
            return 4.50;
        }
    }
}