-- ============================================================
--   HOSPITAL APPOINTMENT MANAGEMENT SYSTEM
--   Database Script  |  SQL Server
-- ============================================================

USE master
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'HospitalDB')
    DROP DATABASE HospitalDB
GO

CREATE DATABASE HospitalDB
GO
USE HospitalDB
GO

-- ============================================================
--  TABLES
-- ============================================================

-- User Types:  1=Patient  2=Doctor  3=Admin
CREATE TABLE LoginTable (
    LoginID   INT          IDENTITY(1,1) PRIMARY KEY,
    Email     VARCHAR(50)  NOT NULL UNIQUE,
    Password  VARCHAR(50)  NOT NULL,
    UserType  INT          NOT NULL CHECK (UserType IN (1,2,3))
)
GO

CREATE TABLE Department (
    DeptID      INT          IDENTITY(1,1) PRIMARY KEY,
    DeptName    VARCHAR(50)  NOT NULL UNIQUE,
    Description VARCHAR(500)
)
GO

CREATE TABLE Doctor (
    DoctorID         INT          PRIMARY KEY,
    FullName         VARCHAR(60)  NOT NULL,
    Phone            VARCHAR(15),
    Address          VARCHAR(100),
    BirthDate        DATE         NOT NULL,
    Gender           CHAR(1)      NOT NULL CHECK (Gender IN ('M','F')),
    DeptID           INT          NOT NULL,
    ChargesPerVisit  FLOAT        NOT NULL,
    MonthlySalary    FLOAT,
    ReputeIndex      FLOAT        DEFAULT 0,
    PatientsTreated  INT          DEFAULT 0,
    Qualification    VARCHAR(100) NOT NULL,
    Specialization   VARCHAR(100),
    WorkExperience   INT,
    IsActive         BIT          NOT NULL DEFAULT 1,
    FOREIGN KEY (DoctorID) REFERENCES LoginTable(LoginID),
    FOREIGN KEY (DeptID)   REFERENCES Department(DeptID)
)
GO

CREATE TABLE Patient (
    PatientID INT          PRIMARY KEY,
    FullName  VARCHAR(60)  NOT NULL,
    Phone     VARCHAR(15),
    Address   VARCHAR(100),
    BirthDate DATE         NOT NULL,
    Gender    CHAR(1)      NOT NULL CHECK (Gender IN ('M','F')),
    FOREIGN KEY (PatientID) REFERENCES LoginTable(LoginID)
)
GO

CREATE TABLE OtherStaff (
    StaffID       INT          IDENTITY(1,1) PRIMARY KEY,
    FullName      VARCHAR(60)  NOT NULL,
    Phone         VARCHAR(15),
    Address       VARCHAR(100),
    Designation   VARCHAR(50)  NOT NULL,
    Gender        CHAR(1)      NOT NULL CHECK (Gender IN ('M','F')),
    BirthDate     DATE,
    Qualification VARCHAR(100),
    Salary        FLOAT
)
GO

-- Appointment_Status: 1=Approved  2=Pending  3=Completed  4=Rejected
-- Bill_Status:        'Paid' | 'Unpaid' | NULL
-- DoctorNotify / PatientNotify: 1=Seen  2=Unseen
-- FeedbackStatus:     1=Given  2=Pending
CREATE TABLE Appointment (
    AppointID           INT           IDENTITY(1,1) PRIMARY KEY,
    DoctorID            INT,
    PatientID           INT           NOT NULL,
    AppointDate         DATETIME      NOT NULL,
    AppointmentStatus   INT           NOT NULL DEFAULT 2,
    BillAmount          FLOAT,
    BillStatus          VARCHAR(10),
    DoctorNotify        INT           DEFAULT 2,
    PatientNotify       INT           DEFAULT 1,
    FeedbackStatus      INT,
    Disease             VARCHAR(100),
    Progress            VARCHAR(100),
    Prescription        VARCHAR(200),
    FOREIGN KEY (DoctorID)  REFERENCES Doctor(DoctorID)  ON DELETE SET NULL,
    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID)
)
GO

