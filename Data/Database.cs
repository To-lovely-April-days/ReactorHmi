using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ReactorHmi.Data;

/// <summary>
/// SQLite 数据库管理：连接、建表、种子数据。
/// 数据库文件存在应用目录下的 reactor.db。
/// </summary>
public sealed class Database
{
    private readonly string _connectionString;

    public Database(string? dbPath = null)
    {
        // 默认放在可执行文件同级目录，方便工控机上备份/迁移
        dbPath ??= Path.Combine(AppContext.BaseDirectory, "reactor.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString();
    }

    public SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        // 启用外键 + WAL（工控机断电更安全）
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys=ON; PRAGMA journal_mode=WAL;";
        pragma.ExecuteNonQuery();
        return conn;
    }

    /// <summary>初始化：建表 + 若无管理员则插入默认 admin/8888。</summary>
    public void Initialize()
    {
        using var conn = OpenConnection();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS users (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    username      TEXT    NOT NULL UNIQUE,
    password_hash TEXT    NOT NULL,
    role          TEXT    NOT NULL DEFAULT 'operator',
    enabled       INTEGER NOT NULL DEFAULT 1,
    created_at    TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS login_logs (
    id        INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id   INTEGER,
    username  TEXT,
    role      TEXT,
    action    TEXT    NOT NULL,          -- login / logout
    machine   TEXT,
    at        TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS op_logs (
    id        INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id   INTEGER,
    username  TEXT,
    action    TEXT    NOT NULL,          -- set_sv / toggle_heating / toggle_stirring ...
    target    TEXT,                      -- 釜温SV / 加热 ...
    old_val   TEXT,
    new_val   TEXT,
    at        TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS sensor_data (
    id           INTEGER PRIMARY KEY AUTOINCREMENT,
    ts           TEXT    NOT NULL,
    kettle_temp  REAL,
    stirring     REAL,
    pressure     REAL,
    furnace_temp REAL
);
CREATE INDEX IF NOT EXISTS idx_sensor_ts ON sensor_data(ts);

CREATE TABLE IF NOT EXISTS settings (
    key        TEXT PRIMARY KEY,
    value      TEXT,
    updated_at TEXT,
    updated_by TEXT
);
";
            cmd.ExecuteNonQuery();
        }

        // 种子：无任何用户时插入默认管理员 + 一个普通操作员
        using (var check = conn.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(*) FROM users;";
            var count = Convert.ToInt64(check.ExecuteScalar());
            if (count == 0)
            {
                InsertUser(conn, "admin", "8888", "admin");
                InsertUser(conn, "operator", "0000", "operator");
            }
        }
    }

    private static void InsertUser(SqliteConnection conn, string username, string password, string role)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO users (username, password_hash, role, enabled, created_at)
                            VALUES ($u, $p, $r, 1, $t);";
        cmd.Parameters.AddWithValue("$u", username);
        cmd.Parameters.AddWithValue("$p", PasswordHasher.Hash(password));
        cmd.Parameters.AddWithValue("$r", role);
        cmd.Parameters.AddWithValue("$t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.ExecuteNonQuery();
    }
}
