using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Data;

namespace نظام_ادارة_مدرسة.Services
{
    public static class UserRepository
    {
        public static List<User> GetAllUsers()
        {
            var users = new List<User>();
            using SqliteConnection connection = new(LocalDatabase.ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT id, username, password_hash, full_name, role, created_at FROM users ORDER BY full_name";

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User(
                    Id: reader.GetInt32(0),
                    Username: reader.GetString(1),
                    PasswordHash: reader.GetString(2),
                    FullName: reader.GetString(3),
                    Role: reader.GetString(4),
                    CreatedAt: reader.GetDateTime(5)
                ));
            }

            return users;
        }

        public static bool IsUsernameTaken(string username, int? excludeId = null)
        {
            using SqliteConnection connection = new(LocalDatabase.ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            if (excludeId.HasValue)
            {
                command.CommandText = "SELECT COUNT(1) FROM users WHERE username = $username AND id != $id";
                command.Parameters.AddWithValue("$id", excludeId.Value);
            }
            else
            {
                command.CommandText = "SELECT COUNT(1) FROM users WHERE username = $username";
            }
            command.Parameters.AddWithValue("$username", username);

            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public static void AddUser(NewUserInput input)
        {
            if (IsUsernameTaken(input.Username))
            {
                throw new InvalidOperationException("اسم المستخدم مستخدم بالفعل.");
            }

            using SqliteConnection connection = new(LocalDatabase.ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO users (username, password_hash, full_name, role, created_at)
                VALUES ($username, $hash, $fullName, $role, datetime('now', 'localtime'))
                """;
            command.Parameters.AddWithValue("$username", input.Username);
            command.Parameters.AddWithValue("$hash", AuthService.HashPassword(input.Password));
            command.Parameters.AddWithValue("$fullName", input.FullName);
            command.Parameters.AddWithValue("$role", input.Role);

            command.ExecuteNonQuery();
        }

        public static void UpdateUser(int userId, NewUserInput input, bool updatePassword)
        {
            if (IsUsernameTaken(input.Username, userId))
            {
                throw new InvalidOperationException("اسم المستخدم مستخدم بالفعل من قبل شخص آخر.");
            }

            using SqliteConnection connection = new(LocalDatabase.ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            if (updatePassword)
            {
                command.CommandText = """
                    UPDATE users 
                    SET username = $username, password_hash = $hash, full_name = $fullName, role = $role 
                    WHERE id = $id
                    """;
                command.Parameters.AddWithValue("$hash", AuthService.HashPassword(input.Password));
            }
            else
            {
                command.CommandText = """
                    UPDATE users 
                    SET username = $username, full_name = $fullName, role = $role 
                    WHERE id = $id
                    """;
            }

            command.Parameters.AddWithValue("$id", userId);
            command.Parameters.AddWithValue("$username", input.Username);
            command.Parameters.AddWithValue("$fullName", input.FullName);
            command.Parameters.AddWithValue("$role", input.Role);

            command.ExecuteNonQuery();
        }

        public static void DeleteUser(int userId)
        {
            // منع المستخدم من حذف نفسه
            if (AuthService.CurrentUser?.Id == userId)
            {
                throw new InvalidOperationException("لا يمكنك حذف حسابك الخاص أثناء تسجيل الدخول به.");
            }

            using SqliteConnection connection = new(LocalDatabase.ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM users WHERE id = $id";
            command.Parameters.AddWithValue("$id", userId);

            command.ExecuteNonQuery();
        }
    }
}
