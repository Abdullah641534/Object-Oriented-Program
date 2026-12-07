using System;
using System.Collections.Generic;
using System.IO;

namespace JOJO_Coffee_Management_System.Menu
{
    public class MenuRepo
    {
        private string filePath = "menu.txt";

        public MenuRepo()
        {
            if (!File.Exists(filePath))
            {
                List<MenuModel> defaultItems = new List<MenuModel>();
                defaultItems.Add(new MenuModel(1, "Espresso", 200));
                defaultItems.Add(new MenuModel(2, "Latte", 250));
                defaultItems.Add(new MenuModel(3, "Cappuccino", 300));
                defaultItems.Add(new MenuModel(4, "Mocha", 280));
                defaultItems.Add(new MenuModel(5, "Americano", 220));
                SaveMenu(defaultItems);
            }
        }

        public void SaveMenu(List<MenuModel> list)
        {
            List<string> lines = new List<string>();
            foreach (MenuModel item in list)
            {
                string safeName = item.ItemName.Replace("|", " ");
                lines.Add(item.Id + "|" + safeName + "|" + item.Price);
            }
            File.WriteAllLines(filePath, lines.ToArray());
        }

        public List<MenuModel> LoadMenu()
        {
            List<MenuModel> list = new List<MenuModel>();

            if (!File.Exists(filePath))
                return list;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                int id, price;

                if (parts.Length == 3 &&
                    int.TryParse(parts[0], out id) &&
                    int.TryParse(parts[2], out price))
                {
                    list.Add(new MenuModel(id, parts[1], price));
                }
            }

            return list;
        }
    }
}
