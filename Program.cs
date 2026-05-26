using System;
using System.Collections.Generic;
using FastFoodSystem;

namespace FastFoodSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== WELCOME TO THE FAST FOOD SYSTEM ===");

            RestaurantContext restaurant = new RestaurantContext();

            int totalSalesCount = 0;
            double totalSessionRevenue = 0;
            string feedbackNotes = "No feedback provided.";
            int cookingTimeMinutes = 15;
            string groupNote = "";

            restaurant.Work();
            Console.WriteLine("Press Enter to open the restaurant for lunch...");
            Console.ReadLine();

            restaurant.Work();

            //групови поръчки
            Console.WriteLine("\nIs this a group order? (y/n): ");
            string isGroup = Console.ReadLine().ToLower();
            if (isGroup == "y" || isGroup == "yes")
            {
                cookingTimeMinutes = 45;
                groupNote = "\n   * [Warning] Due to high volume, 1 item from this group order will be completed tomorrow.";
            }

            //отделни менута
            Console.WriteLine("\nSelect Customer Type for Discounts & Special Menus:");
            Console.WriteLine("1. Standard Customer (No Discount)");
            Console.WriteLine("2. Loyal Customer (10% Off)");
            Console.WriteLine("3. Child (20% Off + Access to Kids Menu)");
            Console.WriteLine("4. Elderly (20% Off + Access to Healthy Menu)");
            Console.Write("Your choice (1-4): ");
            string discountChoice = Console.ReadLine();

            List<MenuItem> shoppingCart = new List<MenuItem>();
            bool keepOrdering = true;

            while (keepOrdering)
            {
                MenuItem order = null;

                // // 1. ИЗБОР НА ЯСТИЕ
                Console.WriteLine("\nSelect your meal:");
                Console.WriteLine("1. Classic Burger - $5.50");
                Console.WriteLine("2. Italian Pizza - $8.90");
                Console.WriteLine("3. Caesar Salad - $6.20");
                Console.WriteLine("4. Tomato Soup - $4.50");

                //отделни менута
                if (discountChoice == "3")
                {
                    Console.WriteLine("K. Mini Chicken Nuggets & Fries (Kids Special) - $3.50");
                }
                else if (discountChoice == "4")
                {
                    Console.WriteLine("H. Low-Sodium Oatmeal & Fruit Bowl (Elderly Special) - $3.80");
                }

                Console.WriteLine("5. Finish food selection & proceed to checkout");
                Console.Write("Your choice: ");

                string foodChoice = Console.ReadLine().ToUpper();

                if (foodChoice == "1")
                {
                    order = new Burger();
                }
                else if (foodChoice == "2")
                {
                    order = new Pizza();
                }
                else if (foodChoice == "3")
                {
                    order = new Salad();
                }
                else if (foodChoice == "4")
                {
                    order = new Soup();
                }
                //отделни менута
                else if (foodChoice == "K" && discountChoice == "3")
                {
                    order = new Burger();
                }
                else if (foodChoice == "H" && discountChoice == "4")
                {
                    order = new Soup();
                }
                else if (foodChoice == "5")
                {
                    if (shoppingCart.Count == 0)
                    {
                        Console.WriteLine("Your cart is empty! Please select at least one item.");
                        continue;
                    }
                    keepOrdering = false;
                    continue;
                }
                else
                {
                    order = new Burger();
                    Console.WriteLine("-> Default selection applied: Classic Burger.");
                }

                shoppingCart.Add(order);
                Console.WriteLine($"[ADDED] Total items in cart: {shoppingCart.Count}");
            }

            // //клиент
            Console.Write("\nEnter customer name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = "Guest";
            Customer customer = new Customer(name);

            // //доставка
            Console.WriteLine("\nDo you want Home Delivery for your entire order? (Extra $2.00)");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No, eat here");
            Console.Write("Your choice (1-2): ");

            string deliveryChoice = Console.ReadLine();

            // //отстъпка
            if (discountChoice == "2")
            {
                customer.SetDiscountStrategy(new LoyalCustomerDiscount());
            }
            else if (discountChoice == "3" || discountChoice == "4")
            {
                customer.SetDiscountStrategy(new KidsDiscount());
            }

            //обратна връзка
            Console.Write("\nPlease leave your feedback or complaints about our service: ");
            string userFeedback = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(userFeedback))
            {
                feedbackNotes = userFeedback;
            }

            double totalBasePrice = 0;
            string itemsSummary = "";

            foreach (var item in shoppingCart)
            {
                totalBasePrice += item.GetPrice();
                itemsSummary += $"\n   * {item.GetDescription()} (${item.GetPrice():F2})";
            }

            if (deliveryChoice == "1")
            {
                totalBasePrice += 2.00;
                itemsSummary += "\n   * [Service] Home Delivery ($2.00)";
            }

            double finalPrice = customer.CalculateFinalPrice(totalBasePrice);

            totalSalesCount = shoppingCart.Count;
            totalSessionRevenue = finalPrice;

            // // касов бон
            string receiptText = $"====== RECEIPT FOR {customer.Name.ToUpper()} ======\n" +
                                 $"$Items: {itemsSummary}\n" +
                                 $"----------------------------------\n" +
                                 $"$Estimated Cooking Time: {cookingTimeMinutes} minutes" + groupNote + "\n" +
                                 $"$Customer Feedback: {feedbackNotes}\n" +
                                 $"----------------------------------\n" +
                                 $"$Base Price (with delivery if any): ${totalBasePrice:F2}\n" +
                                 $"$Final Price (After Discounts): ${finalPrice:F2}\n" +
                                 $"$Date: {DateTime.Now}\n" +
                                 $"==================================";

            Console.WriteLine("\n" + receiptText + "\n");

            // //Записване във файл
            FileManager.SaveReport("receipt.txt", receiptText);

            Console.WriteLine("\nPress Enter to close the restaurant and look at evening stats...");
            Console.ReadLine();

            restaurant.Work();

            string dailyReportText = $"===== DAILY STATS REPORT =====\n" +
                                     $"Total Items Sold: {totalSalesCount}\n" +
                                     $"Total Accumulated Revenue: ${totalSessionRevenue:F2}\n" +
                                     $"Session Feedback Received: {feedbackNotes}\n" +
                                     $"Report Generated: {DateTime.Now}\n" +
                                     $"{new string('=', 30)}";

            Console.WriteLine("\n" + dailyReportText + "\n");
            FileManager.SaveReport("daily_report.txt", dailyReportText);

            Console.WriteLine("\nPress Enter to exit the system...");
            Console.ReadLine();
        }
    }
}