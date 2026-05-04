using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Data;

namespace نظام_ادارة_مدرسة.Services
{
    public static class AuthService
    {
        public static User? CurrentUser { get; private set; }

        public static bool IsAuthenticated => CurrentUser != null;

        public static bool Login(string username, string password)
        {
            string passwordHash = HashPassword(password);
            
            using SqliteConnection connection = new(LocalDatabase.ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, username, password_hash, full_name, role, created_at 
                FROM users 
                WHERE username = $username AND password_hash = $passwordHash
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$username", username);
            command.Parameters.AddWithValue("$passwordHash", passwordHash);

            using SqliteDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                CurrentUser = new User(
                    Id: reader.GetInt32(0),
                    Username: reader.GetString(1),
                    PasswordHash: reader.GetString(2),
                    FullName: reader.GetString(3),
                    Role: reader.GetString(4),
                    CreatedAt: reader.GetDateTime(5)
                );
                TechnicalLogger.LogInfo($"User {username} logged in successfully. Role: {CurrentUser.Role}");
                return true;
            }

            TechnicalLogger.LogInfo($"Failed login attempt for user: {username}");
            return false;
        }

        public static void Logout()
        {
            TechnicalLogger.LogInfo($"User {CurrentUser?.Username} logged out.");
            CurrentUser = null;
        }

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;
            
            using SHA256 sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new();
            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
        
        public static bool HasPermission(string viewOrFeature)
        {
            if (CurrentUser == null) return false;
            if (CurrentUser.Role == "Admin") return true; // Admin has access to everything
            
            return CurrentUser.Role switch
            {
                "Students" => viewOrFeature == "StudentsView" || viewOrFeature == "DashboardView",
                "Academic" => viewOrFeature == "AcademicView" || viewOrFeature == "DashboardView",
                "HR" => viewOrFeature == "HRView" || viewOrFeature == "DashboardView",
                "Finance" => viewOrFeature == "FinanceView" || viewOrFeature == "DashboardView",
                _ => false
            };
        }
    }
}
