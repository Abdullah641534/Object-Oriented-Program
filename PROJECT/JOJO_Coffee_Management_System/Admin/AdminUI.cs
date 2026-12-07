using System;
using JOJO_Coffee_Management_System.Bill;
using JOJO_Coffee_Management_System.Menu;

namespace JOJO_Coffee_Management_System.Admin
{
    public class AdminUI
    {
        private AdminService _adminService;
        private MenuService _menuService;
        private MenuUI _menuUI;
        private BillService _billService;
        private BillUI _billUI;

        public AdminUI(AdminService adminService, MenuService menuService,
            MenuUI menuUI, BillService billService, BillUI billUI)
        {
            _adminService = adminService;
            _menuService = menuService;
            _menuUI = menuUI;
            _billService = billService;
            _billUI = billUI;
        }

        public void Run()
        {
            Console.Clear();
            Console.WriteLine("========== ADMIN LOGIN ==========");
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            int password;

            if (!int.TryParse(Console.ReadLine(), out password) ||
                !_adminService.CheckLogin(username, password))
            {
                Console.WriteLine("Invalid username or password!");
                Pause();
                return;
            }

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("========== ADMIN PANEL ==========");
                Console.WriteLine("1. View Menu");
                Console.WriteLine("2. Add Item");
                Console.WriteLine("3. Update Price");
                Console.WriteLine("4. Delete Item");
                Console.WriteLine("5. Total Sales");
                Console.WriteLine("6. Reset Menu");
                Console.WriteLine("7. Logout");
                Console.Write("Enter your choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        _menuUI.DisplayMenu();
                        Pause();
                        break;
                    case "2":
                        AddItem();
                        break;
                    case "3":
                        UpdatePrice();
                        break;
                    case "4":
                        DeleteItem();
                        break;
                    case "5":
                        _billUI.ShowTotalSales();
                        Pause();
                        break;
                    case "6":
                        ResetMenu();
                        break;
                    case "7":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }

        private void AddItem()
        {
            Console.Write("Enter item name: ");
            string name = Console.ReadLine();
            Console.Write("Enter item price: ");
            int price;

            if (string.IsNullOrWhiteSpace(name) ||
                !int.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.WriteLine("Invalid item name or price!");
            }
            else
            {
                _menuService.AddItem(name, price);
                Console.WriteLine("Item added successfully!");
            }
            Pause();
        }

        private void UpdatePrice()
        {
            _menuUI.DisplayMenu();
            Console.Write("Enter item ID: ");
            int id;
            Console.Write("Enter new price: ");
            int price;

            if (!int.TryParse(ReadPreviousInput(), out id) ||
                !int.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.WriteLine("Invalid ID or price!");
            }
            else if (_menuService.UpdatePrice(id, price))
            {
                Console.WriteLine("Price updated successfully!");
            }
            else
            {
                Console.WriteLine("Item ID not found!");
            }
            Pause();
        }

        private string ReadPreviousInput()
        {
            return Console.ReadLine();
        }

        private void DeleteItem()
        {
            _menuUI.DisplayMenu();
            Console.Write("Enter item ID to delete: ");
            int id;

            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Invalid ID!");
            }
            else if (_menuService.DeleteItem(id))
            {
                Console.WriteLine("Item deleted successfully!");
            }
            else
            {
                Console.WriteLine("Item ID not found!");
            }
            Pause();
        }

        private void ResetMenu()
        {
            Console.Write("Are you sure you want to clear the complete menu? (yes/no): ");
            string answer = Console.ReadLine();

            if (answer != null && answer.Trim().ToLower() == "yes")
            {
                _menuService.ResetMenu();
                Console.WriteLine("Menu reset successfully!");
            }
            else
            {
                Console.WriteLine("Reset cancelled.");
            }
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
