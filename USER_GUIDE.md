# Training Management System - User Guide

## Overview

The **Training Management System** is a comprehensive console application designed to manage the entire training lifecycle for TCS freshers. It provides role-based functionality for Admins, Trainers, and Trainees.

---

## System Capabilities

### 🔐 Authentication & Security
- **Secure Login System** - Username and password authentication
- **Role-Based Access Control** - Different interfaces for Admin, Trainer, and Trainee
- **User Session Management** - Logout functionality with session tracking

---

## What Can the System Do?

### 👨‍💼 Admin Features

#### 1. User Management
- **Add New Users** - Create accounts for Admins, Trainers, and Trainees
- **View All Users** - List all users with their details (ID, Name, Username, Email, Role)
- **View Users by Role** - Filter users by Admin/Trainer/Trainee
- **Delete Users** - Remove users from the system (soft delete)

#### 2. Batch Management
- **Create New Batches** - Set up training batches with start/end dates
- **View All Batches** - List all active batches with trainer assignments
- **Assign Trainers to Batches** - Allocate trainers to specific batches
- **Assign Courses to Batches** - Define which courses are taught in each batch
- **Enroll Trainees to Batches** - Add trainees to specific training batches
- **View Batch Details** - See all trainees enrolled in a batch

#### 3. Course Management
- **Add New Courses** - Create courses with name, description, and duration
- **View All Courses** - List all available courses
- **Delete Courses** - Remove courses from the system

#### 4. Reports
- **All Users Report** - Complete overview of users by role
- **All Batches Report** - Batch-wise summary with trainer and trainee count

---

### 👨‍🏫 Trainer Features

#### 1. Batch Operations
- **View My Batches** - See all batches assigned to the trainer
- **View Trainees in Batch** - List all enrolled trainees
- **View Batch Courses** - See all courses assigned to the batch

#### 2. Attendance Management
- **Mark Daily Attendance** - Record attendance for all trainees (Present/Absent/Late)
- **Bulk Attendance Marking** - Mark attendance for entire batch at once
- **View Attendance Reports** - See attendance by date with statistics
- **Attendance Summary** - Present/Absent/Late counts and percentages

#### 3. Assessment Management
- **Create Tests** - Set up tests with course, date, max marks, passing marks, duration
- **Enter Test Results** - Record marks for each trainee
- **Mark Absent Trainees** - Handle absent cases separately
- **View Test Results** - See detailed results with rankings
- **Test Statistics** - Pass/Fail counts, pass percentage, average marks

#### 4. Progress Tracking
- **View Individual Trainee Progress** - Check attendance % and average marks
- **Performance Monitoring** - Track trainee performance over time

---

### 👨‍🎓 Trainee Features

#### 1. Dashboard
- **My Progress Dashboard** - Comprehensive overview with performance metrics
- **Batch Information** - View batch name, trainer, duration
- **Course Enrollment** - See all enrolled courses with details
- **Performance Metrics** - Attendance %, average marks, test completion rate
- **Performance Status** - Automatic rating (Excellent/Good/Needs Improvement)

#### 2. Attendance
- **View My Attendance** - Complete attendance history
- **Attendance Percentage** - Real-time attendance calculation
- **Recent Attendance** - Last 10 attendance records
- **Status Breakdown** - Present/Absent/Late counts

#### 3. Test Results
- **View All Test Results** - Complete test history
- **Average Marks** - Overall performance calculation
- **Test-wise Breakdown** - Marks, status, and date for each test
- **Pass/Fail Summary** - Success rate tracking

---

## How to Use the System

### Initial Setup

#### Prerequisites
- .NET 10.0 or later installed
- Windows/Linux/macOS operating system

#### Installation
1. Navigate to the project folder:
   ```
   cd TrainingManagementSystem
   ```

2. Build the project:
   ```
   dotnet build
   ```

3. Run the application:
   ```
   dotnet run
   ```

4. The database (SQLite) is created automatically on first run at:
   ```
   bin/Debug/net10.0/TrainingManagement.db
   ```

---

### Default Login Credentials

| Role     | Username  | Password    |
|----------|-----------|-------------|
| Admin    | admin     | admin123    |
| Trainer  | trainer1  | trainer123  |
| Trainee  | trainee1  | trainee123  |
| Trainee  | trainee2  | trainee123  |
| Trainee  | trainee3  | trainee123  |

---

## Step-by-Step User Workflows

### 🎯 Admin Workflow

