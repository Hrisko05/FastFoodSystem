namespace FastFoodSystem
{
    public class DeliveryDecorator : OrderDecorator
    {
        //конструктор кое ястие ще доставяме
        public DeliveryDecorator(MenuItem menuItem) : base(menuItem)
        {
        }

        public override string GetDescription()
        {
         
            return _menuItem.GetDescription() + " + Home Delivery";
        }

        public override double GetPrice()
        {
            // добавяме 2.00 лв. за доставка
            return _menuItem.GetPrice() + 2.00;
        }
    }
}