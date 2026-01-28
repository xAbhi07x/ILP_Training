using System;
using TrainingManagementSystem.DataAccess;
using TrainingManagementSystem.BusinessLogic;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem
{
    class Program
    {
        private static AuthService authService = new AuthService();
        private static User currentUser = null;

        static void Main(string[] args)
        {
            // Initialize database
            DatabaseHelper.InitializeDatabase();

            // Main application loop
            while (true)
            {
                Console.Clear();
                ShowHeader();

                if (currentUser == null)
                {
                    ShowLoginMenu();
                }
                else
                {
                    ShowRoleBasedMenu();
                }
            }
        }

        static void ShowHeader()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║   TRAINING MANAGEMENT SYSTEM - TCS FRESHERS        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            
            if (currentUser != null)
            {
                Console.WriteLine($"\nLogged in as: {currentUser.FullName} ({currentUser.Role})");
            }
            Console.WriteLine();
        }

        static void ShowLoginMenu()
        {
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Exit");
            Console.Write("\nSelect option: ");
            
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    Console.WriteLine("\nThank you for using Training Management System!");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("\nInvalid option!");
                    PauseAndContinue();
                    break;
            }
        }

        static void Login()
        {
            Console.Clear();
            ShowHeader();
            Console.WriteLine("═══════════ LOGIN ═══════════\n");

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            currentUser = authService.Login(username, password);

            if (currentUser == null)
            {
                Console.WriteLine("\n✗ Invalid username or password!");
                PauseAndContinue();
            }
            else
            {
                Console.WriteLine($"\n✓ Login successful!");
                PauseAndContinue();
            }
        }

        static void ShowRoleBasedMenu()
        {
            if (authService.IsAdmin(currentUser))
            {
                AdminUI.ShowAdminMenu(currentUser, ref currentUser);
            }
            else if (authService.IsTrainer(currentUser))
            {
                TrainerUI.ShowTrainerMenu(currentUser, ref currentUser);
            }
            else if (authService.IsTrainee(currentUser))
            {
                TraineeUI.ShowTraineeMenu(currentUser, ref currentUser);
            }
        }

        public static void PauseAndContinue()
        {
            Console.Write("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static string ReadInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? "";
        }

        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int result;
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input. " + prompt);
            }
            return result;
        }

        public static DateTime ReadDate(string prompt)
        {
            Console.Write(prompt + " (yyyy-MM-dd): ");
            DateTime result;
            while (!DateTime.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid date. " + prompt + " (yyyy-MM-dd): ");
            }
            return result;
        }

        public static decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            decimal result;
            while (!decimal.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input. " + prompt);
            }
            return result;
        }
    }
}
