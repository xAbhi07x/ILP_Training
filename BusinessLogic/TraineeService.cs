using System;
using System.Collections.Generic;
using System.Linq;
using TrainingManagementSystem.DataAccess;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.BusinessLogic
{
    public class TraineeService
    {
        private readonly BatchRepository _batchRepository;
        private readonly AttendanceRepository _attendanceRepository;
        private readonly TestRepository _testRepository;
        private readonly CourseRepository _courseRepository;

        public TraineeService()
        {
            _batchRepository = new BatchRepository();
            _attendanceRepository = new AttendanceRepository();
            _testRepository = new TestRepository();
            _courseRepository = new CourseRepository();
        }

        // ========== My Batch Info ==========

        public Batch GetMyBatch(int traineeId)
        {
            // Get the batch the trainee is enrolled in
            var batches = _batchRepository.GetAll();
            foreach (var batch in batches)
            {
                var trainees = _batchRepository.GetTraineesByBatch(batch.BatchId);
                if (trainees.Any(t => t.UserId == traineeId))
                {
                    return batch;
                }
            }
            return null;
        }

        public List<Course> GetMyCourses(int traineeId)
        {
            var batch = GetMyBatch(traineeId);
            if (batch != null)
            {
                return _batchRepository.GetCoursesByBatch(batch.BatchId);
            }
            return new List<Course>();
        }

        // ========== Attendance ==========

        public List<Attendance> GetMyAttendance(int traineeId)
        {
            return _attendanceRepository.GetByTrainee(traineeId);
        }

        public decimal GetMyAttendancePercentage(int traineeId)
        {
            var batch = GetMyBatch(traineeId);
            if (batch != null)
            {
                return _attendanceRepository.GetAttendancePercentage(traineeId, batch.BatchId);
            }
            return 0;
        }

        public void ViewMyAttendanceReport(int traineeId)
        {
            var attendanceList = _attendanceRepository.GetByTrainee(traineeId);
            var batch = GetMyBatch(traineeId);
            var percentage = batch != null ? _attendanceRepository.GetAttendancePercentage(traineeId, batch.BatchId) : 0;

            Console.WriteLine($"\n========================================");
            Console.WriteLine($"       MY ATTENDANCE REPORT");
            Console.WriteLine("========================================");
            Console.WriteLine($"Attendance Percentage: {percentage:F2}%");
            Console.WriteLine($"Total Days: {attendanceList.Count}");

            int present = attendanceList.Count(a => a.Status == "Present");
            int absent = attendanceList.Count(a => a.Status == "Absent");
            int late = attendanceList.Count(a => a.Status == "Late");

            Console.WriteLine($"Present: {present} | Absent: {absent} | Late: {late}\n");

            Console.WriteLine($"{"Date",-15}{"Status",-15}{"Marked By",-30}");
            Console.WriteLine(new string('-', 60));

            foreach (var attendance in attendanceList.OrderByDescending(a => a.AttendanceDate).Take(10))
            {
                string statusIcon = attendance.Status == "Present" ? "✓" : attendance.Status == "Absent" ? "✗" : "⚠";
                Console.WriteLine($"{attendance.AttendanceDate:yyyy-MM-dd,-15}{statusIcon + " " + attendance.Status,-15}{attendance.MarkedByName,-30}");
            }

            if (attendanceList.Count > 10)
            {
                Console.WriteLine($"\n... and {attendanceList.Count - 10} more records");
            }

            Console.WriteLine("========================================\n");
        }

        // ========== Test Results ==========

        public List<TestResult> GetMyTestResults(int traineeId)
        {
            return _testRepository.GetResultsByTrainee(traineeId);
        }

        public decimal GetMyAverageMarks(int traineeId)
        {
            return _testRepository.GetAverageMarks(traineeId);
        }

        public void ViewMyTestResultsReport(int traineeId)
        {
            var results = _testRepository.GetResultsByTrainee(traineeId);
            var averageMarks = _testRepository.GetAverageMarks(traineeId);

            Console.WriteLine($"\n========================================");
            Console.WriteLine($"       MY TEST RESULTS");
            Console.WriteLine("========================================");
            Console.WriteLine($"Average Marks: {averageMarks:F2}");
            Console.WriteLine($"Total Tests: {results.Count}");

            int pass = results.Count(r => r.Status == "Pass");
            int fail = results.Count(r => r.Status == "Fail");
            int absent = results.Count(r => r.Status == "Absent");

            Console.WriteLine($"Pass: {pass} | Fail: {fail} | Absent: {absent}\n");

            if (results.Count == 0)
            {
                Console.WriteLine("No test results available yet.");
            }
            else
            {
                Console.WriteLine($"{"Test Name",-30}{"Marks",-15}{"Status",-10}{"Date",-15}");
                Console.WriteLine(new string('-', 70));

                foreach (var result in results.OrderByDescending(r => r.EvaluatedDate))
                {
                    string statusIcon = result.Status == "Pass" ? "✓" : result.Status == "Fail" ? "✗" : "-";
                    Console.WriteLine($"{result.TestName,-30}{result.MarksObtained,-15}{statusIcon + " " + result.Status,-10}{result.EvaluatedDate:yyyy-MM-dd,-15}");
                }
            }

            Console.WriteLine("========================================\n");
        }

        // ========== Overall Progress ==========

        public void ViewMyProgressDashboard(int traineeId)
        {
            var batch = GetMyBatch(traineeId);
            var courses = GetMyCourses(traineeId);
            var attendancePercentage = GetMyAttendancePercentage(traineeId);
            var averageMarks = GetMyAverageMarks(traineeId);
            var results = GetMyTestResults(traineeId);

            Console.WriteLine($"\n╔════════════════════════════════════════╗");
            Console.WriteLine($"║       MY PROGRESS DASHBOARD            ║");
            Console.WriteLine($"╚════════════════════════════════════════╝");

            if (batch != null)
            {
                Console.WriteLine($"\n📚 Batch: {batch.BatchName}");
                Console.WriteLine($"👨‍🏫 Trainer: {batch.TrainerName ?? "Not Assigned"}");
                Console.WriteLine($"📅 Duration: {batch.StartDate:yyyy-MM-dd} to {batch.EndDate:yyyy-MM-dd}");
            }
            else
            {
                Console.WriteLine("\n⚠ You are not enrolled in any batch yet.");
                return;
            }

            Console.WriteLine($"\n📋 Courses Enrolled: {courses.Count}");
            foreach (var course in courses)
            {
                Console.WriteLine($"   • {course.CourseName} ({course.DurationInHours}h)");
            }

            Console.WriteLine($"\n📊 Performance Metrics:");
            Console.WriteLine($"   Attendance: {attendancePercentage:F2}%");
            Console.WriteLine($"   Average Marks: {averageMarks:F2}");
            Console.WriteLine($"   Tests Completed: {results.Count(r => r.Status != "Absent")}/{results.Count}");

            if (results.Any())
            {
                int pass = results.Count(r => r.Status == "Pass");
                decimal passRate = (decimal)pass / results.Count * 100;
                Console.WriteLine($"   Pass Rate: {passRate:F2}%");
            }

            // Performance indicator
            Console.WriteLine($"\n🎯 Performance Status:");
            if (attendancePercentage >= 75 && averageMarks >= 60)
            {
                Console.WriteLine($"   ✓ EXCELLENT - Keep up the great work!");
            }
            else if (attendancePercentage >= 60 && averageMarks >= 50)
            {
                Console.WriteLine($"   ⚠ GOOD - You're doing well, but there's room for improvement.");
            }
            else
            {
                Console.WriteLine($"   ✗ NEEDS IMPROVEMENT - Please focus on attendance and studies.");
            }

            Console.WriteLine($"\n════════════════════════════════════════\n");
        }
    }
}