-- ============================================================
--  TRIGGERS
-- ============================================================

-- Prevent duplicate active appointments per patient
GO
CREATE TRIGGER trg_OneActiveAppointment
ON Appointment INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @pID INT, @dID INT, @dt DATETIME;
    SELECT @pID = PatientID, @dID = DoctorID, @dt = AppointDate FROM inserted;

    IF EXISTS (
        SELECT 1 FROM Appointment
        WHERE PatientID = @pID
          AND AppointmentStatus IN (1, 2)
    )
        RAISERROR('You already have an active appointment.', 16, 1);
    ELSE
    BEGIN
        INSERT INTO Appointment
            (DoctorID, PatientID, AppointDate, AppointmentStatus,
             DoctorNotify, PatientNotify)
        VALUES (@dID, @pID, @dt, 2, 2, 1);
    END
END
GO

-- Soft-delete Doctor (set IsActive = 0, remove login)
CREATE TRIGGER trg_SoftDeleteDoctor
ON Doctor INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Doctor SET IsActive = 0
    WHERE DoctorID IN (SELECT DoctorID FROM deleted);

    DELETE FROM LoginTable
    WHERE LoginID IN (SELECT DoctorID FROM deleted);
END
GO

-- Normalise OtherStaff text casing on insert/update
CREATE TRIGGER trg_NormaliseStaff
ON OtherStaff AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE OtherStaff
    SET FullName    = UPPER(FullName),
        Designation = UPPER(Designation),
        Address     = LOWER(Address)
    WHERE StaffID IN (SELECT StaffID FROM inserted);
END
GO

-- Protect schema objects from accidental drops
CREATE TRIGGER trg_NoDrop_Table ON DATABASE FOR DROP_TABLE AS
BEGIN RAISERROR('Table deletion is not allowed.', 16, 1); ROLLBACK; END
GO
CREATE TRIGGER trg_NoDrop_Proc  ON DATABASE FOR DROP_PROCEDURE AS
BEGIN RAISERROR('Procedure deletion is not allowed.', 16, 1); ROLLBACK; END
GO
CREATE TRIGGER trg_NoDrop_View  ON DATABASE FOR DROP_VIEW AS
BEGIN RAISERROR('View deletion is not allowed.', 16, 1); ROLLBACK; END
GO

-- ============================================================
--  VIEWS
-- ============================================================

GO
CREATE VIEW vw_TotalPatients AS
    SELECT COUNT(PatientID) AS TotalPatients FROM Patient;
GO

CREATE VIEW vw_TotalActiveDoctors AS
    SELECT COUNT(DoctorID) AS TotalDoctors FROM Doctor WHERE IsActive = 1;
GO

CREATE VIEW vw_MonthlyIncome AS
    SELECT ISNULL(SUM(BillAmount), 0) AS Income
    FROM Appointment
    WHERE BillStatus = 'Paid'
      AND DATEDIFF(MONTH, AppointDate, GETDATE()) = 0;
GO

CREATE VIEW vw_DepartmentSummary AS
    SELECT d.DeptID, d.DeptName, d.Description,
           COUNT(doc.DoctorID) AS DoctorCount
    FROM Department d
    LEFT JOIN Doctor doc ON d.DeptID = doc.DeptID AND doc.IsActive = 1
    GROUP BY d.DeptID, d.DeptName, d.Description;
GO

CREATE VIEW vw_PatientList AS
    SELECT PatientID AS ID, FullName AS Name, Phone FROM Patient;
GO

CREATE VIEW vw_StaffList AS
    SELECT StaffID AS ID, FullName AS Name, Designation FROM OtherStaff;
GO

