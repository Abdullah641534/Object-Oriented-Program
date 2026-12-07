using System;
using JOJO_Coffee_Management_System.Admin;
using JOJO_Coffee_Management_System.Bill;
using JOJO_Coffee_Management_System.Menu;
using JOJO_Coffee_Management_System.User;

namespace JOJO_Coffee_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "JOJO Coffee Management System";

            MenuRepo menuRepo = new MenuRepo();
            MenuService menuService = new MenuService(menuRepo);
            MenuUI menuUI = new MenuUI(menuService);

            BillRepo billRepo = new BillRepo();
            BillService billService = new BillService(billRepo);
            BillUI billUI = new BillUI(billService);

            UserRepo userRepo = new UserRepo();
            UserService userService = new UserService(userRepo);
            UserUI userUI = new UserUI(userService, menuService, menuUI, billService, billUI);

            AdminRepo adminRepo = new AdminRepo();
            AdminService adminService = new AdminService(adminRepo);
            AdminUI adminUI = new AdminUI(adminService, menuService, menuUI, billService, billUI);

            MainMenuUI mainMenu = new MainMenuUI(adminUI, userUI);
            mainMenu.Run();
        }
    }

    public class MainMenuUI
    {
        private AdminUI _adminUI;
        private UserUI _userUI;

        public MainMenuUI(AdminUI adminUI, UserUI userUI)
        {
            _adminUI = adminUI;
            _userUI = userUI;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("==================================");
                Console.WriteLine("       JOJO COFFEE MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine("1. User Panel");
                Console.WriteLine("2. Admin Login");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _userUI.Run();
                        break;
                    case "2":
                        _adminUI.Run();
                        break;
                    case "3":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Thank you for visiting JOJO Coffee!");
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
