using System;
using TrainingManagementSystem.BusinessLogic;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem
{
    public static class TraineeUI
    {
        private static TraineeService traineeService = new TraineeService();

        public static void ShowTraineeMenu(User trainee, ref User currentUser)
        {
            Console.WriteLine("══════════ TRAINEE MENU ══════════");
            Console.WriteLine("1. View My Dashboard");
            Console.WriteLine("2. View My Batch & Courses");
            Console.WriteLine("3. View My Attendance");
            Console.WriteLine("4. View My Test Results");
            Console.WriteLine("5. Logout");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewDashboard(trainee);
                    break;
                case "2":
                    ViewMyBatchAndCourses(trainee);
                    break;
                case "3":
                    ViewMyAttendance(trainee);
                    break;
                case "4":
                    ViewMyTestResults(trainee);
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

        static void ViewDashboard(User trainee)
        {
            Console.Clear();
            traineeService.ViewMyProgressDashboard(trainee.UserId);
            Program.PauseAndContinue();
        }

        static void ViewMyBatchAndCourses(User trainee)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║           MY BATCH & COURSES                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");

            var batch = traineeService.GetMyBatch(trainee.UserId);
            if (batch == null)
            {
                Console.WriteLine("⚠ You are not enrolled in any batch yet.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine($"Batch: {batch.BatchName}");
            Console.WriteLine($"Trainer: {batch.TrainerName ?? "Not Assigned"}");
            Console.WriteLine($"Duration: {batch.StartDate:yyyy-MM-dd} to {batch.EndDate:yyyy-MM-dd}\n");

            var courses = traineeService.GetMyCourses(trainee.UserId);
            Console.WriteLine($"Enrolled Courses ({courses.Count}):");
            Console.WriteLine(new string('─', 50));

            foreach (var course in courses)
            {
                Console.WriteLine($"• {course.CourseName}");
                Console.WriteLine($"  Duration: {course.DurationInHours} hours");
                Console.WriteLine($"  Description: {course.CourseDescription}");
                Console.WriteLine();
            }

            Program.PauseAndContinue();
        }

        static void ViewMyAttendance(User trainee)
        {
            Console.Clear();
            traineeService.ViewMyAttendanceReport(trainee.UserId);
            Program.PauseAndContinue();
        }

        static void ViewMyTestResults(User trainee)
        {
            Console.Clear();
            traineeService.ViewMyTestResultsReport(trainee.UserId);
            Program.PauseAndContinue();
        }
    }
}
