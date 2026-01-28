-- Step 3: Insert Sample Data
-- Run this script after creating tables

USE TrainingManagementSystemDB;
GO

-- ==========================================
-- Insert Default Admin
-- ==========================================
INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES ('admin', 'admin123', 'System Administrator', 'admin@tcs.com', '1234567890', 'Admin');

-- ==========================================
-- Insert Sample Trainer
-- ==========================================
INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES ('trainer1', 'trainer123', 'John Trainer', 'john.trainer@tcs.com', '9876543210', 'Trainer');

-- ==========================================
-- Insert Sample Trainees
-- ==========================================
INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role) 
VALUES 
('trainee1', 'trainee123', 'Raj Kumar', 'raj@tcs.com', '1111111111', 'Trainee'),
('trainee2', 'trainee123', 'Priya Singh', 'priya@tcs.com', '2222222222', 'Trainee'),
('trainee3', 'trainee123', 'Amit Sharma', 'amit@tcs.com', '3333333333', 'Trainee'),
('trainee4', 'trainee123', 'Sneha Patel', 'sneha@tcs.com', '4444444444', 'Trainee'),
('trainee5', 'trainee123', 'Vikram Reddy', 'vikram@tcs.com', '5555555555', 'Trainee');

-- ==========================================
-- Insert Sample Courses
-- ==========================================
INSERT INTO Courses (CourseName, CourseDescription, DurationInHours) 
VALUES 
('C# Programming', 'Fundamentals of C# and .NET Framework', 40),
('SQL Database', 'SQL Server and Database Management', 30),
('Web Development', 'HTML, CSS, JavaScript and ASP.NET', 50),
('Object-Oriented Programming', 'OOP Concepts and Design Patterns', 25);

-- ==========================================
-- Insert Sample Batch
-- ==========================================
INSERT INTO Batches (BatchName, StartDate, EndDate, TrainerId) 
VALUES ('Jan2025-Batch', '2025-01-15', '2025-04-15', 2);

-- ==========================================
-- Assign Courses to Batch
-- ==========================================
INSERT INTO BatchCourses (BatchId, CourseId, StartDate, EndDate) 
VALUES 
(1, 1, '2025-01-15', '2025-02-15'),
(1, 2, '2025-02-16', '2025-03-15'),
(1, 3, '2025-03-16', '2025-04-15');

-- ==========================================
-- Enroll Trainees to Batch
-- ==========================================
INSERT INTO BatchTrainees (BatchId, TraineeId, EnrollmentDate) 
VALUES 
(1, 3, '2025-01-15'),
(1, 4, '2025-01-15'),
(1, 5, '2025-01-15'),
(1, 6, '2025-01-15'),
(1, 7, '2025-01-15');

-- ==========================================
-- Insert Sample Attendance (Last 5 days)
-- ==========================================
DECLARE @StartDate DATE = DATEADD(DAY, -4, GETDATE());
DECLARE @Counter INT = 0;

WHILE @Counter < 5
BEGIN
    INSERT INTO Attendance (BatchId, TraineeId, AttendanceDate, Status, MarkedBy)
    VALUES 
    (1, 3, DATEADD(DAY, @Counter, @StartDate), 'Present', 2),
    (1, 4, DATEADD(DAY, @Counter, @StartDate), 'Present', 2),
    (1, 5, DATEADD(DAY, @Counter, @StartDate), 'Absent', 2),
    (1, 6, DATEADD(DAY, @Counter, @StartDate), 'Present', 2),
    (1, 7, DATEADD(DAY, @Counter, @StartDate), 'Late', 2);
    
    SET @Counter = @Counter + 1;
END

-- ==========================================
-- Insert Sample Tests
-- ==========================================
INSERT INTO Tests (TestName, CourseId, BatchId, TestDate, MaxMarks, PassingMarks, Duration, CreatedBy)
VALUES 
('C# Basics Quiz', 1, 1, '2025-01-30', 50, 25, 60, 2),
('SQL Fundamentals Test', 2, 1, '2025-03-01', 100, 50, 90, 2);

-- ==========================================
-- Insert Sample Test Results
-- ==========================================
INSERT INTO TestResults (TestId, TraineeId, MarksObtained, Status, EvaluatedBy)
VALUES 
(1, 3, 42.5, 'Pass', 2),
(1, 4, 38.0, 'Pass', 2),
(1, 5, 20.0, 'Fail', 2),
(1, 6, 45.0, 'Pass', 2),
(1, 7, 35.5, 'Pass', 2);

GO

SELECT 'Sample data inserted successfully!' AS Message;
GO
