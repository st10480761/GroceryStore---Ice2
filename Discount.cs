using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryStore
{
    sealed class Discount
    {
        public double ApplyDiscount(double total)
        {
            if (total > 10000)
            {
                Console.WriteLine("Discount Applied");

                total = total * 0.9;
            }

            return total;
        }
    }
}