#### Creating a Complete Training Setup

**Step 1: Add Users**
1. Login as admin (`admin` / `admin123`)
2. Select **1. User Management**
3. Select **1. Add New User**
4. Enter details:
   - Username: `john_trainer`
   - Password: `trainer123`
   - Full Name: `John Smith`
   - Email: `john@tcs.com`
   - Phone: `9876543210`
   - Role: Select `2. Trainer`
5. Repeat for trainees (Role: `3. Trainee`)

**Step 2: Add Courses**
1. Go back to main menu
2. Select **3. Course Management**
3. Select **1. Add New Course**
4. Enter:
   - Course Name: `Python Programming`
   - Description: `Learn Python basics`
   - Duration: `40` hours

**Step 3: Create a Batch**
1. Go to **2. Batch Management**
2. Select **1. Create New Batch**
3. Enter:
   - Batch Name: `Feb2026-Python`
   - Start Date: `2026-02-01`
   - End Date: `2026-03-31`
   - Assign Trainer: `y`
   - Select Trainer ID from list

**Step 4: Assign Course to Batch**
1. Select **4. Assign Course to Batch**
2. Enter Batch ID (from the list)
3. Select Course ID
4. Enter course start date: `2026-02-01`
5. Enter course end date: `2026-02-28`

**Step 5: Enroll Trainees**
1. Select **5. Enroll Trainee to Batch**
2. Enter Batch ID
3. Select Trainee ID from available trainees
4. Repeat for all trainees

---

### 🎓 Trainer Workflow

#### Daily Training Operations

**Mark Daily Attendance**
1. Login as trainer
2. Select **2. Mark Attendance**
3. Choose your batch ID
4. Enter today's date: `2026-01-28`
5. For each trainee, enter:
   - `P` for Present
   - `A` for Absent
   - `L` for Late
6. System saves attendance for all trainees

**View Attendance Report**
1. Select **3. View Attendance Report**
2. Choose batch ID
3. Enter date to view: `2026-01-28`
4. See attendance summary with statistics

**Create a Test**
1. Select **4. Create Test**
2. Choose batch ID
3. Select course ID
4. Enter:
   - Test Name: `Python Quiz 1`
   - Test Date: `2026-02-15`
   - Maximum Marks: `50`
   - Passing Marks: `25`
   - Duration: `60` minutes

**Enter Test Results**
1. Select **5. Enter Test Results**
2. Choose batch ID
3. Select the test ID
4. For each trainee:
   - Enter marks obtained (0-50)
   - Mark as absent if applicable: `y/n`
   - Add remarks (optional)
5. System automatically calculates Pass/Fail

**View Test Results**
1. Select **6. View Test Results**
2. Choose batch ID
3. Select test ID
4. See complete results with:
   - Rankings
   - Pass/Fail counts
   - Pass percentage
   - Individual marks

**Check Trainee Progress**
1. Select **7. View Trainee Progress**
2. Choose batch ID
3. Select trainee ID
4. View attendance % and average marks

---

### 📚 Trainee Workflow

#### Checking Your Progress

**View Dashboard** (Recommended - Start Here!)
1. Login as trainee
2. Select **1. View My Dashboard**
3. See complete overview:
   - Batch name and trainer
   - Enrolled courses
   - Attendance percentage
   - Average marks
   - Tests completed
   - Performance status

**View Batch & Courses**
1. Select **2. View My Batch & Courses**
2. See:
   - Batch details
   - Trainer name
   - All enrolled courses with duration

**Check Attendance**
1. Select **3. View My Attendance**
2. View:
   - Total attendance percentage
   - Present/Absent/Late breakdown
   - Last 10 attendance records

**View Test Results**
1. Select **4. View My Test Results**
2. See:
   - Average marks across all tests
   - Test-wise breakdown
   - Pass/Fail/Absent counts
   - Individual test scores with dates

---

## Understanding Performance Metrics

### Attendance Percentage
- Calculated as: (Present Days / Total Days) × 100
- Late attendance counts as present
- Updates automatically after each attendance marking

### Average Marks
- Calculated from all tests where trainee was not absent
- Formula: Sum of all marks / Number of tests taken
- Excludes absent tests from calculation

### Performance Status
- **Excellent**: Attendance ≥ 75% AND Average Marks ≥ 60
- **Good**: Attendance ≥ 60% AND Average Marks ≥ 50
- **Needs Improvement**: Below Good thresholds

