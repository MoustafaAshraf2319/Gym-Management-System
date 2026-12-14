/* =====================================================================
   Gym Management System - baseline schema
   Run on an empty database. Requires SQL Server 2017 or later (CONCAT_WS).
   ===================================================================== */

USE [master];
GO

IF DB_ID(N'GymDB') IS NULL
BEGIN
    CREATE DATABASE [GymDB];
END
GO

USE [GymDB];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   Tables
   ===================================================================== */

CREATE TABLE [dbo].[People] (
    [PersonID]    [int] IDENTITY(1,1) NOT NULL,
    [FirstName]   [nvarchar](50)  NOT NULL,
    [SecondName]  [nvarchar](50)  NULL,
    [LastName]    [nvarchar](50)  NOT NULL,
    [DateOfBirth] [date]          NOT NULL,
    [Phone]       [nvarchar](20)  NOT NULL,
    [Gender]      [char](1)       NOT NULL,
    [Address]     [nvarchar](200) NOT NULL,
    [ImagePath]   [nvarchar](250) NULL,
    CONSTRAINT [PK_People] PRIMARY KEY CLUSTERED ([PersonID] ASC)
);
GO

CREATE TABLE [dbo].[Members] (
    [MemberID] [int] IDENTITY(1,1) NOT NULL,
    [PersonID] [int] NOT NULL,
    CONSTRAINT [PK_Members] PRIMARY KEY CLUSTERED ([MemberID] ASC),
    CONSTRAINT [UQ_Member_Person] UNIQUE NONCLUSTERED ([PersonID] ASC)
);
GO

CREATE TABLE [dbo].[Trainers] (
    [TrainerID]      [int] IDENTITY(1,1) NOT NULL,
    [Specialization] [nvarchar](100) NOT NULL,
    [HireDate]       [date]          NOT NULL,
    [Salary]         [decimal](10, 2) NOT NULL,
    [IsActive]       [bit]           NOT NULL,
    [PersonID]       [int]           NOT NULL,
    CONSTRAINT [PK_Trainers] PRIMARY KEY CLUSTERED ([TrainerID] ASC),
    CONSTRAINT [UQ_Trainers_PersonID] UNIQUE NONCLUSTERED ([PersonID] ASC)
);
GO

CREATE TABLE [dbo].[MembershipPlans] (
    [MembershipPlanID] [int] IDENTITY(1,1) NOT NULL,
    [Name]             [nvarchar](100) NOT NULL,
    [DurationInMonths] [int]           NOT NULL,
    [Price]            [decimal](10, 2) NOT NULL,
    [Description]      [nvarchar](255) NULL,
    [IsActive]         [bit]           NOT NULL,
    [RequiresTrainer]  [bit]           NOT NULL,
    CONSTRAINT [PK_MembershipPlans] PRIMARY KEY CLUSTERED ([MembershipPlanID] ASC)
);
GO

CREATE TABLE [dbo].[Users] (
    [UserID]   [int] IDENTITY(1,1) NOT NULL,
    [Username] [nvarchar](50)  NOT NULL,
    [Password] [nvarchar](255) NOT NULL,
    [PersonID] [int]           NOT NULL,
    [IsActive] [bit]           NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserID] ASC),
    CONSTRAINT [UQ_Users_Username] UNIQUE NONCLUSTERED ([Username] ASC),
    CONSTRAINT [UQ_Users_PersonID] UNIQUE NONCLUSTERED ([PersonID] ASC)
);
GO

CREATE TABLE [dbo].[Memberships] (
    [MembershipID]     [int] IDENTITY(1,1) NOT NULL,
    [StartDate]        [date]          NOT NULL,
    [EndDate]          [date]          NOT NULL,
    [BasePrice]        [decimal](10, 2) NOT NULL,
    [Discount]         [decimal](10, 2) NOT NULL,
    [TotalPrice]       [decimal](10, 2) NOT NULL,
    [IsCancelled]      [bit]           NOT NULL,
    [CancellationDate] [date]          NULL,
    [MembershipPlanID] [int]           NOT NULL,
    [MemberID]         [int]           NOT NULL,
    [CreatedByUserID]  [int]           NOT NULL,
    CONSTRAINT [PK_Memberships] PRIMARY KEY CLUSTERED ([MembershipID] ASC)
);
GO

CREATE TABLE [dbo].[Payments] (
    [PaymentID]       [int] IDENTITY(1,1) NOT NULL,
    [PaymentDate]     [datetime]      NOT NULL,
    [Amount]          [decimal](10, 2) NOT NULL,
    [PaymentMethod]   [nvarchar](50)  NOT NULL,
    [MembershipID]    [int]           NOT NULL,
    [CreatedByUserID] [int]           NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY CLUSTERED ([PaymentID] ASC),
    CONSTRAINT [UQ_Payment_Membership] UNIQUE NONCLUSTERED ([MembershipID] ASC)
);
GO

