namespace GroceryStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grocery[] items = new Grocery[5];

            items[0] = new Grocery
            {
                ItemName = "Mouse",
                ItemPrice = 2000
            };

            items[1] = new Grocery
            {
                ItemName = "Keyboard",
                ItemPrice = 4000
            };

            items[2] = new Grocery
            {
                ItemName = "Laptop Bag",
                ItemPrice = 3000
            };

            Console.WriteLine("###### Welcome to Michi's tech Store ######"); 

            items[3] = new Grocery();
            Console.WriteLine("Please enter item name: ");
            items[3].ItemName = Console.ReadLine();
            Console.WriteLine("Please enter item price: ");
            items[3].ItemPrice = int.Parse(Console.ReadLine());

            Console.WriteLine("=======================================");

            items[4] = new Grocery();
            Console.WriteLine("Please enter item name: ");
            items[4].ItemName = Console.ReadLine();
            Console.WriteLine("Please enter item price: ");
            items[4].ItemPrice = int.Parse(Console.ReadLine());

            Console.WriteLine("\n Available Grocery Items: ");
            Console.WriteLine("------------------------------------");

            for (int i = 0; i < items.Length; i++)
            { 
                Console.WriteLine(i + ": " + items[i].ItemName + " - R" + items[i].ItemPrice);
            }

            Purchase myPurchase = new Purchase();

            string option = "yes";

            while(option.ToLower() == "yes") 
            {
                Console.WriteLine("Select item number to buy: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice < 0 || choice >= items.Length)
                {
                    Console.WriteLine("Invalid choice. Try again");
                    continue;
                }

                myPurchase.BuyItem(items[choice].ItemName,
                                   items[choice].ItemPrice);
                
                Console.WriteLine("Would you like to buy something else: ");
                option = Console.ReadLine();

            }
                
            double total = myPurchase.GetTotal();

            Discount discount = new Discount();

            total = discount.ApplyDiscount(total);

            Console.WriteLine("====================================");
            Console.WriteLine($"Final Total: R{total}");
            Console.WriteLine("====================================");

        }
    }
}
