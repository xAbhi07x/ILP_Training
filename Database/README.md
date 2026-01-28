# Training Management System - Database Setup Guide

## Database: SQLite (File-based)

**✅ No installation required!** SQLite is embedded and creates a local database file.

## Automatic Setup

The application automatically:
1. Creates the database file (`TrainingManagement.db`)
2. Creates all 8 tables
3. Inserts default sample data (admin, trainer, trainees)

Just run the application and everything is set up!

## Database Location

```
bin/Debug/net10.0/TrainingManagement.db
```

## Connection String

```csharp
Data Source=TrainingManagement.db
```

## Database Schema Overview

### 8 Tables:
1. **Users** - Stores Admin, Trainer, Trainee information
2. **Batches** - Training batch details
3. **Courses** - Course/Subject information
4. **BatchCourses** - Links courses to batches (M-N)
5. **BatchTrainees** - Links trainees to batches (M-N)
6. **Attendance** - Daily attendance records
7. **Tests** - Assessment details
8. **TestResults** - Individual trainee test scores

## Default Credentials (Sample Data)

| Role     | Username  | Password    |
|----------|-----------|-------------|
| Admin    | admin     | admin123    |
| Trainer  | trainer1  | trainer123  |
| Trainee  | trainee1  | trainee123  |
| Trainee  | trainee2  | trainee123  |
| Trainee  | trainee3  | trainee123  |

## Viewing the Database

You can view the SQLite database using:
- **DB Browser for SQLite** (Free GUI tool)
- **VS Code Extension**: SQLite Viewer
- **Command line**: `sqlite3 TrainingManagement.db`
