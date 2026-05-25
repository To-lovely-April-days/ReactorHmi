namespace ReactorHmi.Models;

public enum UserRole
{
    Operator,
    Admin
}

public static class UserRoleExtensions
{
    public static string ToDbString(this UserRole role) => role switch
    {
        UserRole.Admin => "admin",
        _ => "operator"
    };

    public static UserRole FromDbString(string? s) => s switch
    {
        "admin" => UserRole.Admin,
        _ => UserRole.Operator
    };

    public static string ToDisplayZh(this UserRole role) => role switch
    {
        UserRole.Admin => "管理员",
        _ => "普通用户"
    };
}
