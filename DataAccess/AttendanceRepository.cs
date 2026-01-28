using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.DataAccess
{
    public class AttendanceRepository
    {
        /// <summary>
        /// Mark attendance for a trainee
        /// </summary>
        public int Add(Attendance attendance)
        {
            string query = @"INSERT OR REPLACE INTO Attendance (BatchId, TraineeId, AttendanceDate, Status, MarkedBy) 
                            VALUES (@BatchId, @TraineeId, @AttendanceDate, @Status, @MarkedBy);
                            SELECT last_insert_rowid();";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", attendance.BatchId);
                    command.Parameters.AddWithValue("@TraineeId", attendance.TraineeId);
                    command.Parameters.AddWithValue("@AttendanceDate", attendance.AttendanceDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@Status", attendance.Status);
                    command.Parameters.AddWithValue("@MarkedBy", attendance.MarkedBy);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Get attendance for a batch on a specific date
        /// </summary>
        public List<Attendance> GetByBatchAndDate(int batchId, DateTime date)
        {
            string query = @"SELECT a.*, u.FullName as TraineeName, t.FullName as MarkedByName
                            FROM Attendance a
                            INNER JOIN Users u ON a.TraineeId = u.UserId
                            INNER JOIN Users t ON a.MarkedBy = t.UserId
                            WHERE a.BatchId = @BatchId AND a.AttendanceDate = @AttendanceDate
                            ORDER BY u.FullName";
            var attendanceList = new List<Attendance>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    command.Parameters.AddWithValue("@AttendanceDate", date.ToString("yyyy-MM-dd"));
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attendanceList.Add(MapToAttendance(reader));
                        }
                    }
                }
            }
            return attendanceList;
        }

        /// <summary>
        /// Get attendance for a trainee
        /// </summary>
        public List<Attendance> GetByTrainee(int traineeId)
        {
            string query = @"SELECT a.*, u.FullName as TraineeName, t.FullName as MarkedByName
                            FROM Attendance a
                            INNER JOIN Users u ON a.TraineeId = u.UserId
                            INNER JOIN Users t ON a.MarkedBy = t.UserId
                            WHERE a.TraineeId = @TraineeId
                            ORDER BY a.AttendanceDate DESC";
            var attendanceList = new List<Attendance>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TraineeId", traineeId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attendanceList.Add(MapToAttendance(reader));
                        }
                    }
                }
            }
            return attendanceList;
        }

        /// <summary>
        /// Get attendance percentage for a trainee in a batch
        /// </summary>
        public decimal GetAttendancePercentage(int traineeId, int batchId)
        {
            string query = @"SELECT 
                                COUNT(*) as TotalDays,
                                SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) as PresentDays
                            FROM Attendance 
                            WHERE TraineeId = @TraineeId AND BatchId = @BatchId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TraineeId", traineeId);
                    command.Parameters.AddWithValue("@BatchId", batchId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int totalDays = reader.GetInt32(0);
                            int presentDays = reader.GetInt32(1);
                            if (totalDays == 0) return 0;
                            return (decimal)presentDays / totalDays * 100;
                        }
                    }
                }
            }
            return 0;
        }

        /// <summary>
        /// Update attendance status
        /// </summary>
        public bool Update(Attendance attendance)
        {
            string query = @"UPDATE Attendance 
                            SET Status = @Status, MarkedBy = @MarkedBy, MarkedDate = @MarkedDate
                            WHERE AttendanceId = @AttendanceId";

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AttendanceId", attendance.AttendanceId);
                    command.Parameters.AddWithValue("@Status", attendance.Status);
                    command.Parameters.AddWithValue("@MarkedBy", attendance.MarkedBy);
                    command.Parameters.AddWithValue("@MarkedDate", attendance.MarkedDate.ToString("yyyy-MM-dd HH:mm:ss"));

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private Attendance MapToAttendance(SqliteDataReader reader)
        {
            return new Attendance
            {
                AttendanceId = reader.GetInt32(reader.GetOrdinal("AttendanceId")),
                BatchId = reader.GetInt32(reader.GetOrdinal("BatchId")),
                TraineeId = reader.GetInt32(reader.GetOrdinal("TraineeId")),
                TraineeName = reader.GetString(reader.GetOrdinal("TraineeName")),
                AttendanceDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("AttendanceDate"))),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                MarkedBy = reader.GetInt32(reader.GetOrdinal("MarkedBy")),
                MarkedByName = reader.GetString(reader.GetOrdinal("MarkedByName")),
                MarkedDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("MarkedDate")))
            };
        }
    }
}
