using System;
using JOJO_Coffee_Management_System.Bill;
using JOJO_Coffee_Management_System.Menu;

namespace JOJO_Coffee_Management_System.User
{
    public class UserUI
    {
        private UserService _userService;
        private MenuService _menuService;
        private MenuUI _menuUI;
        private BillService _billService;
        private BillUI _billUI;

        public UserUI(UserService userService, MenuService menuService,
            MenuUI menuUI, BillService billService, BillUI billUI)
        {
            _userService = userService;
            _menuService = menuService;
            _menuUI = menuUI;
            _billService = billService;
            _billUI = billUI;
        }

        public void Run()
        {
            UserModel user = _userService.GetCurrentUser();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("========== USER PANEL (" + user.Role + ") ==========");
                Console.WriteLine("1. View Menu");
                Console.WriteLine("2. Order Item");
                Console.WriteLine("3. Search Item");
                Console.WriteLine("4. View Total Bill");
                Console.WriteLine("5. Calculate Discount");
                Console.WriteLine("6. Clear Bill");
                Console.WriteLine("7. Logout");
                Console.Write("Enter your choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        _menuUI.DisplayMenu();
                        Pause();
                        break;
                    case "2":
                        OrderItem();
                        break;
                    case "3":
                        SearchItem();
                        break;
                    case "4":
                        _billUI.ShowBill();
                        Pause();
                        break;
                    case "5":
                        _billUI.ShowDiscount();
                        Pause();
                        break;
                    case "6":
                        Console.Write("Clear current bill and add it to total sales? (yes/no): ");
                        string answer = Console.ReadLine();
                        if (answer != null && answer.Trim().ToLower() == "yes")
                        {
                            _billService.ClearBill();
                            Console.WriteLine("Bill cleared and sales updated!");
                        }
                        else
                        {
                            Console.WriteLine("Cancelled.");
                        }
                        Pause();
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

        private void OrderItem()
        {
            _menuUI.DisplayMenu();
            Console.Write("Enter item ID: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Invalid item ID!");
                Pause();
                return;
            }

            MenuModel item = _menuService.GetItemById(id);
            if (item == null)
            {
                Console.WriteLine("Item not found!");
                Pause();
                return;
            }

            Console.Write("Enter quantity: ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
            {
                Console.WriteLine("Quantity must be a positive number!");
                Pause();
                return;
            }

            _billService.AddToBill(item.Price, quantity);
            Console.WriteLine(item.ItemName + " added to bill.");
            Console.WriteLine("Item total: " + (item.Price * quantity));
            Pause();
        }

        private void SearchItem()
        {
            Console.Write("Enter item name: ");
            string name = Console.ReadLine();
            MenuModel item = _menuService.SearchItem(name);

            if (item == null)
                Console.WriteLine("Item not found!");
            else
                Console.WriteLine("Found: " + item.ItemName + " | Price: " + item.Price);

            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