CREATE VIEW vw_MonthlyAppointments AS
    SELECT a.AppointID, doc.FullName AS DoctorName,
           p.FullName AS PatientName, a.AppointDate
    FROM Appointment a
    JOIN Doctor  doc ON a.DoctorID  = doc.DoctorID
    JOIN Patient p   ON a.PatientID = p.PatientID
    WHERE DATEDIFF(MONTH, a.AppointDate, GETDATE()) = 0;
GO

-- ============================================================
--  HELPER FUNCTION
-- ============================================================

CREATE FUNCTION fn_SplitString (@str NVARCHAR(MAX), @delim CHAR(1))
RETURNS @t TABLE (val NVARCHAR(MAX))
AS
BEGIN
    DECLARE @s INT = 1, @e INT;
    SET @e = CHARINDEX(@delim, @str);
    WHILE @s <= LEN(@str)
    BEGIN
        IF @e = 0 SET @e = LEN(@str) + 1;
        INSERT @t VALUES (SUBSTRING(@str, @s, @e - @s));
        SET @s = @e + 1;
        SET @e = CHARINDEX(@delim, @str, @s);
    END
    RETURN;
END
GO

-- ============================================================
--  STORED PROCEDURES  –  AUTH
-- ============================================================

-- Login
-- Returns: status 0=OK, 1=email not found, 2=wrong password
CREATE PROCEDURE sp_Login
    @Email    VARCHAR(50),
    @Password VARCHAR(50),
    @Status   INT OUTPUT,
    @UserID   INT OUTPUT,
    @UserType INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM LoginTable WHERE Email = @Email)
    BEGIN
        IF @Password = (SELECT Password FROM LoginTable WHERE Email = @Email)
        BEGIN
            SELECT @UserID = LoginID, @UserType = UserType
            FROM LoginTable WHERE Email = @Email;
            SET @Status = 0;
        END
        ELSE
        BEGIN
            SET @Status = 2; SET @UserID = 0; SET @UserType = 0;
        END
    END
    ELSE
    BEGIN
        SET @Status = 1; SET @UserID = 0; SET @UserType = 0;
    END
END
GO

-- Patient Sign-Up
-- Returns: status 1=success, 0=email already exists
CREATE PROCEDURE sp_PatientSignup
    @FullName VARCHAR(60),
    @Email    VARCHAR(50),
    @Password VARCHAR(50),
    @Phone    VARCHAR(15),
    @Address  VARCHAR(100),
    @BirthDate DATE,
    @Gender   CHAR(1),
    @Status   INT OUTPUT,
    @NewID    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM LoginTable WHERE Email = @Email)
    BEGIN
        SET @Status = 0; SET @NewID = 0;
    END
    ELSE
    BEGIN
        INSERT INTO LoginTable (Email, Password, UserType) VALUES (@Email, @Password, 1);
        SET @NewID = SCOPE_IDENTITY();
        INSERT INTO Patient VALUES (@NewID, @FullName, @Phone, @Address, @BirthDate, @Gender);
        SET @Status = 1;
    END
END
GO

-- ============================================================
--  STORED PROCEDURES  –  ADMIN
-- ============================================================

CREATE PROCEDURE sp_AddDoctor
    @FullName      VARCHAR(60),
    @Email         VARCHAR(50),
    @Password      VARCHAR(50),
    @BirthDate     DATE,
    @Gender        CHAR(1),
    @DeptID        INT,
    @Phone         VARCHAR(15),
    @Address       VARCHAR(100),
    @Charges       FLOAT,
    @Salary        FLOAT,
    @Qualification VARCHAR(100),
    @Specialization VARCHAR(100),
    @WorkExp       INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM LoginTable WHERE Email = @Email)
    BEGIN
        RAISERROR('Email already in use.', 16, 1); RETURN;
    END
    INSERT INTO LoginTable (Email, Password, UserType) VALUES (@Email, @Password, 2);
    DECLARE @id INT = SCOPE_IDENTITY();
    INSERT INTO Doctor VALUES (
        @id, @FullName, @Phone, @Address, @BirthDate, @Gender,
        @DeptID, @Charges, @Salary, 0, 0,
        @Qualification, @Specialization, @WorkExp, 1
    );
