using System;
using TrainingManagementSystem.DataAccess;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.BusinessLogic
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService()
        {
            _userRepository = new UserRepository();
        }

        /// <summary>
        /// Authenticate user login
        /// </summary>
        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = _userRepository.ValidateLogin(username, password);
            
            if (user != null)
            {
                Console.WriteLine($"\nWelcome, {user.FullName}!");
                Console.WriteLine($"Role: {user.Role}");
            }

            return user;
        }

        /// <summary>
        /// Register new user (Admin only)
        /// </summary>
        public bool RegisterUser(User user)
        {
            try
            {
                // Check if username already exists
                var existingUser = _userRepository.GetByUsername(user.Username);
                if (existingUser != null)
                {
                    Console.WriteLine("Username already exists!");
                    return false;
                }

                int userId = _userRepository.Add(user);
                if (userId > 0)
                {
                    Console.WriteLine($"User '{user.Username}' registered successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error registering user: {ex.Message}");
            }

            return false;
        }

        /// <summary>
        /// Change password
        /// </summary>
        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            try
            {
                var user = _userRepository.GetById(userId);
                if (user == null)
                {
                    Console.WriteLine("User not found!");
                    return false;
                }

                if (user.Password != oldPassword)
                {
                    Console.WriteLine("Old password is incorrect!");
                    return false;
                }

                user.Password = newPassword;
                if (_userRepository.Update(user))
                {
                    Console.WriteLine("Password changed successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error changing password: {ex.Message}");
            }

            return false;
        }

        /// <summary>
        /// Validate role access
        /// </summary>
        public bool HasRole(User user, string requiredRole)
        {
            return user != null && user.Role.Equals(requiredRole, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Check if user is Admin
        /// </summary>
        public bool IsAdmin(User user)
        {
            return HasRole(user, "Admin");
        }

        /// <summary>
        /// Check if user is Trainer
        /// </summary>
        public bool IsTrainer(User user)
        {
            return HasRole(user, "Trainer");
        }

        /// <summary>
        /// Check if user is Trainee
        /// </summary>
        public bool IsTrainee(User user)
        {
            return HasRole(user, "Trainee");
        }
    }
}
