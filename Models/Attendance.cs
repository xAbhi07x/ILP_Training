using System;

namespace TrainingManagementSystem.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int BatchId { get; set; }
        public int TraineeId { get; set; }
        public string TraineeName { get; set; } // For display purposes
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; } // Present, Absent, Late
        public int MarkedBy { get; set; }
        public string MarkedByName { get; set; } // For display purposes
        public DateTime MarkedDate { get; set; }

        public Attendance()
        {
            AttendanceDate = DateTime.Today;
            MarkedDate = DateTime.Now;
            Status = "Present";
        }

        public override string ToString()
        {
            return $"{TraineeName} - {AttendanceDate:yyyy-MM-dd} - {Status}";
        }
    }
}
