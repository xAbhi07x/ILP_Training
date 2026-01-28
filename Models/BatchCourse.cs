using System;

namespace TrainingManagementSystem.Models
{
    public class BatchCourse
    {
        public int BatchCourseId { get; set; }
        public int BatchId { get; set; }
        public string BatchName { get; set; } // For display purposes
        public int CourseId { get; set; }
        public string CourseName { get; set; } // For display purposes
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public override string ToString()
        {
            return $"{CourseName} in {BatchName} ({StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd})";
        }
    }
}
