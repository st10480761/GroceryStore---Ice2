using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryStore
{
    abstract class Gitems
    {

        public string ItemName { get; set; }
        public double ItemPrice { get; set; }

        public abstract void DisplayItem();

    }
}
