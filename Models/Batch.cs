using System;

namespace TrainingManagementSystem.Models
{
    public class Batch
    {
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? TrainerId { get; set; }
        public string TrainerName { get; set; } // For display purposes
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public Batch()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{BatchId}. {BatchName} ({StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd})";
        }
    }
}