CREATE TABLE [dbo].[Attendance] (
    [AttendanceID]    [int] IDENTITY(1,1) NOT NULL,
    [MembershipID]    [int]      NOT NULL,
    [CheckInTime]     [datetime] NOT NULL,
    [CheckInDate]     AS (CONVERT([date], [CheckInTime])) PERSISTED,
    [CreatedByUserID] [int]      NOT NULL,
    CONSTRAINT [PK_Attendance] PRIMARY KEY CLUSTERED ([AttendanceID] ASC),
    CONSTRAINT [UQ_Attendance_OncePerDay] UNIQUE NONCLUSTERED ([MembershipID] ASC, [CheckInDate] ASC)
);
GO

CREATE TABLE [dbo].[TrainerAssignment] (
    [AssignmentID] [int] IDENTITY(1,1) NOT NULL,
    [StartDate]    [date] NOT NULL,
    [EndDate]      [date] NULL,
    [TrainerID]    [int]  NOT NULL,
    [MemberID]     [int]  NOT NULL,
    CONSTRAINT [PK_TrainerAssignment] PRIMARY KEY CLUSTERED ([AssignmentID] ASC)
);
GO

CREATE TABLE [dbo].[ExpenseCategory] (
    [ExpenseCategoryID] [int] IDENTITY(1,1) NOT NULL,
    [Name]              [nvarchar](100) NOT NULL,
    [IsActive]          [bit]           NOT NULL,
    CONSTRAINT [PK_ExpenseCategory] PRIMARY KEY CLUSTERED ([ExpenseCategoryID] ASC)
);
GO

CREATE TABLE [dbo].[Expenses] (
    [ExpenseID]         [int] IDENTITY(1,1) NOT NULL,
    [Description]       [nvarchar](255) NOT NULL,
    [Amount]            [decimal](10, 2) NOT NULL,
    [ExpenseDate]              [date]          NOT NULL,
    [ExpenseCategoryID] [int]           NOT NULL,
    CONSTRAINT [PK_Expenses] PRIMARY KEY CLUSTERED ([ExpenseID] ASC)
);
GO

/* =====================================================================
   Default constraints
   ===================================================================== */

ALTER TABLE [dbo].[Attendance]      ADD CONSTRAINT [DF_Attendance_CheckInTime]          DEFAULT (GETDATE()) FOR [CheckInTime];
ALTER TABLE [dbo].[ExpenseCategory] ADD CONSTRAINT [DF_ExpenseCategory_IsActive]        DEFAULT ((1))       FOR [IsActive];
ALTER TABLE [dbo].[MembershipPlans] ADD CONSTRAINT [DF_MembershipPlans_IsActive]        DEFAULT ((1))       FOR [IsActive];
ALTER TABLE [dbo].[MembershipPlans] ADD CONSTRAINT [DF_MembershipPlans_RequiresTrainer] DEFAULT ((0))       FOR [RequiresTrainer];
ALTER TABLE [dbo].[Memberships]     ADD CONSTRAINT [DF_Memberships_Discount]            DEFAULT ((0))       FOR [Discount];
ALTER TABLE [dbo].[Memberships]     ADD CONSTRAINT [DF_Memberships_IsCancelled]         DEFAULT ((0))       FOR [IsCancelled];
ALTER TABLE [dbo].[Trainers]        ADD CONSTRAINT [DF_Trainers_IsActive]               DEFAULT ((1))       FOR [IsActive];
ALTER TABLE [dbo].[Users]           ADD CONSTRAINT [DF_Users_IsActive]                  DEFAULT ((1))       FOR [IsActive];
GO

/* =====================================================================
   Foreign keys
   ===================================================================== */

ALTER TABLE [dbo].[Members] WITH CHECK ADD CONSTRAINT [FK_Member_Person]
    FOREIGN KEY ([PersonID]) REFERENCES [dbo].[People] ([PersonID]);

ALTER TABLE [dbo].[Trainers] WITH CHECK ADD CONSTRAINT [FK_Trainer_Person]
    FOREIGN KEY ([PersonID]) REFERENCES [dbo].[People] ([PersonID]);

ALTER TABLE [dbo].[Users] WITH CHECK ADD CONSTRAINT [FK_Users_Person]
    FOREIGN KEY ([PersonID]) REFERENCES [dbo].[People] ([PersonID]);

ALTER TABLE [dbo].[Memberships] WITH CHECK ADD CONSTRAINT [FK_Membership_Member]
    FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Members] ([MemberID]);

ALTER TABLE [dbo].[Memberships] WITH CHECK ADD CONSTRAINT [FK_Membership_Plan]
    FOREIGN KEY ([MembershipPlanID]) REFERENCES [dbo].[MembershipPlans] ([MembershipPlanID]);

ALTER TABLE [dbo].[Memberships] WITH CHECK ADD CONSTRAINT [FK_Memberships_CreatedBy]
    FOREIGN KEY ([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID]);

ALTER TABLE [dbo].[Payments] WITH CHECK ADD CONSTRAINT [FK_Payment_Membership]
    FOREIGN KEY ([MembershipID]) REFERENCES [dbo].[Memberships] ([MembershipID]);

ALTER TABLE [dbo].[Payments] WITH CHECK ADD CONSTRAINT [FK_Payments_CreatedBy]
    FOREIGN KEY ([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID]);

