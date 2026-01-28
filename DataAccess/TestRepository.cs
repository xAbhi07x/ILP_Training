using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.DataAccess
{
    public class TestRepository
    {
        /// <summary>
        /// Create a new test
        /// </summary>
        public int Add(Test test)
        {
            string query = @"INSERT INTO Tests (TestName, CourseId, BatchId, TestDate, MaxMarks, PassingMarks, Duration, CreatedBy) 
                            VALUES (@TestName, @CourseId, @BatchId, @TestDate, @MaxMarks, @PassingMarks, @Duration, @CreatedBy);
                            SELECT last_insert_rowid();";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestName", test.TestName);
                    command.Parameters.AddWithValue("@CourseId", test.CourseId);
                    command.Parameters.AddWithValue("@BatchId", test.BatchId);
                    command.Parameters.AddWithValue("@TestDate", test.TestDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@MaxMarks", test.MaxMarks);
                    command.Parameters.AddWithValue("@PassingMarks", test.PassingMarks);
                    command.Parameters.AddWithValue("@Duration", test.Duration);
                    command.Parameters.AddWithValue("@CreatedBy", test.CreatedBy);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Get test by ID
        /// </summary>
        public Test GetById(int testId)
        {
            string query = @"SELECT t.*, c.CourseName, b.BatchName 
                            FROM Tests t
                            INNER JOIN Courses c ON t.CourseId = c.CourseId
                            INNER JOIN Batches b ON t.BatchId = b.BatchId
                            WHERE t.TestId = @TestId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestId", testId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToTest(reader);
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Get all tests for a batch
        /// </summary>
        public List<Test> GetByBatch(int batchId)
        {
            string query = @"SELECT t.*, c.CourseName, b.BatchName 
                            FROM Tests t
                            INNER JOIN Courses c ON t.CourseId = c.CourseId
                            INNER JOIN Batches b ON t.BatchId = b.BatchId
                            WHERE t.BatchId = @BatchId
                            ORDER BY t.TestDate DESC";
            var tests = new List<Test>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tests.Add(MapToTest(reader));
                        }
                    }
                }
            }
            return tests;
        }

        /// <summary>
        /// Update test
        /// </summary>
        public bool Update(Test test)
        {
            string query = @"UPDATE Tests 
                            SET TestName = @TestName, CourseId = @CourseId, BatchId = @BatchId, 
                                TestDate = @TestDate, MaxMarks = @MaxMarks, PassingMarks = @PassingMarks, Duration = @Duration
                            WHERE TestId = @TestId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestId", test.TestId);
                    command.Parameters.AddWithValue("@TestName", test.TestName);
                    command.Parameters.AddWithValue("@CourseId", test.CourseId);
                    command.Parameters.AddWithValue("@BatchId", test.BatchId);
                    command.Parameters.AddWithValue("@TestDate", test.TestDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@MaxMarks", test.MaxMarks);
                    command.Parameters.AddWithValue("@PassingMarks", test.PassingMarks);
                    command.Parameters.AddWithValue("@Duration", test.Duration);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Delete test
        /// </summary>
        public bool Delete(int testId)
        {
            string query = "DELETE FROM Tests WHERE TestId = @TestId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestId", testId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // ========== Test Results Methods ==========

        /// <summary>
        /// Add test result for a trainee
        /// </summary>
        public int AddResult(TestResult result)
        {
            string query = @"INSERT OR REPLACE INTO TestResults (TestId, TraineeId, MarksObtained, Status, Remarks, EvaluatedBy) 
                            VALUES (@TestId, @TraineeId, @MarksObtained, @Status, @Remarks, @EvaluatedBy);
                            SELECT last_insert_rowid();";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestId", result.TestId);
                    command.Parameters.AddWithValue("@TraineeId", result.TraineeId);
                    command.Parameters.AddWithValue("@MarksObtained", result.MarksObtained);
                    command.Parameters.AddWithValue("@Status", result.Status);
                    command.Parameters.AddWithValue("@Remarks", result.Remarks ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@EvaluatedBy", result.EvaluatedBy);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Get all results for a test
        /// </summary>
        public List<TestResult> GetResultsByTest(int testId)
        {
            string query = @"SELECT tr.*, u.FullName as TraineeName, t.TestName
                            FROM TestResults tr
                            INNER JOIN Users u ON tr.TraineeId = u.UserId
                            INNER JOIN Tests t ON tr.TestId = t.TestId
                            WHERE tr.TestId = @TestId
                            ORDER BY tr.MarksObtained DESC";
            var results = new List<TestResult>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TestId", testId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(MapToTestResult(reader));
                        }
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// Get all results for a trainee
        /// </summary>
        public List<TestResult> GetResultsByTrainee(int traineeId)
        {
            string query = @"SELECT tr.*, u.FullName as TraineeName, t.TestName
                            FROM TestResults tr
                            INNER JOIN Users u ON tr.TraineeId = u.UserId
                            INNER JOIN Tests t ON tr.TestId = t.TestId
                            WHERE tr.TraineeId = @TraineeId
                            ORDER BY tr.EvaluatedDate DESC";
            var results = new List<TestResult>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TraineeId", traineeId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(MapToTestResult(reader));
                        }
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// Get average marks for a trainee
        /// </summary>
        public decimal GetAverageMarks(int traineeId)
        {
            string query = @"SELECT AVG(MarksObtained) as AvgMarks 
                            FROM TestResults 
                            WHERE TraineeId = @TraineeId AND Status != 'Absent'";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TraineeId", traineeId);
                    var result = command.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        private Test MapToTest(SqliteDataReader reader)
        {
            return new Test
            {
                TestId = reader.GetInt32(reader.GetOrdinal("TestId")),
                TestName = reader.GetString(reader.GetOrdinal("TestName")),
                CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                BatchId = reader.GetInt32(reader.GetOrdinal("BatchId")),
                BatchName = reader.GetString(reader.GetOrdinal("BatchName")),
                TestDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("TestDate"))),
                MaxMarks = reader.GetInt32(reader.GetOrdinal("MaxMarks")),
                PassingMarks = reader.GetInt32(reader.GetOrdinal("PassingMarks")),
                Duration = reader.GetInt32(reader.GetOrdinal("Duration")),
                CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                CreatedDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedDate")))
            };
        }

        private TestResult MapToTestResult(SqliteDataReader reader)
        {
            return new TestResult
            {
                ResultId = reader.GetInt32(reader.GetOrdinal("ResultId")),
                TestId = reader.GetInt32(reader.GetOrdinal("TestId")),
                TestName = reader.GetString(reader.GetOrdinal("TestName")),
                TraineeId = reader.GetInt32(reader.GetOrdinal("TraineeId")),
                TraineeName = reader.GetString(reader.GetOrdinal("TraineeName")),
                MarksObtained = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("MarksObtained"))),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                EvaluatedBy = reader.GetInt32(reader.GetOrdinal("EvaluatedBy")),
                EvaluatedDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EvaluatedDate")))
            };
        }
    }
}
