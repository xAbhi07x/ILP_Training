using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.DataAccess
{
    public class CourseRepository
    {
        /// <summary>
        /// Add a new course
        /// </summary>
        public int Add(Course course)
        {
            string query = @"INSERT INTO Courses (CourseName, CourseDescription, DurationInHours, IsActive) 
                            VALUES (@CourseName, @CourseDescription, @DurationInHours, @IsActive);
                            SELECT last_insert_rowid();";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@CourseDescription", course.CourseDescription ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@DurationInHours", course.DurationInHours);
                    command.Parameters.AddWithValue("@IsActive", course.IsActive ? 1 : 0);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Get course by ID
        /// </summary>
        public Course GetById(int courseId)
        {
            string query = "SELECT * FROM Courses WHERE CourseId = @CourseId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", courseId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToCourse(reader);
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Get all active courses
        /// </summary>
        public List<Course> GetAll()
        {
            string query = "SELECT * FROM Courses WHERE IsActive = 1 ORDER BY CourseName";
            var courses = new List<Course>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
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

        /// <summary>
        /// Update course
        /// </summary>
        public bool Update(Course course)
        {
            string query = @"UPDATE Courses 
                            SET CourseName = @CourseName, CourseDescription = @CourseDescription, 
                                DurationInHours = @DurationInHours, IsActive = @IsActive
                            WHERE CourseId = @CourseId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", course.CourseId);
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@CourseDescription", course.CourseDescription ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@DurationInHours", course.DurationInHours);
                    command.Parameters.AddWithValue("@IsActive", course.IsActive ? 1 : 0);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Delete course (soft delete)
        /// </summary>
        public bool Delete(int courseId)
        {
            string query = "UPDATE Courses SET IsActive = 0 WHERE CourseId = @CourseId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", courseId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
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
