using System;
using ReactorHmi.Models;

namespace ReactorHmi.Data;

public sealed class LogRepository
{
    private readonly Database _db;
    private static readonly string Machine = Environment.MachineName;

    public LogRepository(Database db) => _db = db;

    private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    public void LogLogin(User? user, string action /* login / logout */)
    {
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO login_logs (user_id, username, role, action, machine, at)
                            VALUES ($id, $u, $r, $a, $m, $t);";
        cmd.Parameters.AddWithValue("$id", (object?)user?.Id ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$u", (object?)user?.Username ?? "operator");
        cmd.Parameters.AddWithValue("$r", user?.Role.ToDbString() ?? "operator");
        cmd.Parameters.AddWithValue("$a", action);
        cmd.Parameters.AddWithValue("$m", Machine);
        cmd.Parameters.AddWithValue("$t", Now());
        cmd.ExecuteNonQuery();
    }

    public void LogOperation(User? user, string action, string? target, string? oldVal, string? newVal)
    {
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO op_logs (user_id, username, action, target, old_val, new_val, at)
                            VALUES ($id, $u, $a, $tg, $ov, $nv, $t);";
        cmd.Parameters.AddWithValue("$id", (object?)user?.Id ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$u", (object?)user?.Username ?? "operator");
        cmd.Parameters.AddWithValue("$a", action);
        cmd.Parameters.AddWithValue("$tg", (object?)target ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$ov", (object?)oldVal ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$nv", (object?)newVal ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$t", Now());
        cmd.ExecuteNonQuery();
    }

    public void LogSensor(double kettleTemp, double stirring, double pressure, double furnaceTemp)
    {
        using var conn = _db.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO sensor_data (ts, kettle_temp, stirring, pressure, furnace_temp)
                            VALUES ($t, $k, $s, $p, $f);";
        cmd.Parameters.AddWithValue("$t", Now());
        cmd.Parameters.AddWithValue("$k", kettleTemp);
        cmd.Parameters.AddWithValue("$s", stirring);
        cmd.Parameters.AddWithValue("$p", pressure);
        cmd.Parameters.AddWithValue("$f", furnaceTemp);
        cmd.ExecuteNonQuery();
    }
}
