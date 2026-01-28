using System;
using System.Collections.Generic;
using System.Linq;
using TrainingManagementSystem.BusinessLogic;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem
{
    public static class TrainerUI
    {
        private static TrainerService trainerService = new TrainerService();

        public static void ShowTrainerMenu(User trainer, ref User currentUser)
        {
            Console.WriteLine("══════════ TRAINER MENU ══════════");
            Console.WriteLine("1. View My Batches");
            Console.WriteLine("2. Mark Attendance");
            Console.WriteLine("3. View Attendance Report");
            Console.WriteLine("4. Create Test");
            Console.WriteLine("5. Enter Test Results");
            Console.WriteLine("6. View Test Results");
            Console.WriteLine("7. View Trainee Progress");
            Console.WriteLine("8. Logout");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewMyBatches(trainer);
                    break;
                case "2":
                    MarkAttendance(trainer);
                    break;
                case "3":
                    ViewAttendanceReport(trainer);
                    break;
                case "4":
                    CreateTest(trainer);
                    break;
                case "5":
                    EnterTestResults(trainer);
                    break;
                case "6":
                    ViewTestResults(trainer);
                    break;
                case "7":
                    ViewTraineeProgress(trainer);
                    break;
                case "8":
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

        static void ViewMyBatches(User trainer)
        {
            Console.Clear();
            var batches = trainerService.GetMyBatches(trainer.UserId);

            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              MY ASSIGNED BATCHES                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");

            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you yet.");
            }
            else
            {
                foreach (var batch in batches)
                {
                    var trainees = trainerService.GetTraineesInBatch(batch.BatchId);
                    var courses = trainerService.GetCoursesInBatch(batch.BatchId);

                    Console.WriteLine($"Batch ID: {batch.BatchId}");
                    Console.WriteLine($"Name: {batch.BatchName}");
                    Console.WriteLine($"Duration: {batch.StartDate:yyyy-MM-dd} to {batch.EndDate:yyyy-MM-dd}");
                    Console.WriteLine($"Trainees: {trainees.Count}");
                    Console.WriteLine($"Courses: {string.Join(", ", courses.Select(c => c.CourseName))}");
                    Console.WriteLine(new string('─', 50));
                }
            }

            Program.PauseAndContinue();
        }

        static void MarkAttendance(User trainer)
        {
            Console.Clear();
            Console.WriteLine("═══════════ MARK ATTENDANCE ═══════════\n");

            var batches = trainerService.GetMyBatches(trainer.UserId);
            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("Your Batches:");
            foreach (var b in batches)
            {
                Console.WriteLine($"{b.BatchId}. {b.BatchName}");
            }

            int batchId = Program.ReadInt("\nSelect Batch ID: ");
            DateTime date = Program.ReadDate("Attendance Date");

            var trainees = trainerService.GetTraineesInBatch(batchId);
            if (trainees.Count == 0)
            {
                Console.WriteLine("\nNo trainees enrolled in this batch.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("\nMark attendance for each trainee:");
            Console.WriteLine("Enter: P (Present), A (Absent), L (Late)\n");

            var statusMap = new Dictionary<int, string>();

            foreach (var trainee in trainees)
            {
                Console.Write($"{trainee.FullName,-30} : ");
                string input = Console.ReadLine()?.ToUpper() ?? "P";

                string status = input switch
                {
                    "P" => "Present",
                    "A" => "Absent",
                    "L" => "Late",
                    _ => "Present"
                };

                statusMap[trainee.UserId] = status;
            }

            trainerService.MarkBulkAttendance(batchId, date, statusMap, trainer.UserId);
            Program.PauseAndContinue();
        }

        static void ViewAttendanceReport(User trainer)
        {
            Console.Clear();
            var batches = trainerService.GetMyBatches(trainer.UserId);
            
            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("Your Batches:");
            foreach (var b in batches)
            {
                Console.WriteLine($"{b.BatchId}. {b.BatchName}");
            }

            int batchId = Program.ReadInt("\nSelect Batch ID: ");
            DateTime date = Program.ReadDate("Select Date");

            trainerService.ViewBatchAttendanceReport(batchId, date);
            Program.PauseAndContinue();
        }

        static void CreateTest(User trainer)
        {
            Console.Clear();
            Console.WriteLine("═══════════ CREATE NEW TEST ═══════════\n");

            var batches = trainerService.GetMyBatches(trainer.UserId);
            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("Your Batches:");
            foreach (var b in batches)
            {
                Console.WriteLine($"{b.BatchId}. {b.BatchName}");
            }

            int batchId = Program.ReadInt("\nSelect Batch ID: ");

            var courses = trainerService.GetCoursesInBatch(batchId);
            Console.WriteLine("\nCourses in this batch:");
            foreach (var c in courses)
            {
                Console.WriteLine($"{c.CourseId}. {c.CourseName}");
            }

            int courseId = Program.ReadInt("\nSelect Course ID: ");
            string testName = Program.ReadInput("Test Name: ");
            DateTime testDate = Program.ReadDate("Test Date");
            int maxMarks = Program.ReadInt("Maximum Marks: ");
            int passingMarks = Program.ReadInt("Passing Marks: ");
            int duration = Program.ReadInt("Duration (minutes): ");

            trainerService.CreateTest(testName, courseId, batchId, testDate, maxMarks, passingMarks, duration, trainer.UserId);
            Program.PauseAndContinue();
        }

        static void EnterTestResults(User trainer)
        {
            Console.Clear();
            Console.WriteLine("═══════════ ENTER TEST RESULTS ═══════════\n");

            var batches = trainerService.GetMyBatches(trainer.UserId);
            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("Your Batches:");
            foreach (var b in batches)
            {
                Console.WriteLine($"{b.BatchId}. {b.BatchName}");
            }

            int batchId = Program.ReadInt("\nSelect Batch ID: ");

            var tests = trainerService.GetTestsByBatch(batchId);
            if (tests.Count == 0)
            {
                Console.WriteLine("\nNo tests created for this batch yet.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("\nTests:");
            foreach (var t in tests)
            {
                Console.WriteLine($"{t.TestId}. {t.TestName} - Max: {t.MaxMarks}, Pass: {t.PassingMarks}");
            }

            int testId = Program.ReadInt("\nSelect Test ID: ");
            var test = trainerService.GetTestById(testId);

            var trainees = trainerService.GetTraineesInBatch(batchId);
            Console.WriteLine($"\nEnter marks for each trainee (Max: {test.MaxMarks}, Pass: {test.PassingMarks}):\n");

            foreach (var trainee in trainees)
            {
                Console.WriteLine($"\n{trainee.FullName}:");
                decimal marks = Program.ReadDecimal("  Marks Obtained: ");
                string status = marks >= test.PassingMarks ? "Pass" : "Fail";
                
                Console.Write("  Was Absent? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    marks = 0;
                    status = "Absent";
                }

                string remarks = Program.ReadInput("  Remarks (optional): ");

                trainerService.EnterTestResult(testId, trainee.UserId, marks, status, remarks, trainer.UserId);
            }

            Console.WriteLine("\n✓ All test results entered successfully!");
            Program.PauseAndContinue();
        }

        static void ViewTestResults(User trainer)
        {
            Console.Clear();
            var batches = trainerService.GetMyBatches(trainer.UserId);

            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("Your Batches:");
            foreach (var b in batches)
            {
                Console.WriteLine($"{b.BatchId}. {b.BatchName}");
            }

            int batchId = Program.ReadInt("\nSelect Batch ID: ");

            var tests = trainerService.GetTestsByBatch(batchId);
            if (tests.Count == 0)
            {
                Console.WriteLine("\nNo tests found for this batch.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("\nTests:");
            foreach (var t in tests)
            {
                Console.WriteLine($"{t.TestId}. {t.TestName}");
            }

            int testId = Program.ReadInt("\nSelect Test ID: ");
            trainerService.ViewTestResultsReport(testId);
            Program.PauseAndContinue();
        }

        static void ViewTraineeProgress(User trainer)
        {
            Console.Clear();
            var batches = trainerService.GetMyBatches(trainer.UserId);

            if (batches.Count == 0)
            {
                Console.WriteLine("No batches assigned to you.");
                Program.PauseAndContinue();
                return;
            }

            Console.WriteLine("Your Batches:");
            foreach (var b in batches)
            {
                Console.WriteLine($"{b.BatchId}. {b.BatchName}");
            }

            int batchId = Program.ReadInt("\nSelect Batch ID: ");

            var trainees = trainerService.GetTraineesInBatch(batchId);
            Console.WriteLine("\nTrainees:");
            foreach (var t in trainees)
            {
                Console.WriteLine($"{t.UserId}. {t.FullName}");
            }

            int traineeId = Program.ReadInt("\nSelect Trainee ID: ");
            trainerService.ViewTraineeProgressReport(traineeId, batchId);
            Program.PauseAndContinue();
        }
    }
}