### Pass/Fail Determination
- Test marks ≥ Passing marks = **Pass**
- Test marks < Passing marks = **Fail**
- Did not attempt = **Absent**

---

## Sample Data Included

The system comes pre-populated with sample data:

- **1 Admin**: System administrator
- **1 Trainer**: John Trainer
- **5 Trainees**: Raj, Priya, Amit, Sneha, Vikram
- **1 Batch**: Jan2025-Batch
- **4 Courses**: C#, SQL, Web Development, OOP
- **Sample Attendance**: 5 days of records
- **Sample Tests**: 2 tests with results

---

## Tips & Best Practices

### For Admins
1. **Create trainers first** before creating batches
2. **Add courses** before assigning them to batches
3. **Verify trainer assignment** after creating batches
4. **Check reports regularly** to monitor system usage
5. **Use meaningful names** for batches (e.g., "Jan2026-Python")

### For Trainers
1. **Mark attendance daily** - don't let it pile up
2. **Create tests in advance** with proper planning
3. **Enter results promptly** after test completion
4. **Monitor trainee progress weekly** to identify struggling students
5. **Use remarks field** in test results for feedback

### For Trainees
1. **Check dashboard regularly** for updated metrics
2. **Monitor attendance percentage** - keep it above 75%
3. **Review test results** to identify weak areas
4. **Track performance status** and work towards improvement
5. **Contact trainer** if you see incorrect attendance/marks

---

## Troubleshooting

### Common Issues

**Issue**: Cannot login
- **Solution**: Verify username and password (case-sensitive)
- Check if account is active
- Use default credentials to test

**Issue**: No batches showing for trainer
- **Solution**: Contact admin to assign batches
- Verify you're logged in as trainer role

**Issue**: Cannot see attendance/test results as trainee
- **Solution**: Ensure you're enrolled in a batch
- Wait for trainer to mark attendance/enter results

**Issue**: Database errors
- **Solution**: Delete the database file and restart
- Location: `bin/Debug/net10.0/TrainingManagement.db`
- System will recreate with default data

---

## Database Information

### Technology
- **SQLite** - File-based, no server required
- **Location**: `bin/Debug/net10.0/TrainingManagement.db`
- **Automatic creation** on first run
- **Persistent storage** across sessions

### Viewing Database
You can view the database using:
- **DB Browser for SQLite** (Free GUI tool)
- **VS Code Extension**: SQLite Viewer
- **Command line**: `sqlite3 TrainingManagement.db`

### Database Schema
- **8 Tables**: Users, Batches, Courses, BatchCourses, BatchTrainees, Attendance, Tests, TestResults
- **Relationships**: Foreign keys maintain data integrity
- **Soft deletes**: Users/Batches/Courses marked inactive instead of deleted

---

## System Requirements

### Minimum Requirements
- **OS**: Windows 10/11, Linux, macOS
- **.NET**: Version 10.0 or later
- **RAM**: 512 MB
- **Disk Space**: 50 MB
- **Display**: Console/Terminal support

### Recommended
- **OS**: Windows 11
- **.NET**: Latest version
- **RAM**: 2 GB
- **Disk Space**: 100 MB

---

## Security Features

- **Password Protection**: All accounts secured with passwords
- **Role-Based Access**: Users only see relevant functionality
- **Session Management**: Automatic logout on exit
- **Data Validation**: Input validation on all forms
- **SQL Injection Prevention**: Parameterized queries

---

## Future Enhancements (Possible)

- Email notifications for test results
- Export reports to PDF/Excel
- Attendance alerts for low attendance
- Grade calculation and certificates
- Multi-trainer batch support
- Calendar view for tests and events
- Performance graphs and charts

---

## Support & Contact

For issues, questions, or feature requests:
- Check this documentation first
- Review sample data and workflows
- Contact system administrator

---

## Version Information

- **Version**: 1.0.0
- **Release Date**: January 28, 2026
- **Framework**: .NET 10.0
- **Database**: SQLite 3
- **Architecture**: 3-Layer (Presentation, Business Logic, Data Access)

---

## Quick Reference - Keyboard Shortcuts

- **Numeric Keys (1-9)**: Select menu options
- **Enter**: Confirm selection/input
- **Any Key**: Continue after pause/message
- No special shortcuts - simple numeric menu navigation

---

## License & Usage

This Training Management System is designed for TCS fresher training programs.
Free to use and modify as per organizational needs.

---

**End of User Guide**

*Last Updated: January 28, 2026*
