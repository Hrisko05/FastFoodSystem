namespace FastFoodSystem
{
    public class Salad : MenuItem
    {
        public override string GetDescription()
        {
            return "Fresh Caesar Salad (With grilled chicken and croutons)";
        }

        public override double GetPrice()
        {
            return 6.20;
        }
    }
}