using System;
using System.Collections.Generic;
using System.Text;

namespace JOJO_Coffee.Menu
{
    class MenuModel
    {
        public int Id;
        public string ItemName;
        public int Price;

        public MenuModel(int id, string itemName, int price)
        {
            Id = id;
            ItemName = itemName;
            Price = price;
        }
    }
}