END
GO

CREATE PROCEDURE sp_RemoveDoctor @DoctorID INT AS
BEGIN
    DELETE FROM Doctor WHERE DoctorID = @DoctorID;  -- soft-delete trigger fires
END
GO

CREATE PROCEDURE sp_AddStaff
    @FullName      VARCHAR(60),
    @Phone         VARCHAR(15),
    @Address       VARCHAR(100),
    @Designation   VARCHAR(50),
    @Gender        CHAR(1),
    @BirthDate     DATE,
    @Qualification VARCHAR(100),
    @Salary        FLOAT
AS
BEGIN
    INSERT INTO OtherStaff VALUES (
        @FullName, @Phone, @Address, @Designation,
        @Gender, @BirthDate, @Qualification, @Salary
    );
END
GO

CREATE PROCEDURE sp_RemoveStaff @StaffID INT AS
BEGIN
    DELETE FROM OtherStaff WHERE StaffID = @StaffID;
END
GO

CREATE PROCEDURE sp_GetDoctorProfile @DoctorID INT AS
BEGIN
    SELECT d.FullName, d.Phone, d.Gender,
           DATEDIFF(YEAR, d.BirthDate, GETDATE()) AS Age,
           d.ChargesPerVisit, d.ReputeIndex, d.PatientsTreated,
           d.Qualification, d.Specialization, d.WorkExperience,
           dep.DeptName
    FROM Doctor d JOIN Department dep ON d.DeptID = dep.DeptID
    WHERE d.DoctorID = @DoctorID;
END
GO

CREATE PROCEDURE sp_GetStaffProfile @StaffID INT AS
BEGIN
    SELECT FullName, Phone, Gender, Address, Designation, Salary,
           Qualification, BirthDate
    FROM OtherStaff WHERE StaffID = @StaffID;
END
GO

CREATE PROCEDURE sp_AddDepartment
    @DeptName    VARCHAR(50),
    @Description VARCHAR(500)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Department WHERE DeptName = @DeptName)
        RAISERROR('Department already exists.', 16, 1);
    ELSE
        INSERT INTO Department VALUES (@DeptName, @Description);
END
GO

-- ============================================================
--  STORED PROCEDURES  –  DOCTOR
-- ============================================================

CREATE PROCEDURE sp_GetPendingAppointments @DoctorID INT AS
BEGIN
    SELECT a.AppointID,
           p.FullName  AS PatientName,
           a.AppointDate
    FROM Appointment a
    JOIN Patient p ON a.PatientID = p.PatientID
    WHERE a.DoctorID = @DoctorID
      AND a.AppointmentStatus = 2
      AND DATEDIFF(DAY, a.AppointDate, GETDATE()) = 0;
END
GO

CREATE PROCEDURE sp_GetTodaysAppointments @DoctorID INT AS
BEGIN
    SELECT a.AppointID,
           p.FullName                                     AS PatientName,
           a.AppointDate,
           ISNULL(CAST(a.BillAmount AS VARCHAR), 'N/A')   AS BillAmount,
           ISNULL(a.BillStatus,  'N/A')                   AS BillStatus,
           ISNULL(a.Disease,     'N/A')                   AS Disease,
           ISNULL(a.Progress,    'N/A')                   AS Progress,
           ISNULL(a.Prescription,'N/A')                   AS Prescription,
           a.AppointmentStatus
    FROM Appointment a
    JOIN Patient p ON a.PatientID = p.PatientID
    WHERE a.DoctorID = @DoctorID
      AND a.AppointmentStatus = 1
      AND DATEDIFF(DAY, a.AppointDate, GETDATE()) = 0;
END
GO

