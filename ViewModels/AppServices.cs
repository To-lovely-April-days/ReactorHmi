using ReactorHmi.Data;
using ReactorHmi.Models;

namespace ReactorHmi.ViewModels;

/// <summary>
/// 全局服务容器（简单单例，避免引第三方 DI 框架）。
/// 持有数据库仓储 + 当前登录用户。
/// </summary>
public sealed class AppServices
{
    public static AppServices Instance { get; } = new();

    public Database Db { get; }
    public UserRepository Users { get; }
    public LogRepository Logs { get; }

    public User? CurrentUser { get; set; }

    private AppServices()
    {
        Db = new Database();
        Db.Initialize();
        Users = new UserRepository(Db);
        Logs = new LogRepository(Db);
    }
}
