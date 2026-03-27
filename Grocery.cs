using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryStore
{
    class Grocery : Gitems
    {
        public override void DisplayItem()
        {
            Console.WriteLine($"{ItemName} - R{ItemPrice}");
        }

    }
}
