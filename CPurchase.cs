using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryStore
{
    abstract class CPurchase
    {
        public abstract void BuyItem(string name, double price);

        public abstract double GetTotal();
    }
}
