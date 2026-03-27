namespace GroceryStore
{
    class Purchase : CPurchase
    {
        double total = 0;
        public override void BuyItem(string name, double price)
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"{name} added to cart");
            total += price;
        }

        public override double GetTotal()
        {
            return total;
        }
    }
}
