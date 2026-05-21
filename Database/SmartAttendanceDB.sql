-- =============================================
-- Smart Attendance System - Database Script
-- Server: DESKTOP-PK6B2RD\SQLEXPRESS
-- Run in SQL Server Management Studio (SSMS)
-- =============================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'SmartAttendanceDB')
BEGIN
    CREATE DATABASE SmartAttendanceDB;
END
GO

USE SmartAttendanceDB;
GO

-- Teachers
IF OBJECT_ID('dbo.Teachers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Teachers
    (
        TeacherId   INT IDENTITY(1,1) PRIMARY KEY,
        Username    NVARCHAR(50)  NOT NULL UNIQUE,
        Password    NVARCHAR(100) NOT NULL,
        FullName    NVARCHAR(100) NOT NULL,
        Email       NVARCHAR(100) NULL,
        Phone       NVARCHAR(20)  NULL,
        CreatedDate DATETIME      NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Students
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId      INT IDENTITY(1,1) PRIMARY KEY,
        RollNo         NVARCHAR(20)  NOT NULL UNIQUE,
        FullName       NVARCHAR(100) NOT NULL,
        Email          NVARCHAR(100) NULL,
        Phone          NVARCHAR(20)  NULL,
        Department     NVARCHAR(50)  NULL,
        FaceLabel      INT           NOT NULL DEFAULT 0,
        FacePhotoPath  NVARCHAR(500) NULL,
        RegisteredDate DATETIME      NOT NULL DEFAULT GETDATE(),
        IsActive       BIT           NOT NULL DEFAULT 1
    );
END
GO

-- Subjects
IF OBJECT_ID('dbo.Subjects', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Subjects
    (
        SubjectId   INT IDENTITY(1,1) PRIMARY KEY,
        SubjectCode NVARCHAR(20)  NOT NULL UNIQUE,
        SubjectName NVARCHAR(100) NOT NULL,
        TeacherId   INT           NOT NULL,
        IsActive    BIT           NOT NULL DEFAULT 1,
        CONSTRAINT FK_Subjects_Teachers FOREIGN KEY (TeacherId) REFERENCES dbo.Teachers(TeacherId)
    );
END
GO

-- Attendance
IF OBJECT_ID('dbo.Attendance', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Attendance
    (
        AttendanceId   INT IDENTITY(1,1) PRIMARY KEY,
        StudentId      INT           NOT NULL,
        SubjectId      INT           NOT NULL,
        AttendanceDate DATE          NOT NULL,
        AttendanceTime TIME          NOT NULL,
        Status         NVARCHAR(10)  NOT NULL DEFAULT N'Present',
        MarkedBy       INT           NOT NULL,
        Remarks        NVARCHAR(200) NULL,
        CONSTRAINT FK_Attendance_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId),
        CONSTRAINT FK_Attendance_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId),
        CONSTRAINT FK_Attendance_Teachers  FOREIGN KEY (MarkedBy)   REFERENCES dbo.Teachers(TeacherId),
        CONSTRAINT UQ_Attendance_Daily UNIQUE (StudentId, SubjectId, AttendanceDate)
    );
END
GO

-- Default Teacher (Username: admin | Password: admin123)
IF NOT EXISTS (SELECT 1 FROM dbo.Teachers WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Teachers (Username, Password, FullName, Email, Phone)
    VALUES (N'admin', N'admin123', N'System Administrator', N'admin@college.edu', N'03000000000');
END
GO

-- Sample Subjects
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects)
BEGIN
    DECLARE @T INT = (SELECT TOP 1 TeacherId FROM dbo.Teachers WHERE Username = N'admin');
    INSERT INTO dbo.Subjects (SubjectCode, SubjectName, TeacherId) VALUES
    (N'CS101', N'Programming Fundamentals', @T),
    (N'CS102', N'Database Systems', @T),
    (N'CS103', N'Computer Networks', @T);
END
GO

PRINT 'SmartAttendanceDB created successfully!';
PRINT 'Login: admin / admin123';
GO
