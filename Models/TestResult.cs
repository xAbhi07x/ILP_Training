using System;

namespace TrainingManagementSystem.Models
{
    public class TestResult
    {
        public int ResultId { get; set; }
        public int TestId { get; set; }
        public string TestName { get; set; } // For display purposes
        public int TraineeId { get; set; }
        public string TraineeName { get; set; } // For display purposes
        public decimal MarksObtained { get; set; }
        public string Status { get; set; } // Pass, Fail, Absent
        public string Remarks { get; set; }
        public int EvaluatedBy { get; set; }
        public DateTime EvaluatedDate { get; set; }

        public TestResult()
        {
            EvaluatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{TraineeName} - {TestName}: {MarksObtained} marks ({Status})";
        }
    }
}
