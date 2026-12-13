using System;
using MySql.Data.MySqlClient;
using RecruitmentManagementSystem.Reports;

namespace RecruitmentManagementSystem.Data
{
    public class ReportRepository
    {
        public RecruitmentReportDataSet BuildReportDataSet(DateTime fromDate, DateTime toDate)
        {
            var ds = new RecruitmentReportDataSet();
            DateTime start = fromDate.Date;
            DateTime endExclusive = toDate.Date.AddDays(1);

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                // 1. Vacancy Summary
                const string vacSql = @"
                    SELECT v.VacancyCode, v.JobTitle, d.DepartmentName, v.Location,
                           v.OpeningsCount, v.FilledCount,
                           (SELECT COUNT(*) FROM JobApplications ja WHERE ja.VacancyId = v.VacancyId) AS TotalApplicants,
                           v.Status, v.PostedDate
                    FROM JobVacancies v
                    INNER JOIN Departments d ON v.DepartmentId = d.DepartmentId
                    WHERE v.PostedDate >= @Start AND v.PostedDate < @End
                    ORDER BY v.PostedDate DESC;";

                using (var cmd = new MySqlCommand(vacSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start);
                    cmd.Parameters.AddWithValue("@End", endExclusive);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ds.VacancySummary.Rows.Add(
                                r["VacancyCode"].ToString(),
                                r["JobTitle"].ToString(),
                                r["DepartmentName"].ToString(),
                                r["Location"].ToString(),
                                Convert.ToInt32(r["OpeningsCount"]),
                                Convert.ToInt32(r["FilledCount"]),
                                Convert.ToInt32(r["TotalApplicants"]),
                                r["Status"].ToString(),
                                Convert.ToDateTime(r["PostedDate"])
                            );
                        }
                    }
                }

                // 2. Applicant Pipeline
                const string appSql = @"
                    SELECT ja.ApplicationCode, CONCAT(a.FirstName, ' ', a.LastName) AS ApplicantName, a.Email,
                           v.JobTitle, d.DepartmentName, ja.CurrentStage, ja.OverallStatus,
                           IFNULL(ja.ExpectedSalary, 0) AS ExpectedSalary, ja.AppliedDate
                    FROM JobApplications ja
                    INNER JOIN Applicants a ON ja.ApplicantId = a.ApplicantId
                    INNER JOIN JobVacancies v ON ja.VacancyId = v.VacancyId
                    INNER JOIN Departments d ON v.DepartmentId = d.DepartmentId
                    WHERE ja.AppliedDate >= @Start AND ja.AppliedDate < @End
                    ORDER BY ja.AppliedDate DESC;";

                using (var cmd = new MySqlCommand(appSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start);
                    cmd.Parameters.AddWithValue("@End", endExclusive);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ds.ApplicantPipeline.Rows.Add(
                                r["ApplicationCode"].ToString(),
                                r["ApplicantName"].ToString(),
                                r["Email"].ToString(),
                                r["JobTitle"].ToString(),
                                r["DepartmentName"].ToString(),
                                r["CurrentStage"].ToString(),
                                r["OverallStatus"].ToString(),
                                Convert.ToDecimal(r["ExpectedSalary"]),
                                Convert.ToDateTime(r["AppliedDate"])
                            );
                        }
                    }
                }

                // 3. Interview Evaluations
                const string evalSql = @"
                    SELECT ja.ApplicationCode, CONCAT(a.FirstName, ' ', a.LastName) AS ApplicantName, v.JobTitle,
                           e.TechnicalRating, e.CommunicationRating, e.CultureFitRating, e.ProblemSolvingRating,
                           ROUND((e.TechnicalRating + e.CommunicationRating + e.CultureFitRating + e.ProblemSolvingRating) / 4.0, 2) AS CompositeScore,
                           e.Recommendation, e.EvaluatedDate
                    FROM ApplicantEvaluations e
                    INNER JOIN JobApplications ja ON e.ApplicationId = ja.ApplicationId
                    INNER JOIN Applicants a ON ja.ApplicantId = a.ApplicantId
                    INNER JOIN JobVacancies v ON ja.VacancyId = v.VacancyId
                    WHERE e.EvaluatedDate >= @Start AND e.EvaluatedDate < @End
                    ORDER BY e.EvaluatedDate DESC;";

                using (var cmd = new MySqlCommand(evalSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start);
                    cmd.Parameters.AddWithValue("@End", endExclusive);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ds.InterviewEvaluations.Rows.Add(
                                r["ApplicationCode"].ToString(),
                                r["ApplicantName"].ToString(),
                                r["JobTitle"].ToString(),
                                Convert.ToInt32(r["TechnicalRating"]),
                                Convert.ToInt32(r["CommunicationRating"]),
                                Convert.ToInt32(r["CultureFitRating"]),
                                Convert.ToInt32(r["ProblemSolvingRating"]),
                                Convert.ToDecimal(r["CompositeScore"]),
                                r["Recommendation"].ToString(),
                                Convert.ToDateTime(r["EvaluatedDate"])
                            );
                        }
                    }
                }

                // 4. Recruitment Traceability Matrix
                const string histSql = @"
                    SELECT h.HistoryId, v.VacancyCode, v.JobTitle,
                           IFNULL(CONCAT(a.FirstName, ' ', a.LastName), '-') AS ApplicantName,
                           h.ActionType, IFNULL(h.FromStage, '-') AS FromStage, h.ToStage,
                           IFNULL(h.OfferedSalary, 0) AS OfferedSalary,
                           u.FullName AS PerformedBy, h.PerformedAt, IFNULL(h.Notes, '') AS Notes
                    FROM RecruitmentHistory h
                    INNER JOIN JobVacancies v ON h.VacancyId = v.VacancyId
                    LEFT JOIN Applicants a ON h.ApplicantId = a.ApplicantId
                    INNER JOIN Users u ON h.PerformedBy = u.UserId
                    WHERE h.PerformedAt >= @Start AND h.PerformedAt < @End
                    ORDER BY h.PerformedAt DESC;";

                using (var cmd = new MySqlCommand(histSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start);
                    cmd.Parameters.AddWithValue("@End", endExclusive);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ds.RecruitmentTraceability.Rows.Add(
                                Convert.ToInt32(r["HistoryId"]),
                                r["VacancyCode"].ToString(),
                                r["JobTitle"].ToString(),
                                r["ApplicantName"].ToString(),
                                r["ActionType"].ToString(),
                                r["FromStage"].ToString(),
                                r["ToStage"].ToString(),
                                Convert.ToDecimal(r["OfferedSalary"]),
                                r["PerformedBy"].ToString(),
                                Convert.ToDateTime(r["PerformedAt"]),
                                r["Notes"].ToString()
                            );
                        }
                    }
                }
            }

            return ds;
        }
    }
}
