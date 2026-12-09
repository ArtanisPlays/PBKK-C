-- Part 1: Membangun Database Student Registration dengan SQL Server
IF DB_ID(N'StudentRegistrationDB') IS NULL
BEGIN
    CREATE DATABASE StudentRegistrationDB;
END
GO

USE StudentRegistrationDB;
GO

IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Departments (
        DepartmentId   INT IDENTITY(1,1) PRIMARY KEY,
        Code           NVARCHAR(10)  NOT NULL UNIQUE,
        DepartmentName NVARCHAR(100) NOT NULL,
        Faculty        NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId      INT IDENTITY(1,1) PRIMARY KEY,
        NIM            NVARCHAR(20)  NOT NULL UNIQUE,
        FullName       NVARCHAR(100) NOT NULL,
        DepartmentId   INT           NOT NULL,
        Gender         NVARCHAR(20)  NOT NULL,
        DateOfBirth    DATE          NOT NULL,
        Email          NVARCHAR(120) NOT NULL UNIQUE,
        Phone          NVARCHAR(25)  NULL,
        Address        NVARCHAR(300) NULL,
        EnrollmentYear INT           NOT NULL DEFAULT 2024,
        GPA            DECIMAL(3,2)  NOT NULL DEFAULT 3.50 CHECK (GPA >= 0.00 AND GPA <= 4.00),
        RegisteredAt   DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT FK_Students_Departments
            FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId)
            ON UPDATE CASCADE ON DELETE NO ACTION
    );
END
GO

CREATE OR ALTER VIEW dbo.vw_StudentDirectory AS
SELECT
    s.StudentId,
    s.NIM,
    s.FullName,
    s.DepartmentId,
    d.Code AS DepartmentCode,
    d.DepartmentName,
    d.Faculty,
    s.Gender,
    s.DateOfBirth,
    s.Email,
    s.Phone,
    s.Address,
    s.EnrollmentYear,
    s.GPA,
    s.RegisteredAt
FROM dbo.Students s
INNER JOIN dbo.Departments d ON d.DepartmentId = s.DepartmentId;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegisterStudent
    @NIM            NVARCHAR(20),
    @FullName       NVARCHAR(100),
    @DepartmentId   INT,
    @Gender         NVARCHAR(20),
    @DateOfBirth    DATE,
    @Email          NVARCHAR(120),
    @Phone          NVARCHAR(25) = NULL,
    @Address        NVARCHAR(300) = NULL,
    @EnrollmentYear INT = 2024,
    @GPA            DECIMAL(3,2) = 3.50
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Students WHERE NIM = @NIM)
    BEGIN
        RAISERROR(N'NIM sudah terdaftar.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.Students
        (NIM, FullName, DepartmentId, Gender, DateOfBirth, Email, Phone, Address, EnrollmentYear, GPA)
    VALUES
        (@NIM, @FullName, @DepartmentId, @Gender, @DateOfBirth, @Email, @Phone, @Address, @EnrollmentYear, @GPA);

    SELECT SCOPE_IDENTITY() AS NewStudentId;
END
GO
