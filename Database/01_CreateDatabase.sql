-- Step 1: Create Database
-- Run this script first to create the database

USE master;
GO

-- Drop database if exists (for development only)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'TrainingManagementSystemDB')
BEGIN
    ALTER DATABASE TrainingManagementSystemDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TrainingManagementSystemDB;
END
GO

-- Create new database
CREATE DATABASE TrainingManagementSystemDB;
GO

USE TrainingManagementSystemDB;
GO

SELECT 'Database TrainingManagementSystemDB created successfully!' AS Message;
GO