CREATE PROCEDURE sp_ApproveAppointment @AppointID INT AS
BEGIN
    UPDATE Appointment
    SET AppointmentStatus = 1, PatientNotify = 2
    WHERE AppointID = @AppointID;
END
GO

CREATE PROCEDURE sp_RejectAppointment @AppointID INT AS
BEGIN
    UPDATE Appointment
    SET AppointmentStatus = 4, PatientNotify = 2
    WHERE AppointID = @AppointID;
END
GO

CREATE PROCEDURE sp_CompleteAppointment
    @AppointID   INT,
    @DoctorID    INT,
    @Disease     VARCHAR(100),
    @Progress    VARCHAR(100),
    @Prescription VARCHAR(200),
    @BillPaid    BIT
AS
BEGIN
    DECLARE @charges FLOAT;
    SELECT @charges = ChargesPerVisit FROM Doctor WHERE DoctorID = @DoctorID;

    UPDATE Appointment
    SET AppointmentStatus = 3,
        PatientNotify     = 2,
        FeedbackStatus    = 2,
        Disease           = @Disease,
        Progress          = @Progress,
        Prescription      = @Prescription,
        BillAmount        = @charges,
        BillStatus        = CASE WHEN @BillPaid = 1 THEN 'Paid' ELSE 'Unpaid' END
    WHERE AppointID = @AppointID;

    UPDATE Doctor
    SET PatientsTreated = PatientsTreated + 1
    WHERE DoctorID = @DoctorID;
END
GO

CREATE PROCEDURE sp_GetPatientHistory @DoctorID INT AS
BEGIN
    SELECT p.FullName AS PatientName,
           a.Disease, a.Progress, a.Prescription,
           CONVERT(VARCHAR(11), a.AppointDate, 106) AS VisitDate
    FROM Appointment a
    JOIN Patient p ON a.PatientID = p.PatientID
    WHERE a.DoctorID = @DoctorID
      AND a.AppointmentStatus = 3;
END
GO

-- ============================================================
--  STORED PROCEDURES  –  PATIENT
-- ============================================================

CREATE PROCEDURE sp_GetPatientProfile @PatientID INT AS
BEGIN
    SELECT FullName, Phone, Address, Gender,
           BirthDate,
           DATEDIFF(YEAR, BirthDate, GETDATE()) AS Age
    FROM Patient WHERE PatientID = @PatientID;
END
GO

CREATE PROCEDURE sp_GetDeptDoctors @DeptName VARCHAR(50) AS
BEGIN
    SELECT d.DoctorID,
           d.FullName         AS DoctorName,
           d.Specialization,
           d.ChargesPerVisit  AS Charges,
           d.ReputeIndex      AS Rating
    FROM Doctor d
    JOIN Department dep ON d.DeptID = dep.DeptID
    WHERE dep.DeptName = @DeptName AND d.IsActive = 1;
END
GO

-- Returns available hourly slots for a doctor today (9AM-5PM)
CREATE PROCEDURE sp_GetFreeSlots
    @DoctorID INT,
    @SlotCount INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @hr INT = 9, @slots VARCHAR(200) = '';
    DECLARE @d INT = DAY(GETDATE()),
            @m INT = MONTH(GETDATE()),
            @y INT = YEAR(GETDATE());

    WHILE @hr < 18
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM Appointment
            WHERE DoctorID = @DoctorID
              AND DAY(AppointDate)   = @d
              AND MONTH(AppointDate) = @m
              AND YEAR(AppointDate)  = @y
              AND DATEPART(HOUR, AppointDate) = @hr
              AND AppointmentStatus IN (1,2)
        )
        BEGIN
            DECLARE @label VARCHAR(10) =
                CASE WHEN @hr < 12 THEN CAST(@hr AS VARCHAR) + ':00 AM'
                     WHEN @hr = 12 THEN '12:00 PM'
                     ELSE CAST(@hr - 12 AS VARCHAR) + ':00 PM' END;
            SET @slots += @label + ',';
        END
        SET @hr += 1;
    END

    SELECT val AS [Free Slot] FROM dbo.fn_SplitString(@slots, ',') WHERE val <> '';
    SET @SlotCount = (SELECT COUNT(*) FROM dbo.fn_SplitString(@slots, ',') WHERE val <> '');
