using System;

namespace TrainingManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; } // Admin, Trainer, Trainee
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public User()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{UserId}. {FullName} ({Role}) - {Username}";
        }
    }
}
