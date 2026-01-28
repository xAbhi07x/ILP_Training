using System;

namespace TrainingManagementSystem.Models
{
    public class BatchTrainee
    {
        public int BatchTraineeId { get; set; }
        public int BatchId { get; set; }
        public string BatchName { get; set; } // For display purposes
        public int TraineeId { get; set; }
        public string TraineeName { get; set; } // For display purposes
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } // Active, Inactive, Completed

        public BatchTrainee()
        {
            EnrollmentDate = DateTime.Today;
            Status = "Active";
        }

        public override string ToString()
        {
            return $"{TraineeName} enrolled in {BatchName} ({Status})";
        }
    }
}
