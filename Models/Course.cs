using System;

namespace TrainingManagementSystem.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseDescription { get; set; }
        public int DurationInHours { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public Course()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{CourseId}. {CourseName} ({DurationInHours}h) - {CourseDescription}";
        }
    }
}
