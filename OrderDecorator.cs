namespace FastFoodSystem
{

    public abstract class OrderDecorator : MenuItem
    {
        protected MenuItem _menuItem; 

        public OrderDecorator(MenuItem menuItem)
        {
            _menuItem = menuItem;
        }
    }
}

