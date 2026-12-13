using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Data
{
    public class ApplicantRepository
    {
        public List<Applicant> SearchApplicants(string searchText = null)
        {
            var list = new List<Applicant>();
            const string sql = @"
                SELECT ApplicantId, ApplicantCode, FirstName, LastName, Email, Phone, Address,
                       HighestEducation, YearsOfExperience, CurrentPosition, SkillsSummary, ResumeNotes, CreatedAt
                FROM Applicants
                WHERE (@Query IS NULL
                       OR ApplicantCode LIKE CONCAT('%', @Query, '%')
                       OR FirstName LIKE CONCAT('%', @Query, '%')
                       OR LastName LIKE CONCAT('%', @Query, '%')
                       OR Email LIKE CONCAT('%', @Query, '%')
                       OR SkillsSummary LIKE CONCAT('%', @Query, '%'))
                ORDER BY CreatedAt DESC, ApplicantId DESC;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Query", string.IsNullOrWhiteSpace(searchText) ? (object)DBNull.Value : searchText.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Applicant
                        {
                            ApplicantId = Convert.ToInt32(reader["ApplicantId"]),
                            ApplicantCode = reader["ApplicantCode"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Address = reader["Address"] == DBNull.Value ? string.Empty : reader["Address"].ToString(),
                            HighestEducation = reader["HighestEducation"].ToString(),
                            YearsOfExperience = Convert.ToDecimal(reader["YearsOfExperience"]),
                            CurrentPosition = reader["CurrentPosition"] == DBNull.Value ? string.Empty : reader["CurrentPosition"].ToString(),
                            SkillsSummary = reader["SkillsSummary"] == DBNull.Value ? string.Empty : reader["SkillsSummary"].ToString(),
                            ResumeNotes = reader["ResumeNotes"] == DBNull.Value ? string.Empty : reader["ResumeNotes"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }
            return list;
        }

        public int SaveApplicant(Applicant applicant)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (applicant.ApplicantId == 0)
                {
                    const string insertSql = @"
                        INSERT INTO Applicants
                            (ApplicantCode, FirstName, LastName, Email, Phone, Address,
                             HighestEducation, YearsOfExperience, CurrentPosition, SkillsSummary, ResumeNotes)
                        VALUES
                            (@ApplicantCode, @FirstName, @LastName, @Email, @Phone, @Address,
                             @HighestEducation, @YearsOfExperience, @CurrentPosition, @SkillsSummary, @ResumeNotes);
                        SELECT LAST_INSERT_ID();";

                    using (var cmd = new MySqlCommand(insertSql, conn))
                    {
                        BindParameters(cmd, applicant);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string updateSql = @"
                        UPDATE Applicants
                        SET ApplicantCode = @ApplicantCode,
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            Phone = @Phone,
                            Address = @Address,
                            HighestEducation = @HighestEducation,
                            YearsOfExperience = @YearsOfExperience,
                            CurrentPosition = @CurrentPosition,
                            SkillsSummary = @SkillsSummary,
                            ResumeNotes = @ResumeNotes
                        WHERE ApplicantId = @ApplicantId;";

                    using (var cmd = new MySqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ApplicantId", applicant.ApplicantId);
                        BindParameters(cmd, applicant);
                        cmd.ExecuteNonQuery();
                        return applicant.ApplicantId;
                    }
                }
            }
        }

        private static void BindParameters(MySqlCommand cmd, Applicant a)
        {
            cmd.Parameters.AddWithValue("@ApplicantCode", a.ApplicantCode.Trim());
            cmd.Parameters.AddWithValue("@FirstName", a.FirstName.Trim());
            cmd.Parameters.AddWithValue("@LastName", a.LastName.Trim());
            cmd.Parameters.AddWithValue("@Email", a.Email.Trim());
            cmd.Parameters.AddWithValue("@Phone", a.Phone.Trim());
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(a.Address) ? (object)DBNull.Value : a.Address.Trim());
            cmd.Parameters.AddWithValue("@HighestEducation", a.HighestEducation.Trim());
            cmd.Parameters.AddWithValue("@YearsOfExperience", a.YearsOfExperience);
            cmd.Parameters.AddWithValue("@CurrentPosition", string.IsNullOrWhiteSpace(a.CurrentPosition) ? (object)DBNull.Value : a.CurrentPosition.Trim());
            cmd.Parameters.AddWithValue("@SkillsSummary", string.IsNullOrWhiteSpace(a.SkillsSummary) ? (object)DBNull.Value : a.SkillsSummary.Trim());
            cmd.Parameters.AddWithValue("@ResumeNotes", string.IsNullOrWhiteSpace(a.ResumeNotes) ? (object)DBNull.Value : a.ResumeNotes.Trim());
        }
    }
}
