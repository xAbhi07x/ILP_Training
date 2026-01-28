-- Training Management System - SQLite Database Initialization
-- This script creates all tables and inserts sample data

-- ==========================================
-- 1. Users Table (Admin, Trainer, Trainee)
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
-- 4. BatchCourses Table (Many-to-Many)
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
-- 5. BatchTrainees Table (Many-to-Many)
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
-- Sample Data for Testing
-- ==========================================

-- Insert Default Admin (Username: admin, Password: admin123)
INSERT OR IGNORE INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES ('admin', 'admin123', 'System Administrator', 'admin@tcs.com', '1234567890', 'Admin');

-- Insert Sample Trainer (Username: trainer1, Password: trainer123)
INSERT OR IGNORE INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES ('trainer1', 'trainer123', 'John Trainer', 'john.trainer@tcs.com', '9876543210', 'Trainer');

-- Insert Sample Trainees
INSERT OR IGNORE INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES 
('trainee1', 'trainee123', 'Raj Kumar', 'raj@tcs.com', '1111111111', 'Trainee'),
('trainee2', 'trainee123', 'Priya Singh', 'priya@tcs.com', '2222222222', 'Trainee'),
('trainee3', 'trainee123', 'Amit Sharma', 'amit@tcs.com', '3333333333', 'Trainee'),
('trainee4', 'trainee123', 'Sneha Patel', 'sneha@tcs.com', '4444444444', 'Trainee'),
('trainee5', 'trainee123', 'Vikram Reddy', 'vikram@tcs.com', '5555555555', 'Trainee');

-- Insert Sample Courses
INSERT OR IGNORE INTO Courses (CourseName, CourseDescription, DurationInHours) 
VALUES 
('C# Programming', 'Fundamentals of C# and .NET Framework', 40),
('SQL Database', 'SQL Server and Database Management', 30),
('Web Development', 'HTML, CSS, JavaScript and ASP.NET', 50),
('Object-Oriented Programming', 'OOP Concepts and Design Patterns', 25);

-- Insert Sample Batch
INSERT OR IGNORE INTO Batches (BatchName, StartDate, EndDate, TrainerId) 
VALUES ('Jan2025-Batch', '2025-01-15', '2025-04-15', 2);

-- Assign Courses to Batch
INSERT OR IGNORE INTO BatchCourses (BatchId, CourseId, StartDate, EndDate) 
VALUES 
(1, 1, '2025-01-15', '2025-02-15'),
(1, 2, '2025-02-16', '2025-03-15'),
(1, 3, '2025-03-16', '2025-04-15');

-- Enroll Trainees to Batch
INSERT OR IGNORE INTO BatchTrainees (BatchId, TraineeId, EnrollmentDate) 
VALUES 
(1, 3, '2025-01-15'),
(1, 4, '2025-01-15'),
(1, 5, '2025-01-15'),
(1, 6, '2025-01-15'),
(1, 7, '2025-01-15');

-- Insert Sample Attendance (Last 5 days)
INSERT OR IGNORE INTO Attendance (BatchId, TraineeId, AttendanceDate, Status, MarkedBy)
VALUES 
-- Day 1
(1, 3, date('now', '-4 days'), 'Present', 2),
(1, 4, date('now', '-4 days'), 'Present', 2),
(1, 5, date('now', '-4 days'), 'Absent', 2),
(1, 6, date('now', '-4 days'), 'Present', 2),
(1, 7, date('now', '-4 days'), 'Late', 2),
-- Day 2
(1, 3, date('now', '-3 days'), 'Present', 2),
(1, 4, date('now', '-3 days'), 'Present', 2),
(1, 5, date('now', '-3 days'), 'Present', 2),
(1, 6, date('now', '-3 days'), 'Present', 2),
(1, 7, date('now', '-3 days'), 'Late', 2),
-- Day 3
(1, 3, date('now', '-2 days'), 'Present', 2),
(1, 4, date('now', '-2 days'), 'Absent', 2),
(1, 5, date('now', '-2 days'), 'Present', 2),
(1, 6, date('now', '-2 days'), 'Present', 2),
(1, 7, date('now', '-2 days'), 'Present', 2),
-- Day 4
(1, 3, date('now', '-1 days'), 'Present', 2),
(1, 4, date('now', '-1 days'), 'Present', 2),
(1, 5, date('now', '-1 days'), 'Absent', 2),
(1, 6, date('now', '-1 days'), 'Present', 2),
(1, 7, date('now', '-1 days'), 'Present', 2),
-- Day 5
(1, 3, date('now'), 'Present', 2),
(1, 4, date('now'), 'Present', 2),
(1, 5, date('now'), 'Absent', 2),
(1, 6, date('now'), 'Present', 2),
(1, 7, date('now'), 'Late', 2);

-- Insert Sample Tests
INSERT OR IGNORE INTO Tests (TestName, CourseId, BatchId, TestDate, MaxMarks, PassingMarks, Duration, CreatedBy)
VALUES 
('C# Basics Quiz', 1, 1, '2025-01-30', 50, 25, 60, 2),
('SQL Fundamentals Test', 2, 1, '2025-03-01', 100, 50, 90, 2);

-- Insert Sample Test Results
INSERT OR IGNORE INTO TestResults (TestId, TraineeId, MarksObtained, Status, EvaluatedBy)
VALUES 
(1, 3, 42.5, 'Pass', 2),
(1, 4, 38.0, 'Pass', 2),
(1, 5, 20.0, 'Fail', 2),
(1, 6, 45.0, 'Pass', 2),
(1, 7, 35.5, 'Pass', 2);
