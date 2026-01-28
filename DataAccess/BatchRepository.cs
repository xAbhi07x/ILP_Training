using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.DataAccess
{
    public class BatchRepository
    {
        /// <summary>
        /// Add a new batch
        /// </summary>
        public int Add(Batch batch)
        {
            string query = @"INSERT INTO Batches (BatchName, StartDate, EndDate, TrainerId, IsActive) 
                            VALUES (@BatchName, @StartDate, @EndDate, @TrainerId, @IsActive);
                            SELECT last_insert_rowid();";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchName", batch.BatchName);
                    command.Parameters.AddWithValue("@StartDate", batch.StartDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", batch.EndDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@TrainerId", batch.TrainerId.HasValue ? (object)batch.TrainerId.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", batch.IsActive ? 1 : 0);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Get batch by ID with trainer name
        /// </summary>
        public Batch GetById(int batchId)
        {
            string query = @"SELECT b.*, u.FullName as TrainerName 
                            FROM Batches b
                            LEFT JOIN Users u ON b.TrainerId = u.UserId
                            WHERE b.BatchId = @BatchId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToBatch(reader);
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Get all active batches
        /// </summary>
        public List<Batch> GetAll()
        {
            string query = @"SELECT b.*, u.FullName as TrainerName 
                            FROM Batches b
                            LEFT JOIN Users u ON b.TrainerId = u.UserId
                            WHERE b.IsActive = 1 
                            ORDER BY b.StartDate DESC";
            var batches = new List<Batch>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            batches.Add(MapToBatch(reader));
                        }
                    }
                }
            }
            return batches;
        }

        /// <summary>
        /// Get batches by trainer
        /// </summary>
        public List<Batch> GetByTrainer(int trainerId)
        {
            string query = @"SELECT b.*, u.FullName as TrainerName 
                            FROM Batches b
                            LEFT JOIN Users u ON b.TrainerId = u.UserId
                            WHERE b.TrainerId = @TrainerId AND b.IsActive = 1 
                            ORDER BY b.StartDate DESC";
            var batches = new List<Batch>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TrainerId", trainerId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            batches.Add(MapToBatch(reader));
                        }
                    }
                }
            }
            return batches;
        }

        /// <summary>
        /// Update batch
        /// </summary>
        public bool Update(Batch batch)
        {
            string query = @"UPDATE Batches 
                            SET BatchName = @BatchName, StartDate = @StartDate, EndDate = @EndDate, 
                                TrainerId = @TrainerId, IsActive = @IsActive
                            WHERE BatchId = @BatchId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batch.BatchId);
                    command.Parameters.AddWithValue("@BatchName", batch.BatchName);
                    command.Parameters.AddWithValue("@StartDate", batch.StartDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", batch.EndDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@TrainerId", batch.TrainerId.HasValue ? (object)batch.TrainerId.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", batch.IsActive ? 1 : 0);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Delete batch (soft delete)
        /// </summary>
        public bool Delete(int batchId)
        {
            string query = "UPDATE Batches SET IsActive = 0 WHERE BatchId = @BatchId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Assign course to batch
        /// </summary>
        public bool AssignCourse(int batchId, int courseId, DateTime? startDate, DateTime? endDate)
        {
            string query = @"INSERT OR IGNORE INTO BatchCourses (BatchId, CourseId, StartDate, EndDate) 
                            VALUES (@BatchId, @CourseId, @StartDate, @EndDate)";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    command.Parameters.AddWithValue("@CourseId", courseId);
                    command.Parameters.AddWithValue("@StartDate", startDate.HasValue ? startDate.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", endDate.HasValue ? endDate.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Enroll trainee to batch
        /// </summary>
        public bool EnrollTrainee(int batchId, int traineeId)
        {
            string query = @"INSERT OR IGNORE INTO BatchTrainees (BatchId, TraineeId, EnrollmentDate, Status) 
                            VALUES (@BatchId, @TraineeId, @EnrollmentDate, 'Active')";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    command.Parameters.AddWithValue("@TraineeId", traineeId);
                    command.Parameters.AddWithValue("@EnrollmentDate", DateTime.Today.ToString("yyyy-MM-dd"));

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Get trainees in a batch
        /// </summary>
        public List<User> GetTraineesByBatch(int batchId)
        {
            string query = @"SELECT u.* 
                            FROM Users u
                            INNER JOIN BatchTrainees bt ON u.UserId = bt.TraineeId
                            WHERE bt.BatchId = @BatchId AND bt.Status = 'Active'
                            ORDER BY u.FullName";
            var trainees = new List<User>();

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
                            trainees.Add(MapToUser(reader));
                        }
                    }
                }
            }
            return trainees;
        }

        /// <summary>
        /// Get courses assigned to a batch
        /// </summary>
        public List<Course> GetCoursesByBatch(int batchId)
        {
            string query = @"SELECT c.* 
                            FROM Courses c
                            INNER JOIN BatchCourses bc ON c.CourseId = bc.CourseId
                            WHERE bc.BatchId = @BatchId
                            ORDER BY bc.StartDate";
            var courses = new List<Course>();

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
                            courses.Add(MapToCourse(reader));
                        }
                    }
                }
            }
            return courses;
        }

        private Batch MapToBatch(SqliteDataReader reader)
        {
            return new Batch
            {
                BatchId = reader.GetInt32(reader.GetOrdinal("BatchId")),
                BatchName = reader.GetString(reader.GetOrdinal("BatchName")),
                StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate"))),
                TrainerId = reader.IsDBNull(reader.GetOrdinal("TrainerId")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("TrainerId")),
                TrainerName = reader.IsDBNull(reader.GetOrdinal("TrainerName")) ? null : reader.GetString(reader.GetOrdinal("TrainerName")),
                IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                CreatedDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedDate")))
            };
        }

        private User MapToUser(SqliteDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                Password = reader.GetString(reader.GetOrdinal("Password")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                CreatedDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedDate")))
            };
        }

        private Course MapToCourse(SqliteDataReader reader)
        {
            return new Course
            {
                CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                CourseDescription = reader.IsDBNull(reader.GetOrdinal("CourseDescription")) ? null : reader.GetString(reader.GetOrdinal("CourseDescription")),
                DurationInHours = reader.GetInt32(reader.GetOrdinal("DurationInHours")),
                IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                CreatedDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedDate")))
            };
        }
    }
}
