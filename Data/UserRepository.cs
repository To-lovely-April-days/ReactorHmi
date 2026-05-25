using System;
using Microsoft.Data.Sqlite;
using ReactorHmi.Models;

namespace ReactorHmi.Data;

public sealed class UserRepository
{
    private readonly Database _db;

    public UserRepository(Database db) => _db = db;

    /// <summary>按用户名 + 角色取用户（用于管理员登录校验）。找不到返回 null。</summary>
    public User? FindByUsername(string username)
    {
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT id, username, role, enabled, created_at
                            FROM users WHERE username = $u LIMIT 1;";
        cmd.Parameters.AddWithValue("$u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new User
        {
            Id = r.GetInt64(0),
            Username = r.GetString(1),
            Role = UserRoleExtensions.FromDbString(r.GetString(2)),
            Enabled = r.GetInt64(3) != 0,
            CreatedAt = DateTime.TryParse(r.GetString(4), out var dt) ? dt : DateTime.MinValue
        };
    }

    /// <summary>校验某用户名的密码是否正确。</summary>
    public bool VerifyPassword(string username, string password)
    {
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT password_hash, enabled FROM users WHERE username = $u LIMIT 1;";
        cmd.Parameters.AddWithValue("$u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return false;
        var hash = r.GetString(0);
        var enabled = r.GetInt64(1) != 0;
        if (!enabled) return false;
        return PasswordHasher.Verify(password, hash);
    }

    /// <summary>校验「管理员」角色的第一个账号密码（登录页只有一个密码框，不输用户名）。</summary>
    public User? VerifyAdminPassword(string password)
    {
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT id, username, role, enabled, created_at, password_hash
                            FROM users WHERE role = 'admin' AND enabled = 1;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var hash = r.GetString(5);
            if (PasswordHasher.Verify(password, hash))
            {
                return new User
                {
                    Id = r.GetInt64(0),
                    Username = r.GetString(1),
                    Role = UserRoleExtensions.FromDbString(r.GetString(2)),
                    Enabled = true,
                    CreatedAt = DateTime.TryParse(r.GetString(4), out var dt) ? dt : DateTime.MinValue
                };
            }
        }
        return null;
    }

    /// <summary>修改密码（先校验旧密码）。返回是否成功。</summary>
    public bool ChangePassword(string username, string oldPassword, string newPassword)
    {
        if (!VerifyPassword(username, oldPassword)) return false;
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE users SET password_hash = $p WHERE username = $u;";
        cmd.Parameters.AddWithValue("$p", PasswordHasher.Hash(newPassword));
        cmd.Parameters.AddWithValue("$u", username);
        return cmd.ExecuteNonQuery() > 0;
    }
}
