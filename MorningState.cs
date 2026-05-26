using System;

namespace FastFoodSystem
{
    public class MorningState : IRestaurantState
    {
        public void UpdateState(RestaurantContext context)
        {
            Console.WriteLine("[MORNING] Starting food preparation and cooking daily specials...");

       
            context.SetState(new NoonState());
        }
    }
}