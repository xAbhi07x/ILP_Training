using System;
using System.Collections.Generic;
using System.Linq;
using TrainingManagementSystem.DataAccess;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.BusinessLogic
{
    public class AdminService
    {
        private readonly UserRepository _userRepository;
        private readonly BatchRepository _batchRepository;
        private readonly CourseRepository _courseRepository;

        public AdminService()
        {
            _userRepository = new UserRepository();
            _batchRepository = new BatchRepository();
            _courseRepository = new CourseRepository();
        }

        // ========== User Management ==========

        public bool AddUser(string username, string password, string fullName, string email, string phone, string role)
        {
            try
            {
                var user = new User
                {
                    Username = username,
                    Password = password,
                    FullName = fullName,
                    Email = email,
                    PhoneNumber = phone,
                    Role = role
                };

                int userId = _userRepository.Add(user);
                if (userId > 0)
                {
                    Console.WriteLine($"✓ {role} '{fullName}' added successfully! (ID: {userId})");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error adding user: {ex.Message}");
            }
            return false;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAll();
        }

        public List<User> GetUsersByRole(string role)
        {
            return _userRepository.GetByRole(role);
        }

        public bool UpdateUser(User user)
        {
            try
            {
                if (_userRepository.Update(user))
                {
                    Console.WriteLine($"✓ User '{user.FullName}' updated successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error updating user: {ex.Message}");
            }
            return false;
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                if (_userRepository.Delete(userId))
                {
                    Console.WriteLine($"✓ User deleted successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error deleting user: {ex.Message}");
            }
            return false;
        }

        // ========== Batch Management ==========

        public bool CreateBatch(string batchName, DateTime startDate, DateTime endDate, int? trainerId)
        {
            try
            {
                var batch = new Batch
                {
                    BatchName = batchName,
                    StartDate = startDate,
                    EndDate = endDate,
                    TrainerId = trainerId
                };

                int batchId = _batchRepository.Add(batch);
                if (batchId > 0)
                {
                    Console.WriteLine($"✓ Batch '{batchName}' created successfully! (ID: {batchId})");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error creating batch: {ex.Message}");
            }
            return false;
        }

        public List<Batch> GetAllBatches()
        {
            return _batchRepository.GetAll();
        }

        public Batch GetBatchById(int batchId)
        {
            return _batchRepository.GetById(batchId);
        }

        public bool UpdateBatch(Batch batch)
        {
            try
            {
                if (_batchRepository.Update(batch))
                {
                    Console.WriteLine($"✓ Batch '{batch.BatchName}' updated successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error updating batch: {ex.Message}");
            }
            return false;
        }

        public bool DeleteBatch(int batchId)
        {
            try
            {
                if (_batchRepository.Delete(batchId))
                {
                    Console.WriteLine($"✓ Batch deleted successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error deleting batch: {ex.Message}");
            }
            return false;
        }

        public bool AssignTrainerToBatch(int batchId, int trainerId)
        {
            try
            {
                var batch = _batchRepository.GetById(batchId);
                if (batch == null)
                {
                    Console.WriteLine("Batch not found!");
                    return false;
                }

                batch.TrainerId = trainerId;
                if (_batchRepository.Update(batch))
                {
                    Console.WriteLine($"✓ Trainer assigned to batch successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error assigning trainer: {ex.Message}");
            }
            return false;
        }

        // ========== Course Management ==========

        public bool AddCourse(string courseName, string description, int durationHours)
        {
            try
            {
                var course = new Course
                {
                    CourseName = courseName,
                    CourseDescription = description,
                    DurationInHours = durationHours
                };

                int courseId = _courseRepository.Add(course);
                if (courseId > 0)
                {
                    Console.WriteLine($"✓ Course '{courseName}' added successfully! (ID: {courseId})");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error adding course: {ex.Message}");
            }
            return false;
        }

        public List<Course> GetAllCourses()
        {
            return _courseRepository.GetAll();
        }

        public bool UpdateCourse(Course course)
        {
            try
            {
                if (_courseRepository.Update(course))
                {
                    Console.WriteLine($"✓ Course '{course.CourseName}' updated successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error updating course: {ex.Message}");
            }
            return false;
        }

        public bool DeleteCourse(int courseId)
        {
            try
            {
                if (_courseRepository.Delete(courseId))
                {
                    Console.WriteLine($"✓ Course deleted successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error deleting course: {ex.Message}");
            }
            return false;
        }

        // ========== Batch-Course Assignment ==========

        public bool AssignCourseToBatch(int batchId, int courseId, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                if (_batchRepository.AssignCourse(batchId, courseId, startDate, endDate))
                {
                    Console.WriteLine($"✓ Course assigned to batch successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error assigning course: {ex.Message}");
            }
            return false;
        }

        // ========== Batch-Trainee Enrollment ==========

        public bool EnrollTraineeToBatch(int batchId, int traineeId)
        {
            try
            {
                if (_batchRepository.EnrollTrainee(batchId, traineeId))
                {
                    Console.WriteLine($"✓ Trainee enrolled to batch successfully!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Trainee is already enrolled in this batch.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error enrolling trainee: {ex.Message}");
            }
            return false;
        }

        public List<User> GetTraineesInBatch(int batchId)
        {
            return _batchRepository.GetTraineesByBatch(batchId);
        }

        // ========== Reports ==========

        public void ViewAllUsersReport()
        {
            var users = _userRepository.GetAll();
            
            Console.WriteLine("\n========================================");
            Console.WriteLine("         ALL USERS REPORT");
            Console.WriteLine("========================================");
            Console.WriteLine($"Total Users: {users.Count}\n");

            var admins = users.Where(u => u.Role == "Admin").ToList();
            var trainers = users.Where(u => u.Role == "Trainer").ToList();
            var trainees = users.Where(u => u.Role == "Trainee").ToList();

            Console.WriteLine($"Admins: {admins.Count} | Trainers: {trainers.Count} | Trainees: {trainees.Count}\n");

            foreach (var user in users)
            {
                Console.WriteLine($"[{user.Role}] {user.FullName} ({user.Username}) - {user.Email}");
            }
            Console.WriteLine("========================================\n");
        }

        public void ViewAllBatchesReport()
        {
            var batches = _batchRepository.GetAll();
            
            Console.WriteLine("\n========================================");
            Console.WriteLine("         ALL BATCHES REPORT");
            Console.WriteLine("========================================");
            Console.WriteLine($"Total Batches: {batches.Count}\n");

            foreach (var batch in batches)
            {
                var trainees = _batchRepository.GetTraineesByBatch(batch.BatchId);
                Console.WriteLine($"Batch: {batch.BatchName}");
                Console.WriteLine($"  Trainer: {batch.TrainerName ?? "Not Assigned"}");
                Console.WriteLine($"  Duration: {batch.StartDate:yyyy-MM-dd} to {batch.EndDate:yyyy-MM-dd}");
                Console.WriteLine($"  Trainees: {trainees.Count}");
                Console.WriteLine();
            }
            Console.WriteLine("========================================\n");
        }
    }
}
