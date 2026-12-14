/* =====================================================================
   Gym Management System - seed data
   Run after 001_schema.sql.

   Creates a demo admin account and a few sample membership plans so the
   application can be used right after cloning.

   Before running: replace <PASTE_HASH_HERE> with the stored hash of the
   demo password (create a demo user from the application, then copy the
   value of the Password column from the Users table).
   ===================================================================== */

USE [GymDB];
GO

DECLARE @AdminPersonID INT;

INSERT INTO dbo.People (FirstName, SecondName, LastName, DateOfBirth, Phone, Gender, Address)
VALUES (N'System', NULL, N'Admin', '1990-01-01', N'0000000000', 'M', N'N/A');

SET @AdminPersonID = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, Password, PersonID, IsActive)
VALUES (N'admin', N'<PASTE_HASH_HERE>', @AdminPersonID, 1);

INSERT INTO dbo.MembershipPlans (Name, DurationInMonths, Price, Description, IsActive, RequiresTrainer)
VALUES
    (N'Monthly',   1,  300.00, N'One month access',     1, 0),
    (N'Quarterly', 3,  800.00, N'Three months access',  1, 0),
    (N'Annual',    12, 2800.00, N'Twelve months access', 1, 0);
GO
