using System;

namespace TrainingManagementSystem.Models
{
    public class Test
    {
        public int TestId { get; set; }
        public string TestName { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; } // For display purposes
        public int BatchId { get; set; }
        public string BatchName { get; set; } // For display purposes
        public DateTime TestDate { get; set; }
        public int MaxMarks { get; set; }
        public int PassingMarks { get; set; }
        public int Duration { get; set; } // Duration in minutes
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public Test()
        {
            TestDate = DateTime.Today;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{TestId}. {TestName} ({CourseName}) - Max: {MaxMarks}, Pass: {PassingMarks}";
        }
    }
}
