# KickBlast Judo Management System (C# WinForms + SQL Server)

A 3-tier **Sports Club & Judo Academy Management System** built with **C# (.NET Windows Forms)** and **Microsoft SQL Server**, featuring clean separation between UI forms, business service classes, and a parameterized SQL data-access layer.

> **Author:** Thangavel Thaparithan · **ZYNOR CREATION**
> *Note: This repository features the cleanest 3-tier service-oriented architecture of the system. Alternate WinForms UI designs and custom theme editions were also developed.*

---

## Features

- **Role-Based Authentication & Dashboard:** Secure operator login (`frmLogin`) and academy overview (`frmDashboard`).
- **Athlete & Weight Category Management:** Full CRUD for registered athletes (`frmAthleteManagement`) and competition weight classes (`frmWeightCategories`).
- **Training Plans & Private Coaching:** Manage training tiers (`frmTrainingPlans`) and private coaching sessions (`frmCoaching`).
- **Competitions & Entries:** Organize tournaments (`frmCompetitions`) and track athlete participation (`frmCompetitionEntry`).
- **Automated Fee Calculation & Reports:** Monthly fee calculator comparing training tier, private coaching hours, competition fees, and weight category targets (`frmFeeCalculation`, `frmFeeSummary`, `frmReports`).
- **Clean 3-Tier Architecture:**
  - `Classes/` — 10 dedicated service classes (`AthleteService`, `CoachingService`, `CompetitionService`, `CompetitionEntryService`, `FeeCalculationService`, `FeeSummaryService`, `LoginService`, `ReportService`, `TrainingPlanService`, `WeightCategoryService`).
  - `DataAccess/` — Centralized parameterized SQL Server helper (`DatabaseHelper`).
  - `forms/` — 11 WinForms screens.

---

## Setup & Running

1. **Initialize the SQL Server Database:**
   Execute [`KickBlastJudomanagement.sql`](KickBlastJudomanagement.sql) in SQL Server Management Studio (SSMS) to create `KickBlastJudoDB_01` and all tables.
2. **Configure Database Connection:**
   By default, `DatabaseHelper` connects to `.\SQLEXPRESS` (`KickBlastJudoDB_01`) with Windows Authentication. You can override the connection string via the `KICKBLAST_DB_CONNECTION` environment variable.
3. **Build & Run:**
   Open `KickBlastJudoManagementSystem.slnx` (or `KickBlastJudoManagementSystem/KickBlastJudoManagementSystem.csproj`) in Visual Studio and run.
