namespace FastFoodSystem
{
    public class Customer
    {
        public string Name { get; set; }

        // отстъпки
        private IDiscountStrategy _discountStrategy;

        // При създаване на клиент, по подразбиране той няма отстъпка
        public Customer(string name)
        {
            Name = name;
            _discountStrategy = new NoDiscount();
        }

        
        public void SetDiscountStrategy(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

 
        public double CalculateFinalPrice(double price)
        {
            return _discountStrategy.ApplyDiscount(price);
        }
    }
}