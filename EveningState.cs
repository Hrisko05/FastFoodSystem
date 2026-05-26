using System;

namespace FastFoodSystem
{
    public class EveningState : IRestaurantState
    {
        public void UpdateState(RestaurantContext context)
        {
            Console.WriteLine("[EVENING] Closing the restaurant. Generating sales and revenue statistics...");

         
            context.SetState(new MorningState());
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Day ended. Ready for tomorrow morning.");
        }
    }
}