using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace TrainingManagementSystem.DataAccess
{
    public class DatabaseHelper
    {
        private static string _connectionString;
        private static readonly string DatabaseFileName = "TrainingManagement.db";
        
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);
                    _connectionString = $"Data Source={dbPath}";
                }
                return _connectionString;
            }
        }

        /// <summary>
        /// Initialize database and create tables if they don't exist
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    
                    // Read and execute the SQL script
                    string sqlScript = GetInitializationScript();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sqlScript;
                        command.ExecuteNonQuery();
                    }
                    
                    Console.WriteLine("Database initialized successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing database: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get a new SQLite connection
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        /// <summary>
        /// Test database connection
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return connection.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get the SQL initialization script
        /// </summary>
        private static string GetInitializationScript()
        {
            return @"
-- ==========================================
-- 1. Users Table
-- ==========================================
CREATE TABLE IF NOT EXISTS Users (
    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL,
    PhoneNumber TEXT,
    Role TEXT NOT NULL CHECK (Role IN ('Admin', 'Trainer', 'Trainee')),
    IsActive INTEGER DEFAULT 1,
    CreatedDate TEXT DEFAULT (datetime('now'))
);

-- ==========================================
-- 2. Batches Table
-- ==========================================
CREATE TABLE IF NOT EXISTS Batches (
    BatchId INTEGER PRIMARY KEY AUTOINCREMENT,
    BatchName TEXT NOT NULL UNIQUE,
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    TrainerId INTEGER,
    IsActive INTEGER DEFAULT 1,
    CreatedDate TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (TrainerId) REFERENCES Users(UserId)
);

-- ==========================================
-- 3. Courses Table
-- ==========================================
CREATE TABLE IF NOT EXISTS Courses (
    CourseId INTEGER PRIMARY KEY AUTOINCREMENT,
    CourseName TEXT NOT NULL UNIQUE,
    CourseDescription TEXT,
    DurationInHours INTEGER,
    IsActive INTEGER DEFAULT 1,
    CreatedDate TEXT DEFAULT (datetime('now'))
);

-- ==========================================
-- 4. BatchCourses Table
-- ==========================================
CREATE TABLE IF NOT EXISTS BatchCourses (
    BatchCourseId INTEGER PRIMARY KEY AUTOINCREMENT,
    BatchId INTEGER NOT NULL,
    CourseId INTEGER NOT NULL,
    StartDate TEXT,
    EndDate TEXT,
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    UNIQUE(BatchId, CourseId)
);

-- ==========================================
-- 5. BatchTrainees Table
-- ==========================================
CREATE TABLE IF NOT EXISTS BatchTrainees (
    BatchTraineeId INTEGER PRIMARY KEY AUTOINCREMENT,
    BatchId INTEGER NOT NULL,
    TraineeId INTEGER NOT NULL,
    EnrollmentDate TEXT DEFAULT (date('now')),
    Status TEXT DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive', 'Completed')),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (TraineeId) REFERENCES Users(UserId),
    UNIQUE(BatchId, TraineeId)
);

-- ==========================================
-- 6. Attendance Table
-- ==========================================
CREATE TABLE IF NOT EXISTS Attendance (
    AttendanceId INTEGER PRIMARY KEY AUTOINCREMENT,
    BatchId INTEGER NOT NULL,
    TraineeId INTEGER NOT NULL,
    AttendanceDate TEXT NOT NULL,
    Status TEXT NOT NULL CHECK (Status IN ('Present', 'Absent', 'Late')),
    MarkedBy INTEGER NOT NULL,
    MarkedDate TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (TraineeId) REFERENCES Users(UserId),
    FOREIGN KEY (MarkedBy) REFERENCES Users(UserId),
    UNIQUE(BatchId, TraineeId, AttendanceDate)
);

-- ==========================================
-- 7. Tests Table
-- ==========================================
CREATE TABLE IF NOT EXISTS Tests (
    TestId INTEGER PRIMARY KEY AUTOINCREMENT,
    TestName TEXT NOT NULL,
    CourseId INTEGER NOT NULL,
    BatchId INTEGER NOT NULL,
    TestDate TEXT NOT NULL,
    MaxMarks INTEGER NOT NULL,
    PassingMarks INTEGER NOT NULL,
    Duration INTEGER,
    CreatedBy INTEGER NOT NULL,
    CreatedDate TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- ==========================================
-- 8. TestResults Table
-- ==========================================
CREATE TABLE IF NOT EXISTS TestResults (
    ResultId INTEGER PRIMARY KEY AUTOINCREMENT,
    TestId INTEGER NOT NULL,
    TraineeId INTEGER NOT NULL,
    MarksObtained REAL NOT NULL,
    Status TEXT CHECK (Status IN ('Pass', 'Fail', 'Absent')),
    Remarks TEXT,
    EvaluatedBy INTEGER NOT NULL,
    EvaluatedDate TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (TestId) REFERENCES Tests(TestId),
    FOREIGN KEY (TraineeId) REFERENCES Users(UserId),
    FOREIGN KEY (EvaluatedBy) REFERENCES Users(UserId),
    UNIQUE(TestId, TraineeId)
);

-- ==========================================
-- Default Admin User
-- ==========================================
INSERT OR IGNORE INTO Users (UserId, Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES (1, 'admin', 'admin123', 'System Administrator', 'admin@tcs.com', '1234567890', 'Admin');

INSERT OR IGNORE INTO Users (UserId, Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES (2, 'trainer1', 'trainer123', 'John Trainer', 'john.trainer@tcs.com', '9876543210', 'Trainer');

INSERT OR IGNORE INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES 
('trainee1', 'trainee123', 'Raj Kumar', 'raj@tcs.com', '1111111111', 'Trainee'),
('trainee2', 'trainee123', 'Priya Singh', 'priya@tcs.com', '2222222222', 'Trainee'),
('trainee3', 'trainee123', 'Amit Sharma', 'amit@tcs.com', '3333333333', 'Trainee');
";
        }
    }
}
