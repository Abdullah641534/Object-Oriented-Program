using System;
using System.Collections.Generic;

namespace JOJO_Coffee_Management_System.Menu
{
    public class MenuService
    {
        private MenuRepo _repo;
        private List<MenuModel> _menuItems;

        public event EventHandler MenuUpdated;

        public MenuService(MenuRepo repo)
        {
            _repo = repo;
            _menuItems = _repo.LoadMenu();
        }

        public List<MenuModel> GetAllItems()
        {
            return _menuItems;
        }

        public MenuModel GetItemById(int id)
        {
            foreach (MenuModel item in _menuItems)
            {
                if (item.Id == id)
                    return item;
            }
            return null;
        }

        public MenuModel SearchItem(string name)
        {
            if (name == null)
                return null;

            foreach (MenuModel item in _menuItems)
            {
                if (item.ItemName.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
                    return item;
            }
            return null;
        }

        public void AddItem(string name, int price)
        {
            int newId = 1;
            foreach (MenuModel item in _menuItems)
            {
                if (item.Id >= newId)
                    newId = item.Id + 1;
            }

            _menuItems.Add(new MenuModel(newId, name.Trim(), price));
            SaveAndNotify();
        }

        public bool UpdatePrice(int id, int newPrice)
        {
            MenuModel item = GetItemById(id);
            if (item == null)
                return false;

            item.Price = newPrice;
            SaveAndNotify();
            return true;
        }

        public bool DeleteItem(int id)
        {
            MenuModel item = GetItemById(id);
            if (item == null)
                return false;

            _menuItems.Remove(item);

            for (int i = 0; i < _menuItems.Count; i++)
                _menuItems[i].Id = i + 1;

            SaveAndNotify();
            return true;
        }

        public void ResetMenu()
        {
            _menuItems.Clear();
            SaveAndNotify();
        }

        private void SaveAndNotify()
        {
            _repo.SaveMenu(_menuItems);
            if (MenuUpdated != null)
                MenuUpdated(this, EventArgs.Empty);
        }
    }
}
