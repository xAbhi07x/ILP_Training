using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.DataAccess
{
    public class UserRepository
    {
        /// <summary>
        /// Add a new user
        /// </summary>
        public int Add(User user)
        {
            string query = @"INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role, IsActive) 
                            VALUES (@Username, @Password, @FullName, @Email, @PhoneNumber, @Role, @IsActive);
                            SELECT last_insert_rowid();";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@FullName", user.FullName);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Role", user.Role);
                    command.Parameters.AddWithValue("@IsActive", user.IsActive ? 1 : 0);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        public User GetById(int userId)
        {
            string query = "SELECT * FROM Users WHERE UserId = @UserId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToUser(reader);
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Get user by username
        /// </summary>
        public User GetByUsername(string username)
        {
            string query = "SELECT * FROM Users WHERE Username = @Username";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToUser(reader);
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Get all users by role
        /// </summary>
        public List<User> GetByRole(string role)
        {
            string query = "SELECT * FROM Users WHERE Role = @Role AND IsActive = 1 ORDER BY FullName";
            var users = new List<User>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Role", role);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(MapToUser(reader));
                        }
                    }
                }
            }
            return users;
        }

        /// <summary>
        /// Get all users
        /// </summary>
        public List<User> GetAll()
        {
            string query = "SELECT * FROM Users WHERE IsActive = 1 ORDER BY Role, FullName";
            var users = new List<User>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(MapToUser(reader));
                        }
                    }
                }
            }
            return users;
        }

        /// <summary>
        /// Update user
        /// </summary>
        public bool Update(User user)
        {
            string query = @"UPDATE Users 
                            SET Username = @Username, Password = @Password, FullName = @FullName, 
                                Email = @Email, PhoneNumber = @PhoneNumber, Role = @Role, IsActive = @IsActive
                            WHERE UserId = @UserId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", user.UserId);
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@FullName", user.FullName);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Role", user.Role);
                    command.Parameters.AddWithValue("@IsActive", user.IsActive ? 1 : 0);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Delete user (soft delete)
        /// </summary>
        public bool Delete(int userId)
        {
            string query = "UPDATE Users SET IsActive = 0 WHERE UserId = @UserId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Validate user login
        /// </summary>
        public User ValidateLogin(string username, string password)
        {
            string query = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password AND IsActive = 1";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToUser(reader);
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Map SqliteDataReader to User object
        /// </summary>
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
    }
}
