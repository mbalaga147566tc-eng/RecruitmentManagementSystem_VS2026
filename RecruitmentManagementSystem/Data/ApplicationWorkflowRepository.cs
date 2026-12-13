using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Data
{
    public class ApplicationWorkflowRepository
    {
        public DashboardMetrics GetDashboardMetrics()
        {
            var m = new DashboardMetrics();
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM JobVacancies WHERE Status = 'Open') AS OpenVacancies,
                    (SELECT IFNULL(SUM(OpeningsCount - FilledCount), 0) FROM JobVacancies WHERE Status = 'Open') AS TotalOpenings,
                    (SELECT COUNT(*) FROM JobApplications WHERE OverallStatus = 'Active') AS ActiveApplications,
                    (SELECT COUNT(*) FROM Interviews WHERE Status IN ('Scheduled', 'Rescheduled')) AS UpcomingInterviews,
                    (SELECT COUNT(*) FROM JobApplications WHERE CurrentStage = 'Offer') AS PendingOffers,
                    (SELECT COUNT(*) FROM JobApplications WHERE CurrentStage = 'Hired') AS TotalHired;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    m.OpenVacancies = Convert.ToInt32(reader["OpenVacancies"]);
                    m.TotalOpenings = Convert.ToInt32(reader["TotalOpenings"]);
                    m.ActiveApplications = Convert.ToInt32(reader["ActiveApplications"]);
                    m.UpcomingInterviews = Convert.ToInt32(reader["UpcomingInterviews"]);
                    m.PendingOffers = Convert.ToInt32(reader["PendingOffers"]);
                    m.TotalHired = Convert.ToInt32(reader["TotalHired"]);
                }
            }
            return m;
        }

        public List<JobApplication> GetApplications(string stageFilter = null)
        {
            var list = new List<JobApplication>();
            const string sql = @"
                SELECT ja.ApplicationId, ja.ApplicationCode, ja.VacancyId, v.VacancyCode, v.JobTitle, d.DepartmentName,
                       ja.ApplicantId, a.ApplicantCode, CONCAT(a.FirstName, ' ', a.LastName) AS ApplicantName, a.Email AS ApplicantEmail,
                       ja.AppliedDate, ja.SourceChannel, ja.CurrentStage, ja.OverallStatus, ja.ExpectedSalary,
                       ja.AssignedRecruiterId, ja.LastUpdated
                FROM JobApplications ja
                INNER JOIN JobVacancies v ON ja.VacancyId = v.VacancyId
                INNER JOIN Departments d ON v.DepartmentId = d.DepartmentId
                INNER JOIN Applicants a ON ja.ApplicantId = a.ApplicantId
                WHERE (@Stage IS NULL OR ja.CurrentStage = @Stage)
                ORDER BY ja.LastUpdated DESC, ja.ApplicationId DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Stage", string.IsNullOrWhiteSpace(stageFilter) || stageFilter == "All" ? (object)DBNull.Value : stageFilter);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new JobApplication
                        {
                            ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                            ApplicationCode = reader["ApplicationCode"].ToString(),
                            VacancyId = Convert.ToInt32(reader["VacancyId"]),
                            VacancyCode = reader["VacancyCode"].ToString(),
                            JobTitle = reader["JobTitle"].ToString(),
                            DepartmentName = reader["DepartmentName"].ToString(),
                            ApplicantId = Convert.ToInt32(reader["ApplicantId"]),
                            ApplicantCode = reader["ApplicantCode"].ToString(),
                            ApplicantName = reader["ApplicantName"].ToString(),
                            ApplicantEmail = reader["ApplicantEmail"].ToString(),
                            AppliedDate = Convert.ToDateTime(reader["AppliedDate"]),
                            SourceChannel = reader["SourceChannel"].ToString(),
                            CurrentStage = reader["CurrentStage"].ToString(),
                            OverallStatus = reader["OverallStatus"].ToString(),
                            ExpectedSalary = reader["ExpectedSalary"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["ExpectedSalary"]),
                            AssignedRecruiterId = Convert.ToInt32(reader["AssignedRecruiterId"]),
                            LastUpdated = Convert.ToDateTime(reader["LastUpdated"])
                        });
                    }
                }
            }
            return list;
        }

        public int SubmitApplication(JobApplication app, int userId)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    const string sql = @"
                        INSERT INTO JobApplications
                            (ApplicationCode, VacancyId, ApplicantId, AppliedDate, SourceChannel, CurrentStage, OverallStatus, ExpectedSalary, AssignedRecruiterId, LastUpdated)
                        VALUES
                            (@ApplicationCode, @VacancyId, @ApplicantId, @AppliedDate, @SourceChannel, 'Applied', 'Active', @ExpectedSalary, @AssignedRecruiterId, UTC_TIMESTAMP());
                        SELECT LAST_INSERT_ID();";

                    int appId;
                    using (var cmd = new MySqlCommand(sql, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@ApplicationCode", app.ApplicationCode.Trim());
                        cmd.Parameters.AddWithValue("@VacancyId", app.VacancyId);
                        cmd.Parameters.AddWithValue("@ApplicantId", app.ApplicantId);
                        cmd.Parameters.AddWithValue("@AppliedDate", app.AppliedDate.Date);
                        cmd.Parameters.AddWithValue("@SourceChannel", app.SourceChannel);
                        cmd.Parameters.AddWithValue("@ExpectedSalary", app.ExpectedSalary.HasValue ? (object)app.ExpectedSalary.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@AssignedRecruiterId", userId);
                        appId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    LogHistory(conn, tx, appId, app.VacancyId, app.ApplicantId, "Application Submitted", null, "Applied", null, null, userId,
                        "Application " + app.ApplicationCode + " submitted via " + app.SourceChannel + ".");

                    tx.Commit();
                    return appId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public List<ApplicationScreening> GetScreenings()
        {
            var list = new List<ApplicationScreening>();
            const string sql = @"
                SELECT s.ScreeningId, s.ApplicationId, ja.ApplicationCode, CONCAT(a.FirstName, ' ', a.LastName) AS ApplicantName,
                       v.JobTitle, s.ScreenedBy, u.FullName AS ScreenedByName, s.ScreenedDate,
                       s.QualificationScore, s.ExperienceScore, s.SkillsMatchScore, s.Remarks, s.Decision
                FROM ApplicationScreenings s
                INNER JOIN JobApplications ja ON s.ApplicationId = ja.ApplicationId
                INNER JOIN Applicants a ON ja.ApplicantId = a.ApplicantId
                INNER JOIN JobVacancies v ON ja.VacancyId = v.VacancyId
                INNER JOIN Users u ON s.ScreenedBy = u.UserId
                ORDER BY s.ScreenedDate DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new ApplicationScreening
                    {
                        ScreeningId = Convert.ToInt32(reader["ScreeningId"]),
                        ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                        ApplicationCode = reader["ApplicationCode"].ToString(),
                        ApplicantName = reader["ApplicantName"].ToString(),
                        JobTitle = reader["JobTitle"].ToString(),
                        ScreenedBy = Convert.ToInt32(reader["ScreenedBy"]),
                        ScreenedByName = reader["ScreenedByName"].ToString(),
                        ScreenedDate = Convert.ToDateTime(reader["ScreenedDate"]),
                        QualificationScore = Convert.ToInt32(reader["QualificationScore"]),
                        ExperienceScore = Convert.ToInt32(reader["ExperienceScore"]),
                        SkillsMatchScore = Convert.ToInt32(reader["SkillsMatchScore"]),
                        Remarks = reader["Remarks"] == DBNull.Value ? string.Empty : reader["Remarks"].ToString(),
                        Decision = reader["Decision"].ToString()
                    });
                }
            }
            return list;
        }

        public void RecordScreening(ApplicationScreening screening, int userId)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    var appInfo = LoadApplicationCore(conn, tx, screening.ApplicationId);

                    const string insertSql = @"
                        INSERT INTO ApplicationScreenings
                            (ApplicationId, ScreenedBy, ScreenedDate, QualificationScore, ExperienceScore, SkillsMatchScore, Remarks, Decision)
                        VALUES
                            (@ApplicationId, @ScreenedBy, UTC_TIMESTAMP(), @QualificationScore, @ExperienceScore, @SkillsMatchScore, @Remarks, @Decision);";

                    using (var cmd = new MySqlCommand(insertSql, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@ApplicationId", screening.ApplicationId);
                        cmd.Parameters.AddWithValue("@ScreenedBy", userId);
                        cmd.Parameters.AddWithValue("@QualificationScore", screening.QualificationScore);
                        cmd.Parameters.AddWithValue("@ExperienceScore", screening.ExperienceScore);
                        cmd.Parameters.AddWithValue("@SkillsMatchScore", screening.SkillsMatchScore);
                        cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(screening.Remarks) ? (object)DBNull.Value : screening.Remarks.Trim());
                        cmd.Parameters.AddWithValue("@Decision", screening.Decision);
                        cmd.ExecuteNonQuery();
                    }

                    string nextStage = screening.Decision == "Rejected" ? "Rejected" : "Screening";
                    string nextStatus = screening.Decision == "Rejected" ? "Rejected" : "Active";
                    UpdateApplicationStage(conn, tx, screening.ApplicationId, nextStage, nextStatus);

                    LogHistory(conn, tx, screening.ApplicationId, appInfo.VacancyId, appInfo.ApplicantId,
                        "Screening " + screening.Decision, appInfo.CurrentStage, nextStage, null, null, userId,
                        "Avg Score: " + screening.AverageScore + "%. " + (screening.Remarks ?? string.Empty));

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public List<Interview> GetInterviews()
        {
            var list = new List<Interview>();
            const string sql = @"
                SELECT i.InterviewId, i.ApplicationId, ja.ApplicationCode, CONCAT(a.FirstName, ' ', a.LastName) AS ApplicantName,
                       v.JobTitle, i.RoundNumber, i.InterviewType, i.ScheduledDate, i.DurationMinutes,
                       i.LocationOrLink, i.InterviewerName, i.Status, i.Notes
                FROM Interviews i
                INNER JOIN JobApplications ja ON i.ApplicationId = ja.ApplicationId
                INNER JOIN Applicants a ON ja.ApplicantId = a.ApplicantId
                INNER JOIN JobVacancies v ON ja.VacancyId = v.VacancyId
                ORDER BY i.ScheduledDate DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Interview
                    {
                        InterviewId = Convert.ToInt32(reader["InterviewId"]),
                        ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                        ApplicationCode = reader["ApplicationCode"].ToString(),
                        ApplicantName = reader["ApplicantName"].ToString(),
                        JobTitle = reader["JobTitle"].ToString(),
                        RoundNumber = Convert.ToInt32(reader["RoundNumber"]),
                        InterviewType = reader["InterviewType"].ToString(),
                        ScheduledDate = Convert.ToDateTime(reader["ScheduledDate"]),
                        DurationMinutes = Convert.ToInt32(reader["DurationMinutes"]),
                        LocationOrLink = reader["LocationOrLink"].ToString(),
                        InterviewerName = reader["InterviewerName"].ToString(),
                        Status = reader["Status"].ToString(),
                        Notes = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString()
                    });
                }
            }
            return list;
        }

        public void ScheduleInterview(Interview interview, int userId)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    var appInfo = LoadApplicationCore(conn, tx, interview.ApplicationId);

                    const string sql = @"
                        INSERT INTO Interviews
                            (ApplicationId, RoundNumber, InterviewType, ScheduledDate, DurationMinutes, LocationOrLink, InterviewerName, Status, Notes)
                        VALUES
                            (@ApplicationId, @RoundNumber, @InterviewType, @ScheduledDate, @DurationMinutes, @LocationOrLink, @InterviewerName, @Status, @Notes);";

                    using (var cmd = new MySqlCommand(sql, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@ApplicationId", interview.ApplicationId);
                        cmd.Parameters.AddWithValue("@RoundNumber", interview.RoundNumber);
                        cmd.Parameters.AddWithValue("@InterviewType", interview.InterviewType);
                        cmd.Parameters.AddWithValue("@ScheduledDate", interview.ScheduledDate);
                        cmd.Parameters.AddWithValue("@DurationMinutes", interview.DurationMinutes);
                        cmd.Parameters.AddWithValue("@LocationOrLink", interview.LocationOrLink.Trim());
                        cmd.Parameters.AddWithValue("@InterviewerName", interview.InterviewerName.Trim());
                        cmd.Parameters.AddWithValue("@Status", interview.Status);
                        cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(interview.Notes) ? (object)DBNull.Value : interview.Notes.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    UpdateApplicationStage(conn, tx, interview.ApplicationId, "Interview", "Active");
                    LogHistory(conn, tx, interview.ApplicationId, appInfo.VacancyId, appInfo.ApplicantId,
                        "Interview Scheduled", appInfo.CurrentStage, "Interview", null, null, userId,
                        "Round " + interview.RoundNumber + " (" + interview.InterviewType + ") on " + interview.ScheduledDate.ToString("yyyy-MM-dd HH:mm") + " with " + interview.InterviewerName);

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public void UpdateInterviewStatus(int interviewId, string newStatus, int userId)
        {
            const string sql = "UPDATE Interviews SET Status = @Status WHERE InterviewId = @InterviewId;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@InterviewId", interviewId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<ApplicantEvaluation> GetEvaluations()
        {
            var list = new List<ApplicantEvaluation>();
            const string sql = @"
                SELECT e.EvaluationId, e.ApplicationId, ja.ApplicationCode, CONCAT(a.FirstName, ' ', a.LastName) AS ApplicantName,
                       v.JobTitle, e.InterviewId, e.EvaluatedBy, u.FullName AS EvaluatedByName, e.EvaluatedDate,
                       e.TechnicalRating, e.CommunicationRating, e.CultureFitRating, e.ProblemSolvingRating,
                       e.Recommendation, e.Comments
                FROM ApplicantEvaluations e
                INNER JOIN JobApplications ja ON e.ApplicationId = ja.ApplicationId
                INNER JOIN Applicants a ON ja.ApplicantId = a.ApplicantId
                INNER JOIN JobVacancies v ON ja.VacancyId = v.VacancyId
                INNER JOIN Users u ON e.EvaluatedBy = u.UserId
                ORDER BY e.EvaluatedDate DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new ApplicantEvaluation
                    {
                        EvaluationId = Convert.ToInt32(reader["EvaluationId"]),
                        ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                        ApplicationCode = reader["ApplicationCode"].ToString(),
                        ApplicantName = reader["ApplicantName"].ToString(),
                        JobTitle = reader["JobTitle"].ToString(),
                        InterviewId = reader["InterviewId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["InterviewId"]),
                        EvaluatedBy = Convert.ToInt32(reader["EvaluatedBy"]),
                        EvaluatedByName = reader["EvaluatedByName"].ToString(),
                        EvaluatedDate = Convert.ToDateTime(reader["EvaluatedDate"]),
                        TechnicalRating = Convert.ToInt32(reader["TechnicalRating"]),
                        CommunicationRating = Convert.ToInt32(reader["CommunicationRating"]),
                        CultureFitRating = Convert.ToInt32(reader["CultureFitRating"]),
                        ProblemSolvingRating = Convert.ToInt32(reader["ProblemSolvingRating"]),
                        Recommendation = reader["Recommendation"].ToString(),
                        Comments = reader["Comments"] == DBNull.Value ? string.Empty : reader["Comments"].ToString()
                    });
                }
            }
            return list;
        }

        public void RecordEvaluation(ApplicantEvaluation eval, int userId)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    var appInfo = LoadApplicationCore(conn, tx, eval.ApplicationId);

                    const string sql = @"
                        INSERT INTO ApplicantEvaluations
                            (ApplicationId, InterviewId, EvaluatedBy, EvaluatedDate, TechnicalRating, CommunicationRating, CultureFitRating, ProblemSolvingRating, Recommendation, Comments)
                        VALUES
                            (@ApplicationId, @InterviewId, @EvaluatedBy, UTC_TIMESTAMP(), @TechnicalRating, @CommunicationRating, @CultureFitRating, @ProblemSolvingRating, @Recommendation, @Comments);";

                    using (var cmd = new MySqlCommand(sql, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@ApplicationId", eval.ApplicationId);
                        cmd.Parameters.AddWithValue("@InterviewId", eval.InterviewId.HasValue ? (object)eval.InterviewId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@EvaluatedBy", userId);
                        cmd.Parameters.AddWithValue("@TechnicalRating", eval.TechnicalRating);
                        cmd.Parameters.AddWithValue("@CommunicationRating", eval.CommunicationRating);
                        cmd.Parameters.AddWithValue("@CultureFitRating", eval.CultureFitRating);
                        cmd.Parameters.AddWithValue("@ProblemSolvingRating", eval.ProblemSolvingRating);
                        cmd.Parameters.AddWithValue("@Recommendation", eval.Recommendation);
                        cmd.Parameters.AddWithValue("@Comments", string.IsNullOrWhiteSpace(eval.Comments) ? (object)DBNull.Value : eval.Comments.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    if (eval.InterviewId.HasValue)
                    {
                        using (var cmdInt = new MySqlCommand("UPDATE Interviews SET Status = 'Completed' WHERE InterviewId = @Id;", conn, tx))
                        {
                            cmdInt.Parameters.AddWithValue("@Id", eval.InterviewId.Value);
                            cmdInt.ExecuteNonQuery();
                        }
                    }

                    UpdateApplicationStage(conn, tx, eval.ApplicationId, "Evaluation", "Active");
                    LogHistory(conn, tx, eval.ApplicationId, appInfo.VacancyId, appInfo.ApplicantId,
                        "Evaluation Recorded", appInfo.CurrentStage, "Evaluation", null, null, userId,
                        "Recommendation: " + eval.Recommendation + " (" + eval.CompositeScore + "/5.00). " + (eval.Comments ?? string.Empty));

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public void RecordHiringDecision(int applicationId, string outcomeStage, decimal? offeredSalary, DateTime? startDate, string notes, int userId)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    var appInfo = LoadApplicationCore(conn, tx, applicationId);
                    string overallStatus = outcomeStage == "Hired" ? "Hired"
                        : (outcomeStage == "Rejected" ? "Rejected"
                        : (outcomeStage == "Withdrawn" ? "Withdrawn" : "Active"));

                    UpdateApplicationStage(conn, tx, applicationId, outcomeStage, overallStatus);

                    if (outcomeStage == "Hired" && appInfo.CurrentStage != "Hired")
                    {
                        const string updateVacancySql = @"
                            UPDATE JobVacancies
                            SET FilledCount = FilledCount + 1,
                                Status = CASE WHEN (FilledCount + 1) >= OpeningsCount THEN 'Filled' ELSE Status END
                            WHERE VacancyId = @VacancyId;";

                        using (var cmdVac = new MySqlCommand(updateVacancySql, conn, tx))
                        {
                            cmdVac.Parameters.AddWithValue("@VacancyId", appInfo.VacancyId);
                            cmdVac.ExecuteNonQuery();
                        }
                    }

                    LogHistory(conn, tx, applicationId, appInfo.VacancyId, appInfo.ApplicantId,
                        "Hiring Decision: " + outcomeStage, appInfo.CurrentStage, outcomeStage, offeredSalary, startDate, userId, notes);

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public List<RecruitmentHistoryEntry> GetRecruitmentHistory(string searchFilter = null)
        {
            var list = new List<RecruitmentHistoryEntry>();
            const string sql = @"
                SELECT h.HistoryId, h.ApplicationId, ja.ApplicationCode, h.VacancyId, v.VacancyCode, v.JobTitle,
                       h.ApplicantId, IFNULL(CONCAT(a.FirstName, ' ', a.LastName), '-') AS ApplicantName,
                       h.ActionType, h.FromStage, h.ToStage, h.OfferedSalary, h.ProposedStartDate,
                       h.PerformedBy, u.FullName AS PerformedByName, h.PerformedAt, h.Notes
                FROM RecruitmentHistory h
                LEFT JOIN JobApplications ja ON h.ApplicationId = ja.ApplicationId
                INNER JOIN JobVacancies v ON h.VacancyId = v.VacancyId
                LEFT JOIN Applicants a ON h.ApplicantId = a.ApplicantId
                INNER JOIN Users u ON h.PerformedBy = u.UserId
                WHERE (@Query IS NULL
                       OR v.VacancyCode LIKE CONCAT('%', @Query, '%')
                       OR v.JobTitle LIKE CONCAT('%', @Query, '%')
                       OR a.FirstName LIKE CONCAT('%', @Query, '%')
                       OR a.LastName LIKE CONCAT('%', @Query, '%')
                       OR h.ActionType LIKE CONCAT('%', @Query, '%')
                       OR h.ToStage LIKE CONCAT('%', @Query, '%'))
                ORDER BY h.PerformedAt DESC, h.HistoryId DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Query", string.IsNullOrWhiteSpace(searchFilter) ? (object)DBNull.Value : searchFilter.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RecruitmentHistoryEntry
                        {
                            HistoryId = Convert.ToInt32(reader["HistoryId"]),
                            ApplicationId = reader["ApplicationId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ApplicationId"]),
                            ApplicationCode = reader["ApplicationCode"] == DBNull.Value ? "-" : reader["ApplicationCode"].ToString(),
                            VacancyId = Convert.ToInt32(reader["VacancyId"]),
                            VacancyCode = reader["VacancyCode"].ToString(),
                            JobTitle = reader["JobTitle"].ToString(),
                            ApplicantId = reader["ApplicantId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ApplicantId"]),
                            ApplicantName = reader["ApplicantName"].ToString(),
                            ActionType = reader["ActionType"].ToString(),
                            FromStage = reader["FromStage"] == DBNull.Value ? "-" : reader["FromStage"].ToString(),
                            ToStage = reader["ToStage"].ToString(),
                            OfferedSalary = reader["OfferedSalary"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["OfferedSalary"]),
                            ProposedStartDate = reader["ProposedStartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ProposedStartDate"]),
                            PerformedBy = Convert.ToInt32(reader["PerformedBy"]),
                            PerformedByName = reader["PerformedByName"].ToString(),
                            PerformedAt = Convert.ToDateTime(reader["PerformedAt"]),
                            Notes = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        private class ApplicationCoreInfo
        {
            public int VacancyId { get; set; }
            public int ApplicantId { get; set; }
            public string CurrentStage { get; set; }
        }

        private static ApplicationCoreInfo LoadApplicationCore(MySqlConnection conn, MySqlTransaction tx, int applicationId)
        {
            const string sql = "SELECT VacancyId, ApplicantId, CurrentStage FROM JobApplications WHERE ApplicationId = @Id LIMIT 1;";
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Id", applicationId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Application record not found.");

                    return new ApplicationCoreInfo
                    {
                        VacancyId = Convert.ToInt32(reader["VacancyId"]),
                        ApplicantId = Convert.ToInt32(reader["ApplicantId"]),
                        CurrentStage = reader["CurrentStage"].ToString()
                    };
                }
            }
        }

        private static void UpdateApplicationStage(MySqlConnection conn, MySqlTransaction tx, int applicationId, string stage, string status)
        {
            const string sql = @"
                UPDATE JobApplications
                SET CurrentStage = @Stage,
                    OverallStatus = @Status,
                    LastUpdated = UTC_TIMESTAMP()
                WHERE ApplicationId = @Id;";

            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Stage", stage);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Id", applicationId);
                cmd.ExecuteNonQuery();
            }
        }

        private static void LogHistory(MySqlConnection conn, MySqlTransaction tx, int? appId, int vacancyId, int? applicantId,
            string action, string fromStage, string toStage, decimal? offeredSalary, DateTime? startDate, int userId, string notes)
        {
            const string sql = @"
                INSERT INTO RecruitmentHistory
                    (ApplicationId, VacancyId, ApplicantId, ActionType, FromStage, ToStage, OfferedSalary, ProposedStartDate, PerformedBy, PerformedAt, Notes)
                VALUES
                    (@ApplicationId, @VacancyId, @ApplicantId, @ActionType, @FromStage, @ToStage, @OfferedSalary, @ProposedStartDate, @PerformedBy, UTC_TIMESTAMP(), @Notes);";

            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@ApplicationId", appId.HasValue ? (object)appId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@VacancyId", vacancyId);
                cmd.Parameters.AddWithValue("@ApplicantId", applicantId.HasValue ? (object)applicantId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ActionType", action);
                cmd.Parameters.AddWithValue("@FromStage", string.IsNullOrWhiteSpace(fromStage) ? (object)DBNull.Value : fromStage);
                cmd.Parameters.AddWithValue("@ToStage", toStage);
                cmd.Parameters.AddWithValue("@OfferedSalary", offeredSalary.HasValue ? (object)offeredSalary.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ProposedStartDate", startDate.HasValue ? (object)startDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@PerformedBy", userId);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
