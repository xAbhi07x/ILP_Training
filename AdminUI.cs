using System;
using System.Linq;
using TrainingManagementSystem.BusinessLogic;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem
{
    public static class AdminUI
    {
        private static AdminService adminService = new AdminService();

        public static void ShowAdminMenu(User admin, ref User currentUser)
        {
            Console.WriteLine("══════════ ADMIN MENU ══════════");
            Console.WriteLine("1. User Management");
            Console.WriteLine("2. Batch Management");
            Console.WriteLine("3. Course Management");
            Console.WriteLine("4. View Reports");
            Console.WriteLine("5. Logout");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    UserManagementMenu();
                    break;
                case "2":
                    BatchManagementMenu();
                    break;
                case "3":
                    CourseManagementMenu();
                    break;
                case "4":
                    ReportsMenu();
                    break;
                case "5":
                    currentUser = null;
                    Console.WriteLine("\n✓ Logged out successfully!");
                    Program.PauseAndContinue();
                    break;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Program.PauseAndContinue();
                    break;
            }
        }

        static void UserManagementMenu()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              USER MANAGEMENT                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");
            Console.WriteLine("1. Add New User");
            Console.WriteLine("2. View All Users");
            Console.WriteLine("3. View Users by Role");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Back");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddUser();
                    break;
                case "2":
                    ViewAllUsers();
                    break;
                case "3":
                    ViewUsersByRole();
                    break;
                case "4":
                    DeleteUser();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Program.PauseAndContinue();
                    break;
            }
        }

        static void AddUser()
        {
            Console.Clear();
            Console.WriteLine("═══════════ ADD NEW USER ═══════════\n");

            string username = Program.ReadInput("Username: ");
            string password = Program.ReadInput("Password: ");
            string fullName = Program.ReadInput("Full Name: ");
            string email = Program.ReadInput("Email: ");
            string phone = Program.ReadInput("Phone Number: ");

            Console.WriteLine("\nSelect Role:");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Trainer");
            Console.WriteLine("3. Trainee");
            Console.Write("Choice: ");
            string roleChoice = Console.ReadLine();

            string role = roleChoice switch
            {
                "1" => "Admin",
                "2" => "Trainer",
                "3" => "Trainee",
                _ => "Trainee"
            };

            adminService.AddUser(username, password, fullName, email, phone, role);
            Program.PauseAndContinue();
        }

        static void ViewAllUsers()
        {
            Console.Clear();
            var users = adminService.GetAllUsers();
            
            Console.WriteLine($"\n{"Role",-12}{"ID",-6}{"Full Name",-30}{"Username",-20}{"Email",-30}");
            Console.WriteLine(new string('─', 98));

            foreach (var user in users)
            {
                Console.WriteLine($"{user.Role,-12}{user.UserId,-6}{user.FullName,-30}{user.Username,-20}{user.Email,-30}");
            }

            Console.WriteLine($"\nTotal Users: {users.Count}");
            Program.PauseAndContinue();
        }

        static void ViewUsersByRole()
        {
            Console.Write("\nEnter Role (Admin/Trainer/Trainee): ");
            string role = Console.ReadLine();

            var users = adminService.GetUsersByRole(role);
            
            Console.WriteLine($"\n{role}s:");
            Console.WriteLine($"{"ID",-6}{"Full Name",-30}{"Username",-20}{"Email",-30}");
            Console.WriteLine(new string('─', 86));

            foreach (var user in users)
            {
                Console.WriteLine($"{user.UserId,-6}{user.FullName,-30}{user.Username,-20}{user.Email,-30}");
            }

            Console.WriteLine($"\nTotal: {users.Count}");
            Program.PauseAndContinue();
        }

        static void DeleteUser()
        {
            int userId = Program.ReadInt("\nEnter User ID to delete: ");
            adminService.DeleteUser(userId);
            Program.PauseAndContinue();
        }

        static void BatchManagementMenu()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              BATCH MANAGEMENT                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");
            Console.WriteLine("1. Create New Batch");
            Console.WriteLine("2. View All Batches");
            Console.WriteLine("3. Assign Trainer to Batch");
            Console.WriteLine("4. Assign Course to Batch");
            Console.WriteLine("5. Enroll Trainee to Batch");
            Console.WriteLine("6. View Trainees in Batch");
            Console.WriteLine("7. Back");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateBatch();
                    break;
                case "2":
                    ViewAllBatches();
                    break;
                case "3":
                    AssignTrainerToBatch();
                    break;
                case "4":
                    AssignCourseToBatch();
                    break;
                case "5":
                    EnrollTraineeToBatch();
                    break;
                case "6":
                    ViewTraineesInBatch();
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Program.PauseAndContinue();
                    break;
            }
        }

        static void CreateBatch()
        {
            Console.Clear();
            Console.WriteLine("═══════════ CREATE NEW BATCH ═══════════\n");

            string batchName = Program.ReadInput("Batch Name: ");
            DateTime startDate = Program.ReadDate("Start Date");
            DateTime endDate = Program.ReadDate("End Date");

            Console.Write("Assign Trainer? (y/n): ");
            int? trainerId = null;
            if (Console.ReadLine()?.ToLower() == "y")
            {
                var trainers = adminService.GetUsersByRole("Trainer");
                Console.WriteLine("\nAvailable Trainers:");
                foreach (var t in trainers)
                {
                    Console.WriteLine($"{t.UserId}. {t.FullName}");
                }
                trainerId = Program.ReadInt("Select Trainer ID: ");
            }

            adminService.CreateBatch(batchName, startDate, endDate, trainerId);
            Program.PauseAndContinue();
        }

        static void ViewAllBatches()
        {
            Console.Clear();
            var batches = adminService.GetAllBatches();

            Console.WriteLine($"\n{"ID",-6}{"Batch Name",-25}{"Trainer",-25}{"Start Date",-15}{"End Date",-15}");
            Console.WriteLine(new string('─', 86));

            foreach (var batch in batches)
            {
                Console.WriteLine($"{batch.BatchId,-6}{batch.BatchName,-25}{batch.TrainerName ?? "Not Assigned",-25}{batch.StartDate:yyyy-MM-dd,-15}{batch.EndDate:yyyy-MM-dd,-15}");
            }

            Console.WriteLine($"\nTotal Batches: {batches.Count}");
            Program.PauseAndContinue();
        }

        static void AssignTrainerToBatch()
        {
            ViewAllBatches();
            int batchId = Program.ReadInt("\nEnter Batch ID: ");

            var trainers = adminService.GetUsersByRole("Trainer");
            Console.WriteLine("\nAvailable Trainers:");
            foreach (var t in trainers)
            {
                Console.WriteLine($"{t.UserId}. {t.FullName}");
            }

            int trainerId = Program.ReadInt("Select Trainer ID: ");
            adminService.AssignTrainerToBatch(batchId, trainerId);
            Program.PauseAndContinue();
        }

        static void AssignCourseToBatch()
        {
            ViewAllBatches();
            int batchId = Program.ReadInt("\nEnter Batch ID: ");

            var courses = adminService.GetAllCourses();
            Console.WriteLine("\nAvailable Courses:");
            foreach (var c in courses)
            {
                Console.WriteLine($"{c.CourseId}. {c.CourseName}");
            }

            int courseId = Program.ReadInt("Select Course ID: ");
            DateTime? startDate = Program.ReadDate("Course Start Date");
            DateTime? endDate = Program.ReadDate("Course End Date");

            adminService.AssignCourseToBatch(batchId, courseId, startDate, endDate);
            Program.PauseAndContinue();
        }

        static void EnrollTraineeToBatch()
        {
            ViewAllBatches();
            int batchId = Program.ReadInt("\nEnter Batch ID: ");

            var trainees = adminService.GetUsersByRole("Trainee");
            Console.WriteLine("\nAvailable Trainees:");
            foreach (var t in trainees)
            {
                Console.WriteLine($"{t.UserId}. {t.FullName}");
            }

            int traineeId = Program.ReadInt("Select Trainee ID: ");
            adminService.EnrollTraineeToBatch(batchId, traineeId);
            Program.PauseAndContinue();
        }

        static void ViewTraineesInBatch()
        {
            int batchId = Program.ReadInt("Enter Batch ID: ");
            var trainees = adminService.GetTraineesInBatch(batchId);

            Console.WriteLine($"\n{"ID",-6}{"Full Name",-30}{"Email",-30}");
            Console.WriteLine(new string('─', 66));

            foreach (var trainee in trainees)
            {
                Console.WriteLine($"{trainee.UserId,-6}{trainee.FullName,-30}{trainee.Email,-30}");
            }

            Console.WriteLine($"\nTotal Trainees: {trainees.Count}");
            Program.PauseAndContinue();
        }

        static void CourseManagementMenu()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              COURSE MANAGEMENT                     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");
            Console.WriteLine("1. Add New Course");
            Console.WriteLine("2. View All Courses");
            Console.WriteLine("3. Delete Course");
            Console.WriteLine("4. Back");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCourse();
                    break;
                case "2":
                    ViewAllCourses();
                    break;
                case "3":
                    DeleteCourse();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Program.PauseAndContinue();
                    break;
            }
        }

        static void AddCourse()
        {
            Console.Clear();
            Console.WriteLine("═══════════ ADD NEW COURSE ═══════════\n");

            string courseName = Program.ReadInput("Course Name: ");
            string description = Program.ReadInput("Description: ");
            int durationHours = Program.ReadInt("Duration (hours): ");

            adminService.AddCourse(courseName, description, durationHours);
            Program.PauseAndContinue();
        }

        static void ViewAllCourses()
        {
            Console.Clear();
            var courses = adminService.GetAllCourses();

            Console.WriteLine($"\n{"ID",-6}{"Course Name",-30}{"Duration (hrs)",-15}{"Description",-40}");
            Console.WriteLine(new string('─', 91));

            foreach (var course in courses)
            {
                Console.WriteLine($"{course.CourseId,-6}{course.CourseName,-30}{course.DurationInHours,-15}{course.CourseDescription,-40}");
            }

            Console.WriteLine($"\nTotal Courses: {courses.Count}");
            Program.PauseAndContinue();
        }

        static void DeleteCourse()
        {
            int courseId = Program.ReadInt("\nEnter Course ID to delete: ");
            adminService.DeleteCourse(courseId);
            Program.PauseAndContinue();
        }

        static void ReportsMenu()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  REPORTS                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");
            Console.WriteLine("1. All Users Report");
            Console.WriteLine("2. All Batches Report");
            Console.WriteLine("3. Back");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    adminService.ViewAllUsersReport();
                    Program.PauseAndContinue();
                    break;
                case "2":
                    adminService.ViewAllBatchesReport();
                    Program.PauseAndContinue();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Program.PauseAndContinue();
                    break;
            }
        }
    }
}
