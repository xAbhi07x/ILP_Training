-- Training Management System Database Schema
-- SQLite Database

-- ==========================================
-- 1. Users Table (Admin, Trainer, Trainee)
-- ==========================================
CREATE TABLE Users (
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
CREATE TABLE Batches (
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
CREATE TABLE Courses (
    CourseId INTEGER PRIMARY KEY AUTOINCREMENT,
    CourseName TEXT NOT NULL UNIQUE,
    CourseDescription TEXT,
    DurationInHours INTEGER,
    IsActive INTEGER DEFAULT 1,
    CreatedDate TEXT DEFAULT (datetime('now'))
);

-- ==========================================
-- 4. BatchCourses Table (Many-to-Many)
-- ==========================================
CREATE TABLE BatchCourses (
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
-- 5. BatchTrainees Table (Many-to-Many)
-- ==========================================
CREATE TABLE BatchTrainees (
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
CREATE TABLE Attendance (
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
CREATE TABLE Tests (
    TestId INTEGER PRIMARY KEY AUTOINCREMENT,
    TestName TEXT NOT NULL,
    CourseId INTEGER NOT NULL,
    BatchId INTEGER NOT NULL,
    TestDate TEXT NOT NULL,
    MaxMarks INTEGER NOT NULL,
    PassingMarks INTEGER NOT NULL,
    Duration INTEGER, -- Duration in minutes
    CreatedBy INTEGER NOT NULL,
    CreatedDate TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- ==========================================
-- 8. TestResults Table
-- ==========================================
CREATE TABLE TestResults (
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
-- Sample Data for Testing
-- ==========================================

-- Insert Default Admin (Username: admin, Password: admin123)
INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES ('admin', 'admin123', 'System Administrator', 'admin@tcs.com', '1234567890', 'Admin');

-- Insert Sample Trainer (Username: trainer1, Password: trainer123)
INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES ('trainer1', 'trainer123', 'John Trainer', 'john.trainer@tcs.com', '9876543210', 'Trainer');

-- Insert Sample Trainees
INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES 
('trainee1', 'trainee123', 'Raj Kumar', 'raj@tcs.com', '1111111111', 'Trainee'),
('trainee2', 'trainee123', 'Priya Singh', 'priya@tcs.com', '2222222222', 'Trainee'),
('trainee3', 'trainee123', 'Amit Sharma', 'amit@tcs.com', '3333333333', 'Trainee');

-- Insert Sample Courses
INSERT INTO Courses (CourseName, CourseDescription, DurationInHours) 
VALUES 
('C# Programming', 'Fundamentals of C# and .NET Framework', 40),
('SQL Database', 'SQL Server and Database Management', 30),
('Web Development', 'HTML, CSS, JavaScript and ASP.NET', 50);

-- Insert Sample Batch
INSERT INTO Batches (BatchName, StartDate, EndDate, TrainerId) 
VALUES ('Jan2025-Batch', '2025-01-15', '2025-04-15', 2);

-- Assign Courses to Batch
INSERT INTO BatchCourses (BatchId, CourseId, StartDate, EndDate) 
VALUES 
(1, 1, '2025-01-15', '2025-02-15'),
(1, 2, '2025-02-16', '2025-03-15'),
(1, 3, '2025-03-16', '2025-04-15');

-- Enroll Trainees to Batch
INSERT INTO BatchTrainees (BatchId, TraineeId, EnrollmentDate) 
VALUES 
(1, 3, '2025-01-15'),
(1, 4, '2025-01-15'),
(1, 5, '2025-01-15');

-- ==========================================
-- Useful Queries for Reports
-- ==========================================

-- Query 1: Get Trainee Attendance Percentage
-- SELECT 
--     u.FullName,
--     COUNT(CASE WHEN a.Status = 'Present' THEN 1 END) * 100.0 / COUNT(*) AS AttendancePercentage
-- FROM Users u
-- INNER JOIN Attendance a ON u.UserId = a.TraineeId
-- WHERE u.Role = 'Trainee'
-- GROUP BY u.FullName;

-- Query 2: Get Trainee Average Marks
-- SELECT 
--     u.FullName,
--     AVG(tr.MarksObtained) AS AverageMarks
-- FROM Users u
-- INNER JOIN TestResults tr ON u.UserId = tr.TraineeId
-- WHERE u.Role = 'Trainee'
-- GROUP BY u.FullName;

-- Query 3: Get Batch-wise Performance
-- SELECT 
--     b.BatchName,
--     AVG(tr.MarksObtained) AS BatchAverage
-- FROM Batches b
-- INNER JOIN Tests t ON b.BatchId = t.BatchId
-- INNER JOIN TestResults tr ON t.TestId = tr.TestId
-- GROUP BY b.BatchName;