END
GO

CREATE PROCEDURE sp_BookAppointment
    @PatientID INT,
    @DoctorID  INT,
    @SlotHour  INT          -- 24-hour format (9-17)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @dt DATETIME =
        CAST(CONVERT(VARCHAR(10), GETDATE(), 120) AS DATETIME)
        + CAST(@SlotHour AS VARCHAR) / 24.0 * 1
    ;
    -- Build datetime properly
    SET @dt = DATEADD(HOUR, @SlotHour,
              CAST(CONVERT(DATE, GETDATE()) AS DATETIME));

    INSERT INTO Appointment (DoctorID, PatientID, AppointDate)
    VALUES (@DoctorID, @PatientID, @dt);  -- trg_OneActiveAppointment fires
END
GO

CREATE PROCEDURE sp_GetCurrentAppointment @PatientID INT AS
BEGIN
    SELECT a.AppointmentStatus,
           d.FullName AS DoctorName,
           CONVERT(VARCHAR(19), a.AppointDate) AS AppointDate
    FROM Appointment a
    JOIN Doctor d ON a.DoctorID = d.DoctorID
    WHERE a.PatientID = @PatientID
      AND a.AppointmentStatus IN (1, 2);
END
GO

CREATE PROCEDURE sp_GetTreatmentHistory @PatientID INT AS
BEGIN
    SELECT CONVERT(VARCHAR(11), a.AppointDate, 106) AS VisitDate,
           d.FullName    AS DoctorName,
           a.Disease, a.Progress, a.Prescription
    FROM Appointment a
    JOIN Doctor d ON a.DoctorID = d.DoctorID
    WHERE a.PatientID = @PatientID
      AND a.AppointmentStatus = 3;
END
GO

CREATE PROCEDURE sp_GetBillHistory @PatientID INT AS
BEGIN
    SELECT CONVERT(VARCHAR(11), a.AppointDate, 106) AS VisitDate,
           d.FullName   AS DoctorName,
           a.BillAmount, a.BillStatus
    FROM Appointment a
    JOIN Doctor d ON a.DoctorID = d.DoctorID
    WHERE a.PatientID = @PatientID
      AND a.AppointmentStatus = 3;
END
GO

CREATE PROCEDURE sp_GetPatientNotifications @PatientID INT AS
BEGIN
    SELECT a.AppointID, a.AppointmentStatus,
           d.FullName AS DoctorName,
           CONVERT(VARCHAR(19), a.AppointDate) AS AppointDate
    FROM Appointment a
    JOIN Doctor d ON a.DoctorID = d.DoctorID
    WHERE a.PatientID = @PatientID
      AND a.PatientNotify = 2;

    -- Mark all as seen
    UPDATE Appointment
    SET PatientNotify = 1
    WHERE PatientID = @PatientID AND PatientNotify = 2;
END
GO

-- ============================================================
--  SEED DATA
-- ============================================================

-- Admin account (email: admin@hospital.com  password: admin123)
INSERT INTO LoginTable (Email, Password, UserType) VALUES ('admin@hospital.com', 'admin123', 3);

-- Departments
INSERT INTO Department (DeptName, Description) VALUES
('Cardiology',    'Heart and cardiovascular system'),
('Neurology',     'Brain, spinal cord and nervous system'),
('Orthopedics',   'Bones, joints and muscles'),
('Dermatology',   'Skin, hair and nails'),
('Pediatrics',    'Medical care for infants and children'),
('General Medicine', 'Primary and general healthcare');
GO

PRINT 'HospitalDB created and seeded successfully.';
GO
