# SAP Crystal Reports Integration Guide (Visual Studio 2026 / SP40 64-Bit + MySQL 8)

This solution is pre-wired with a strongly-typed ADO.NET DataSet (`Reports\RecruitmentReportDataSet.xsd` and `RecruitmentReportDataSet.cs`) populated from **MySQL 8** via `ReportRepository` so you can design and bind `.rpt` templates cleanly without direct ODBC/database login prompts at runtime.

## 1. Prerequisites

1. **SAP Crystal Reports, Developer Version for Microsoft Visual Studio (SP40 or later, 64-bit runtime + VS integration)** installed on your Windows workstation.
2. Project build configuration set to **`x64`** (already configured as the default platform in `RecruitmentManagementSystem.sln` and `RecruitmentManagementSystem.csproj`).

## 2. Enabling Crystal Reports References

1. Open `RecruitmentManagementSystem\RecruitmentManagementSystem.csproj` (or use **Project -> Add Reference -> Assemblies -> Extensions** in Visual Studio 2026).
2. Add references to the four SP40 assemblies:
   - `CrystalDecisions.CrystalReports.Engine` (`13.0.4000.0`)
   - `CrystalDecisions.ReportSource` (`13.0.4000.0`)
   - `CrystalDecisions.Shared` (`13.0.4000.0`)
   - `CrystalDecisions.Windows.Forms` (`13.0.4000.0`)
3. Confirm `<Prefer32Bit>false</Prefer32Bit>` and `<PlatformTarget>x64</PlatformTarget>` remain active in Project Properties -> Build.

## 3. Creating `.rpt` Templates Bound to `RecruitmentReportDataSet.xsd`

1. Right-click the `Reports` folder in Solution Explorer -> **Add -> New Item -> Reporting -> Crystal Report**.
2. Name the report (for example, `VacancySummaryReport.rpt`) and choose **Using the Report Wizard -> Standard**.
3. In the **Available Data Sources** tree, expand **Project Data -> ADO.NET DataSets -> `RecruitmentManagementSystem.Reports.RecruitmentReportDataSet`**.
4. Select one of the four strongly-typed tables:
   - `VacancySummary`
   - `ApplicantPipeline`
   - `InterviewEvaluations`
   - `RecruitmentTraceability`
5. Drag fields into the Details section, add group headers/summaries as needed, and set the `.rpt` file's **Copy to Output Directory** property to **Copy if newer**.

## 4. Binding `RecruitmentReportDataSet` at Runtime

In `ReportsForm.cs`, `ReportRepository.BuildReportDataSet(fromDate, toDate)` returns a populated `RecruitmentReportDataSet` instance (`_latestDataSet`). Pass it directly to your `ReportDocument`:

```csharp
var rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
rpt.Load(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "VacancySummaryReport.rpt"));
rpt.SetDataSource(_latestDataSet);
crystalReportViewer1.ReportSource = rpt;
crystalReportViewer1.Refresh();
```
