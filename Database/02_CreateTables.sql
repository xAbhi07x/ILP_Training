-- Step 2: Create All Tables
-- Run this script after creating the database

USE TrainingManagementSystemDB;
GO

-- ==========================================
-- 1. Users Table (Admin, Trainer, Trainee)
-- ==========================================
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(15),
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Trainer', 'Trainee')),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- ==========================================
-- 2. Batches Table
-- ==========================================
CREATE TABLE Batches (
    BatchId INT PRIMARY KEY IDENTITY(1,1),
    BatchName VARCHAR(100) NOT NULL UNIQUE,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    TrainerId INT,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (TrainerId) REFERENCES Users(UserId)
);

-- ==========================================
-- 3. Courses Table
-- ==========================================
CREATE TABLE Courses (
    CourseId INT PRIMARY KEY IDENTITY(1,1),
    CourseName VARCHAR(100) NOT NULL UNIQUE,
    CourseDescription VARCHAR(500),
    DurationInHours INT,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- ==========================================
-- 4. BatchCourses Table (Many-to-Many)
-- ==========================================
CREATE TABLE BatchCourses (
    BatchCourseId INT PRIMARY KEY IDENTITY(1,1),
    BatchId INT NOT NULL,
    CourseId INT NOT NULL,
    StartDate DATE,
    EndDate DATE,
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    UNIQUE(BatchId, CourseId)
);

-- ==========================================
-- 5. BatchTrainees Table (Many-to-Many)
-- ==========================================
CREATE TABLE BatchTrainees (
    BatchTraineeId INT PRIMARY KEY IDENTITY(1,1),
    BatchId INT NOT NULL,
    TraineeId INT NOT NULL,
    EnrollmentDate DATE DEFAULT GETDATE(),
    Status VARCHAR(20) DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive', 'Completed')),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (TraineeId) REFERENCES Users(UserId),
    UNIQUE(BatchId, TraineeId)
);

-- ==========================================
-- 6. Attendance Table
-- ==========================================
CREATE TABLE Attendance (
    AttendanceId INT PRIMARY KEY IDENTITY(1,1),
    BatchId INT NOT NULL,
    TraineeId INT NOT NULL,
    AttendanceDate DATE NOT NULL,
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Present', 'Absent', 'Late')),
    MarkedBy INT NOT NULL,
    MarkedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (TraineeId) REFERENCES Users(UserId),
    FOREIGN KEY (MarkedBy) REFERENCES Users(UserId),
    UNIQUE(BatchId, TraineeId, AttendanceDate)
);

-- ==========================================
-- 7. Tests Table
-- ==========================================
CREATE TABLE Tests (
    TestId INT PRIMARY KEY IDENTITY(1,1),
    TestName VARCHAR(100) NOT NULL,
    CourseId INT NOT NULL,
    BatchId INT NOT NULL,
    TestDate DATE NOT NULL,
    MaxMarks INT NOT NULL,
    PassingMarks INT NOT NULL,
    Duration INT, -- Duration in minutes
    CreatedBy INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (BatchId) REFERENCES Batches(BatchId),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

-- ==========================================
-- 8. TestResults Table
-- ==========================================
CREATE TABLE TestResults (
    ResultId INT PRIMARY KEY IDENTITY(1,1),
    TestId INT NOT NULL,
    TraineeId INT NOT NULL,
    MarksObtained DECIMAL(5,2) NOT NULL,
    Status VARCHAR(20) CHECK (Status IN ('Pass', 'Fail', 'Absent')),
    Remarks VARCHAR(200),
    EvaluatedBy INT NOT NULL,
    EvaluatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (TestId) REFERENCES Tests(TestId),
    FOREIGN KEY (TraineeId) REFERENCES Users(UserId),
    FOREIGN KEY (EvaluatedBy) REFERENCES Users(UserId),
    UNIQUE(TestId, TraineeId)
);

GO

SELECT 'All tables created successfully!' AS Message;
GO
