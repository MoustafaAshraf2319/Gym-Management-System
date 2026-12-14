# Gym Management System

A desktop application for running a gym: members, membership plans, memberships with payments, users, and daily attendance. Built with **C#, WinForms, ADO.NET and SQL Server** using a **3-tier architecture**.

## Screenshots

### 1. Login
![Login Screen](Screenshots/login.png)

### 2. Members List
![Members List](Screenshots/members_list.png)

### 3. Add Membership & Payment
| Membership Info | Payment Step |
| :---: | :---: |
| ![Add Membership](Screenshots/add_membership.png) | ![Membership Payment](Screenshots/membership_payment.png) |

### 4. Daily Attendance Check-In
![Attendance Check-In](Screenshots/attendance_checkin.png)

## Features

- **Authentication and users**: login with an active-account check, "remember username", change password, add/update users, and activate/deactivate users (no hard deletes, so history stays intact). Passwords are stored hashed.
- **Members**: searchable and filterable list, person details, edit personal info, delete.
- **Membership plans**: price, duration in months, active/inactive.
- **Memberships**: issue a membership for a new or existing person (the member record is created on the first membership), apply a discount, auto-calculated expiration date, and a payment step (cash or card, paid in full).
- **Payments**: payments list and payment details.
- **Attendance**: check-in by member ID with validation (active membership, once per day) and an attendance log.
- **Audit trail**: every membership and payment records the user who created it.

## Architecture

```
Presentation (WinForms)  ->  Business Layer  ->  Data Access Layer  ->  SQL Server
Gym_Management_System        GymBusinessLayer    GymDataAccessLayer     ADO.NET
```

- **Presentation**: forms and user controls only; input validation for a good user experience.
- **Business layer**: entities (`clsMember`, `clsMembership`, `clsPayment`, `clsUser`, `clsAttendance`, ...) and the business rules.
- **Data access layer**: ADO.NET with parameterized queries, one class per table.

## Key design decisions

- **Person + role tables.** `People` holds personal data; `Member` and `Users` reference it, so one person can have several roles without duplicated data.
- **Price snapshot.** A membership stores `BasePrice`, `Discount` and `TotalPrice` at the time of purchase, so later changes to a plan's price never rewrite history.
- **Rules live in the business layer, not only in the UI.** Discount cannot exceed the plan price, payment must match the total, and a person can hold only one active membership at a time.
- **Database constraints as a safety net.** For example, a unique constraint allows only one check-in per membership per day.
- **Deactivate instead of delete.** Users who created memberships or payments cannot be removed without breaking the audit trail, so they are deactivated.
- **Derived values are computed, not stored.** For example, the remaining balance and whether a membership is currently active come from the data.

## Tech stack

C#, .NET (WinForms), ADO.NET, SQL Server

## Getting started

**Prerequisites:** Visual Studio and SQL Server.

1. Clone the repository:
   ```bash
   git clone https://github.com/MoustafaAshraf2319/Gym-Management-System.git
   ```
2. Create the database by running the scripts in the `Database/` folder in order (`001_...`, `002_...`, ...).
3. Set your connection string in `clsDataAccessSettings` (in `GymDataAccessLayer`).
4. Open the solution in Visual Studio, set `Gym_Management_System` as the startup project, and run.
5. Sign in with the default account: `TODO: username / password` (created by the seed script).

## Roadmap

- [ ] Issue memberships atomically (membership, member and payment in a single database transaction)
- [ ] Trainers management and trainer assignment on memberships
- [ ] Expenses and a revenue summary
- [ ] ASP.NET Core Web API on top of the existing business layer
- [ ] Role-based permissions

## Known limitations

- Payments are recorded in full; installments are not supported.
- Payment methods are recorded only (no payment gateway).
- All users currently have the same permissions.

## Author

Moustafa Ashraf ([@MoustafaAshraf2319](https://github.com/MoustafaAshraf2319))
