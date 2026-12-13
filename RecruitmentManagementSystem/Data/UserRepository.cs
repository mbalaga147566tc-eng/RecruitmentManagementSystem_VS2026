using System;
using MySql.Data.MySqlClient;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Data
{
    public class UserRepository
    {
        public User Authenticate(string username, string plainPassword)
        {
            const string sql = @"
                SELECT UserId, Username, PasswordHash, FullName, Email, Role, IsActive, CreatedAt
                FROM Users
                WHERE Username = @Username AND IsActive = 1
                LIMIT 1;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    string storedHash = reader["PasswordHash"].ToString();
                    if (!SecurityHelper.VerifyPassword(plainPassword, storedHash))
                        return null;

                    return new User
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        Username = reader["Username"].ToString(),
                        PasswordHash = storedHash,
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Role = reader["Role"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                    };
                }
            }
        }
    }
}
