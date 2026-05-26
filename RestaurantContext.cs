using System;

namespace FastFoodSystem
{
    public class RestaurantContext
    {
        
        private IRestaurantState _currentState;

     
        public RestaurantContext()
        {
          
            _currentState = new MorningState();
        }

       
        public void SetState(IRestaurantState state)
        {
            _currentState = state;
        }

      
        public void Work()
        {
            _currentState.UpdateState(this);
        }
    }
}