ALTER TABLE [dbo].[Attendance] WITH CHECK ADD CONSTRAINT [FK_Attendance_Membership]
    FOREIGN KEY ([MembershipID]) REFERENCES [dbo].[Memberships] ([MembershipID]);

ALTER TABLE [dbo].[Attendance] WITH CHECK ADD CONSTRAINT [FK_Attendance_User]
    FOREIGN KEY ([CreatedByUserID]) REFERENCES [dbo].[Users] ([UserID]);

ALTER TABLE [dbo].[TrainerAssignment] WITH CHECK ADD CONSTRAINT [FK_Assignment_Member]
    FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Members] ([MemberID]);

ALTER TABLE [dbo].[TrainerAssignment] WITH CHECK ADD CONSTRAINT [FK_Assignment_Trainer]
    FOREIGN KEY ([TrainerID]) REFERENCES [dbo].[Trainers] ([TrainerID]);

ALTER TABLE [dbo].[Expenses] WITH CHECK ADD CONSTRAINT [FK_Expenses_Category]
    FOREIGN KEY ([ExpenseCategoryID]) REFERENCES [dbo].[ExpenseCategory] ([ExpenseCategoryID]);
GO

/* =====================================================================
   Check constraints (safety net for the business rules)
   ===================================================================== */

ALTER TABLE [dbo].[Memberships] ADD CONSTRAINT [CK_Memberships_Prices]
    CHECK ([Discount] >= 0 AND [Discount] <= [BasePrice] AND [TotalPrice] = [BasePrice] - [Discount]);

ALTER TABLE [dbo].[Memberships] ADD CONSTRAINT [CK_Memberships_Dates]
    CHECK ([EndDate] >= [StartDate]);

ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_Amount]
    CHECK ([Amount] > 0);
GO

/* =====================================================================
   Indexes (SQL Server does not index foreign key columns automatically)
   ===================================================================== */

CREATE NONCLUSTERED INDEX [IX_Memberships_MemberID] ON [dbo].[Memberships] ([MemberID]);
GO

/* =====================================================================
   Views
   CONCAT_WS skips NULL values, so a person without a second name still
   gets a full name.
   ===================================================================== */

CREATE OR ALTER VIEW [dbo].[Members_View] AS
SELECT
    m.MemberID,
    m.PersonID,
    CONCAT_WS(' ', p.FirstName, p.SecondName, p.LastName) AS FullName,
    p.DateOfBirth,
    CASE WHEN p.Gender = 'M' THEN 'Male' ELSE 'Female' END AS Gender,
    p.Phone,
    p.Address
FROM dbo.Members m
INNER JOIN dbo.People p ON m.PersonID = p.PersonID;
GO

CREATE OR ALTER VIEW [dbo].[Trainers_View] AS
SELECT
    t.TrainerID,
    CONCAT_WS(' ', p.FirstName, p.SecondName, p.LastName) AS FullName,
    t.Specialization,
    t.Salary,
    t.IsActive
FROM dbo.Trainers t
INNER JOIN dbo.People p ON t.PersonID = p.PersonID;
GO

CREATE OR ALTER VIEW [dbo].[Memberships_View] AS
SELECT
    m.MembershipID,
    mb.MemberID,
    CONCAT_WS(' ', p.FirstName, p.SecondName, p.LastName) AS FullName,
    mp.Name AS MembershipPlan,
    m.StartDate,
    m.EndDate,
    CASE
        WHEN m.IsCancelled = 1 THEN 'Cancelled'
        WHEN m.EndDate < CAST(GETDATE() AS DATE) THEN 'Expired'
        ELSE 'Active'
    END AS Status,
    m.CreatedByUserID
FROM dbo.Memberships m
INNER JOIN dbo.Members mb ON m.MemberID = mb.MemberID
INNER JOIN dbo.MembershipPlans mp ON m.MembershipPlanID = mp.MembershipPlanID
INNER JOIN dbo.People p ON mb.PersonID = p.PersonID;
GO

CREATE OR ALTER VIEW [dbo].[Users_View] AS
SELECT
    u.UserID,
    CONCAT_WS(' ', p.FirstName, p.SecondName, p.LastName) AS FullName,
    u.Username,
    p.Phone,
    CASE WHEN u.IsActive = 1 THEN 'Active' ELSE 'Not Active' END AS Status
FROM dbo.Users u
INNER JOIN dbo.People p ON u.PersonID = p.PersonID;
GO

CREATE OR ALTER VIEW [dbo].[Attendance_View] AS
SELECT
    a.AttendanceID,
    m.MemberID,
    CONCAT_WS(' ', p.FirstName, p.SecondName, p.LastName) AS FullName,
    a.MembershipID,
    CAST(a.CheckInTime AS time) AS CheckInTime,
    a.CheckInDate,
    a.CreatedByUserID
FROM dbo.Attendance a
INNER JOIN dbo.Memberships mb ON a.MembershipID = mb.MembershipID
INNER JOIN dbo.Members m ON m.MemberID = mb.MemberID
INNER JOIN dbo.People p ON p.PersonID = m.PersonID;
GO
