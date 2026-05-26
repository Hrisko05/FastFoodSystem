using System;

namespace FastFoodSystem
{
    public class NoonState : IRestaurantState
    {
        public void UpdateState(RestaurantContext context)
        {
            Console.WriteLine("[NOON] Restaurant is open! Customers are placing orders from the menu...");

        
            context.SetState(new EveningState());
        }
    }
}