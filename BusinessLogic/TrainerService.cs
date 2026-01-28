using System;
using System.Collections.Generic;
using System.Linq;
using TrainingManagementSystem.DataAccess;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.BusinessLogic
{
    public class TrainerService
    {
        private readonly BatchRepository _batchRepository;
        private readonly AttendanceRepository _attendanceRepository;
        private readonly TestRepository _testRepository;
        private readonly CourseRepository _courseRepository;

        public TrainerService()
        {
            _batchRepository = new BatchRepository();
            _attendanceRepository = new AttendanceRepository();
            _testRepository = new TestRepository();
            _courseRepository = new CourseRepository();
        }

        // ========== Batch Management ==========

        public List<Batch> GetMyBatches(int trainerId)
        {
            return _batchRepository.GetByTrainer(trainerId);
        }

        public List<User> GetTraineesInBatch(int batchId)
        {
            return _batchRepository.GetTraineesByBatch(batchId);
        }

        public List<Course> GetCoursesInBatch(int batchId)
        {
            return _batchRepository.GetCoursesByBatch(batchId);
        }

        // ========== Attendance Management ==========

        public bool MarkAttendance(int batchId, int traineeId, DateTime date, string status, int trainerId)
        {
            try
            {
                var attendance = new Attendance
                {
                    BatchId = batchId,
                    TraineeId = traineeId,
                    AttendanceDate = date,
                    Status = status,
                    MarkedBy = trainerId
                };

                _attendanceRepository.Add(attendance);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error marking attendance: {ex.Message}");
                return false;
            }
        }

        public bool MarkBulkAttendance(int batchId, DateTime date, Dictionary<int, string> traineeStatusMap, int trainerId)
        {
            try
            {
                int successCount = 0;
                foreach (var entry in traineeStatusMap)
                {
                    if (MarkAttendance(batchId, entry.Key, date, entry.Value, trainerId))
                    {
                        successCount++;
                    }
                }
                
                Console.WriteLine($"✓ Attendance marked for {successCount}/{traineeStatusMap.Count} trainees!");
                return successCount > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error in bulk attendance: {ex.Message}");
                return false;
            }
        }

        public List<Attendance> GetAttendanceByDate(int batchId, DateTime date)
        {
            return _attendanceRepository.GetByBatchAndDate(batchId, date);
        }

        public void ViewBatchAttendanceReport(int batchId, DateTime date)
        {
            var attendanceList = _attendanceRepository.GetByBatchAndDate(batchId, date);
            
            Console.WriteLine($"\n========================================");
            Console.WriteLine($"  ATTENDANCE REPORT - {date:yyyy-MM-dd}");
            Console.WriteLine("========================================");

            if (attendanceList.Count == 0)
            {
                Console.WriteLine("No attendance marked for this date.");
            }
            else
            {
                int present = attendanceList.Count(a => a.Status == "Present");
                int absent = attendanceList.Count(a => a.Status == "Absent");
                int late = attendanceList.Count(a => a.Status == "Late");

                Console.WriteLine($"Total: {attendanceList.Count} | Present: {present} | Absent: {absent} | Late: {late}\n");

                foreach (var attendance in attendanceList)
                {
                    string statusIcon = attendance.Status == "Present" ? "✓" : attendance.Status == "Absent" ? "✗" : "⚠";
                    Console.WriteLine($"{statusIcon} {attendance.TraineeName,-30} {attendance.Status}");
                }
            }
            Console.WriteLine("========================================\n");
        }

        // ========== Test Management ==========

        public bool CreateTest(string testName, int courseId, int batchId, DateTime testDate, 
                               int maxMarks, int passingMarks, int duration, int trainerId)
        {
            try
            {
                var test = new Test
                {
                    TestName = testName,
                    CourseId = courseId,
                    BatchId = batchId,
                    TestDate = testDate,
                    MaxMarks = maxMarks,
                    PassingMarks = passingMarks,
                    Duration = duration,
                    CreatedBy = trainerId
                };

                int testId = _testRepository.Add(test);
                if (testId > 0)
                {
                    Console.WriteLine($"✓ Test '{testName}' created successfully! (ID: {testId})");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error creating test: {ex.Message}");
            }
            return false;
        }

        public List<Test> GetTestsByBatch(int batchId)
        {
            return _testRepository.GetByBatch(batchId);
        }

        public Test GetTestById(int testId)
        {
            return _testRepository.GetById(testId);
        }

        // ========== Test Results Management ==========

        public bool EnterTestResult(int testId, int traineeId, decimal marks, string status, string remarks, int trainerId)
        {
            try
            {
                var result = new TestResult
                {
                    TestId = testId,
                    TraineeId = traineeId,
                    MarksObtained = marks,
                    Status = status,
                    Remarks = remarks,
                    EvaluatedBy = trainerId
                };

                _testRepository.AddResult(result);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error entering result: {ex.Message}");
                return false;
            }
        }

        public List<TestResult> GetTestResults(int testId)
        {
            return _testRepository.GetResultsByTest(testId);
        }

        public void ViewTestResultsReport(int testId)
        {
            var test = _testRepository.GetById(testId);
            var results = _testRepository.GetResultsByTest(testId);

            Console.WriteLine($"\n========================================");
            Console.WriteLine($"  TEST RESULTS: {test?.TestName}");
            Console.WriteLine("========================================");
            Console.WriteLine($"Max Marks: {test?.MaxMarks} | Passing: {test?.PassingMarks}");
            Console.WriteLine($"Total Students: {results.Count}\n");

            if (results.Count == 0)
            {
                Console.WriteLine("No results entered yet.");
            }
            else
            {
                int pass = results.Count(r => r.Status == "Pass");
                int fail = results.Count(r => r.Status == "Fail");
                int absent = results.Count(r => r.Status == "Absent");

                Console.WriteLine($"Pass: {pass} | Fail: {fail} | Absent: {absent}");
                Console.WriteLine($"Pass Percentage: {(results.Count > 0 ? (pass * 100.0 / results.Count) : 0):F2}%\n");

                Console.WriteLine($"{"Rank",-6}{"Name",-30}{"Marks",-10}{"Status",-10}");
                Console.WriteLine(new string('-', 56));

                int rank = 1;
                foreach (var result in results.Where(r => r.Status != "Absent").OrderByDescending(r => r.MarksObtained))
                {
                    Console.WriteLine($"{rank,-6}{result.TraineeName,-30}{result.MarksObtained,-10}{result.Status,-10}");
                    rank++;
                }
            }
            Console.WriteLine("========================================\n");
        }

        // ========== Trainee Progress Tracking ==========

        public void ViewTraineeProgressReport(int traineeId, int batchId)
        {
            var attendanceList = _attendanceRepository.GetByTrainee(traineeId);
            var testResults = _testRepository.GetResultsByTrainee(traineeId);
            var attendancePercentage = _attendanceRepository.GetAttendancePercentage(traineeId, batchId);
            var averageMarks = _testRepository.GetAverageMarks(traineeId);

            Console.WriteLine($"\n========================================");
            Console.WriteLine($"       TRAINEE PROGRESS REPORT");
            Console.WriteLine("========================================");
            Console.WriteLine($"Attendance: {attendancePercentage:F2}%");
            Console.WriteLine($"Average Marks: {averageMarks:F2}");
            Console.WriteLine($"Tests Taken: {testResults.Count(r => r.Status != "Absent")}/{testResults.Count}");
            Console.WriteLine("========================================\n");
        }
    }
}
