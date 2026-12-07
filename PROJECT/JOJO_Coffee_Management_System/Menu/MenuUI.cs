using System;
using System.Collections.Generic;

namespace JOJO_Coffee_Management_System.Menu
{
    public class MenuUI
    {
        private MenuService _service;

        public MenuUI(MenuService service)
        {
            _service = service;
        }

        public void DisplayMenu()
        {
            Console.WriteLine("\n------------- COFFEE MENU -------------");
            List<MenuModel> items = _service.GetAllItems();

            if (items.Count == 0)
            {
                Console.WriteLine("Menu is empty!");
                return;
            }

            Console.WriteLine("{0,-8}{1,-22}{2,10}", "ID", "Item", "Price");
            Console.WriteLine("---------------------------------------");

            foreach (MenuModel item in items)
                Console.WriteLine("{0,-8}{1,-22}{2,10}", item.Id, item.ItemName, item.Price);

            Console.WriteLine("---------------------------------------");
        }
    }
}
