# Recruitment Management System — Visual Studio 2026 Solution (MySQL 8 + WinForms Designer Ready)

A complete, layered C# WinForms (.NET Framework 4.8, `x64`) recruitment and applicant tracking system built for **Visual Studio 2026**, backed by **MySQL 8.0+ / MySQL Workbench** (`localhost:3306`) and strongly-typed **SAP Crystal Reports** data binding.

## What Was Fixed & Upgraded

1. **100% Visual Studio 2026 WinForms Designer Support (`VSCodeDomParser` Safe)**:
   - Every form (`LoginForm`, `MainForm`, `DashboardForm`, `VacanciesForm`, `ApplicantsForm`, `ApplicationsForm`, `ScreeningForm`, `InterviewsForm`, `EvaluationsForm`, `HiringDecisionsForm`, `RecruitmentHistoryForm`, `ReportsForm`) is split into a standard `FormName.Designer.cs` + `FormName.cs` `partial class` pair.
   - `InitializeComponent()` uses strictly CodeDOM-compliant syntax with parameterless design-time constructors and `UiTheme.IsDesignMode(this)` guards so every form opens cleanly in the Visual Studio Designer (`Shift+F7`).
2. **MySQL 8 / MySQL Workbench Backend (`MySql.Data` 9.1.0)**:
   - Configured with NuGet `PackageReference` (`MySql.Data`) in `RecruitmentManagementSystem.csproj`.
   - Normalized 10-table MySQL schema (`Database/01_CreateDatabaseAndTables.sql`) and seed data (`Database/02_SeedSampleData.sql`) compatible with both **MySQL Workbench** and automatic first-run initialization (`DbConnectionFactory.EnsureDatabaseInitialized()`).
3. **Clean Light-Neutral Apple-Inspired UI/UX**:
   - Soft alabaster canvas (`#F5F5F7`), frosted light navigation sidebar (`#FBFBFD`) with tinted blue selection states (`#E8F2FF` / `#0066CC`), crisp white elevated cards with `1px` `#E5E5EA` hairline borders, and color-coded status badges across all data grids.

## Quick Start in Visual Studio 2026 & MySQL Workbench

1. Extract this archive and open `RecruitmentManagementSystem.sln` in **Visual Studio 2026**.
2. Confirm the active solution platform is set to **`x64`** (required for 64-bit SAP Crystal Reports SP40 compatibility).
3. Ensure your local **MySQL Server** (`localhost:3306`) is running (accessible in **MySQL Workbench**).
   - If your MySQL `root` user has a password, update `Pwd=;` in `RecruitmentManagementSystem/App.config` (`RecruitmentDb` and `ServerDb` connection strings).
   - Optionally, open `Database/01_CreateDatabaseAndTables.sql` and `Database/02_SeedSampleData.sql` in **MySQL Workbench** and execute them (`Ctrl+Shift+Enter`), or simply press **F5** in Visual Studio 2026 to let `DbConnectionFactory` create `recruitment_management_db` and seed all 10 tables automatically.
4. Sign in using the default recruiter account:
   - **Username:** `recruiter`
   - **Password:** `Recruiter@2026`
