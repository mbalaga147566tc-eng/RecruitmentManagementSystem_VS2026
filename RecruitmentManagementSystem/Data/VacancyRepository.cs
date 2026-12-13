using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Data
{
    public class VacancyRepository
    {
        public List<Department> GetDepartments()
        {
            var list = new List<Department>();
            const string sql = @"
                SELECT DepartmentId, DepartmentCode, DepartmentName, DepartmentHead, IsActive
                FROM Departments
                WHERE IsActive = 1
                ORDER BY DepartmentName ASC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Department
                    {
                        DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                        DepartmentCode = reader["DepartmentCode"].ToString(),
                        DepartmentName = reader["DepartmentName"].ToString(),
                        DepartmentHead = reader["DepartmentHead"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    });
                }
            }
            return list;
        }

        public List<JobVacancy> GetAllVacancies(string statusFilter = null)
        {
            var list = new List<JobVacancy>();
            const string sql = @"
                SELECT v.VacancyId, v.VacancyCode, v.JobTitle, v.DepartmentId, d.DepartmentName,
                       v.EmploymentType, v.Location, v.SalaryMin, v.SalaryMax,
                       v.OpeningsCount, v.FilledCount, v.Status, v.Description,
                       v.PostedDate, v.ClosingDate, v.CreatedBy
                FROM JobVacancies v
                INNER JOIN Departments d ON v.DepartmentId = d.DepartmentId
                WHERE (@Status IS NULL OR v.Status = @Status)
                ORDER BY v.PostedDate DESC, v.VacancyId DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(statusFilter) || statusFilter == "All" ? (object)DBNull.Value : statusFilter);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new JobVacancy
                        {
                            VacancyId = Convert.ToInt32(reader["VacancyId"]),
                            VacancyCode = reader["VacancyCode"].ToString(),
                            JobTitle = reader["JobTitle"].ToString(),
                            DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                            DepartmentName = reader["DepartmentName"].ToString(),
                            EmploymentType = reader["EmploymentType"].ToString(),
                            Location = reader["Location"].ToString(),
                            SalaryMin = Convert.ToDecimal(reader["SalaryMin"]),
                            SalaryMax = Convert.ToDecimal(reader["SalaryMax"]),
                            OpeningsCount = Convert.ToInt32(reader["OpeningsCount"]),
                            FilledCount = Convert.ToInt32(reader["FilledCount"]),
                            Status = reader["Status"].ToString(),
                            Description = reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                            PostedDate = Convert.ToDateTime(reader["PostedDate"]),
                            ClosingDate = reader["ClosingDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ClosingDate"]),
                            CreatedBy = Convert.ToInt32(reader["CreatedBy"])
                        });
                    }
                }
            }
            return list;
        }

        public int SaveVacancy(JobVacancy vacancy, int performedByUserId)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int vacancyId = vacancy.VacancyId;
                    if (vacancyId == 0)
                    {
                        const string insertSql = @"
                            INSERT INTO JobVacancies
                                (VacancyCode, JobTitle, DepartmentId, EmploymentType, Location, SalaryMin, SalaryMax,
                                 OpeningsCount, FilledCount, Status, Description, PostedDate, ClosingDate, CreatedBy)
                            VALUES
                                (@VacancyCode, @JobTitle, @DepartmentId, @EmploymentType, @Location, @SalaryMin, @SalaryMax,
                                 @OpeningsCount, 0, @Status, @Description, @PostedDate, @ClosingDate, @CreatedBy);
                            SELECT LAST_INSERT_ID();";

                        using (var cmd = new MySqlCommand(insertSql, conn, tx))
                        {
                            BindVacancyParameters(cmd, vacancy);
                            cmd.Parameters.AddWithValue("@CreatedBy", performedByUserId);
                            vacancyId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        InsertHistory(conn, tx, vacancyId, "Vacancy Created", null, vacancy.Status, performedByUserId,
                            "Created vacancy " + vacancy.VacancyCode + " (" + vacancy.JobTitle + ").");
                    }
                    else
                    {
                        const string updateSql = @"
                            UPDATE JobVacancies
                            SET VacancyCode = @VacancyCode,
                                JobTitle = @JobTitle,
                                DepartmentId = @DepartmentId,
                                EmploymentType = @EmploymentType,
                                Location = @Location,
                                SalaryMin = @SalaryMin,
                                SalaryMax = @SalaryMax,
                                OpeningsCount = @OpeningsCount,
                                Status = @Status,
                                Description = @Description,
                                PostedDate = @PostedDate,
                                ClosingDate = @ClosingDate
                            WHERE VacancyId = @VacancyId;";

                        using (var cmd = new MySqlCommand(updateSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@VacancyId", vacancyId);
                            BindVacancyParameters(cmd, vacancy);
                            cmd.ExecuteNonQuery();
                        }

                        InsertHistory(conn, tx, vacancyId, "Vacancy Updated", null, vacancy.Status, performedByUserId,
                            "Updated vacancy " + vacancy.VacancyCode + " details.");
                    }

                    tx.Commit();
                    return vacancyId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public List<VacancyRequirement> GetRequirementsByVacancy(int vacancyId)
        {
            var list = new List<VacancyRequirement>();
            const string sql = @"
                SELECT RequirementId, VacancyId, Category, RequirementText, IsMandatory, SortOrder
                FROM VacancyRequirements
                WHERE VacancyId = @VacancyId
                ORDER BY SortOrder ASC, RequirementId ASC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@VacancyId", vacancyId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new VacancyRequirement
                        {
                            RequirementId = Convert.ToInt32(reader["RequirementId"]),
                            VacancyId = Convert.ToInt32(reader["VacancyId"]),
                            Category = reader["Category"].ToString(),
                            RequirementText = reader["RequirementText"].ToString(),
                            IsMandatory = Convert.ToBoolean(reader["IsMandatory"]),
                            SortOrder = Convert.ToInt32(reader["SortOrder"])
                        });
                    }
                }
            }
            return list;
        }

        public void AddRequirement(VacancyRequirement req)
        {
            const string sql = @"
                INSERT INTO VacancyRequirements (VacancyId, Category, RequirementText, IsMandatory, SortOrder)
                VALUES (@VacancyId, @Category, @RequirementText, @IsMandatory, @SortOrder);";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@VacancyId", req.VacancyId);
                cmd.Parameters.AddWithValue("@Category", req.Category);
                cmd.Parameters.AddWithValue("@RequirementText", req.RequirementText);
                cmd.Parameters.AddWithValue("@IsMandatory", req.IsMandatory ? 1 : 0);
                cmd.Parameters.AddWithValue("@SortOrder", req.SortOrder);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteRequirement(int requirementId)
        {
            const string sql = "DELETE FROM VacancyRequirements WHERE RequirementId = @RequirementId;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@RequirementId", requirementId);
                cmd.ExecuteNonQuery();
            }
        }

        private static void BindVacancyParameters(MySqlCommand cmd, JobVacancy v)
        {
            cmd.Parameters.AddWithValue("@VacancyCode", v.VacancyCode.Trim());
            cmd.Parameters.AddWithValue("@JobTitle", v.JobTitle.Trim());
            cmd.Parameters.AddWithValue("@DepartmentId", v.DepartmentId);
            cmd.Parameters.AddWithValue("@EmploymentType", v.EmploymentType);
            cmd.Parameters.AddWithValue("@Location", v.Location.Trim());
            cmd.Parameters.AddWithValue("@SalaryMin", v.SalaryMin);
            cmd.Parameters.AddWithValue("@SalaryMax", v.SalaryMax);
            cmd.Parameters.AddWithValue("@OpeningsCount", v.OpeningsCount);
            cmd.Parameters.AddWithValue("@Status", v.Status);
            cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(v.Description) ? (object)DBNull.Value : v.Description.Trim());
            cmd.Parameters.AddWithValue("@PostedDate", v.PostedDate.Date);
            cmd.Parameters.AddWithValue("@ClosingDate", v.ClosingDate.HasValue ? (object)v.ClosingDate.Value.Date : DBNull.Value);
        }

        private static void InsertHistory(MySqlConnection conn, MySqlTransaction tx, int vacancyId, string action, string fromStage, string toStage, int userId, string notes)
        {
            const string sql = @"
                INSERT INTO RecruitmentHistory (ApplicationId, VacancyId, ApplicantId, ActionType, FromStage, ToStage, PerformedBy, Notes)
                VALUES (NULL, @VacancyId, NULL, @ActionType, @FromStage, @ToStage, @PerformedBy, @Notes);";

            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@VacancyId", vacancyId);
                cmd.Parameters.AddWithValue("@ActionType", action);
                cmd.Parameters.AddWithValue("@FromStage", (object)fromStage ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ToStage", toStage);
                cmd.Parameters.AddWithValue("@PerformedBy", userId);
                cmd.Parameters.AddWithValue("@Notes", notes);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
