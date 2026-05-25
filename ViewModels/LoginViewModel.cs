using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReactorHmi.Controls;
using ReactorHmi.Models;

namespace ReactorHmi.ViewModels;

/// <summary>
/// 登录页：选身份（普通/管理员）→ 普通直接进；管理员弹键盘输密码。
/// 实现 IKeyboardTarget，软键盘按键直接写入密码。
/// </summary>
public sealed class LoginViewModel : INotifyPropertyChanged, IKeyboardTarget
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private readonly ShellViewModel _shell;

    public LoginViewModel(ShellViewModel shell) => _shell = shell;

    // role: "operator" | "admin"
    private string _role = "operator";
    public string Role
    {
        get => _role;
        set { if (_role == value) return; _role = value; Notify(); Notify(nameof(IsAdmin)); Notify(nameof(IsOperator)); }
    }
    public bool IsAdmin => Role == "admin";
    public bool IsOperator => Role == "operator";

    private string _password = "";
    public string Password
    {
        get => _password;
        set { _password = value; Notify(); Notify(nameof(HasPassword)); Notify(nameof(PasswordMask)); Notify(nameof(PasswordDisplay)); PreviewChanged?.Invoke(this, System.EventArgs.Empty); }
    }
    public bool HasPassword => _password.Length > 0;

    // 掩码显示（● ● ●）和明文显示二选一
    private bool _showPassword;
    public bool ShowPassword
    {
        get => _showPassword;
        set { _showPassword = value; Notify(); Notify(nameof(PasswordDisplay)); Notify(nameof(IsMasked)); }
    }
    public bool IsMasked => !_showPassword;
    public string PasswordMask => new string('●', _password.Length);
    public string PasswordDisplay => _showPassword ? _password : new string('●', _password.Length);

    private string _error = "";
    public string Error
    {
        get => _error;
        set { _error = value; Notify(); Notify(nameof(HasError)); }
    }
    public bool HasError => !string.IsNullOrEmpty(_error);

    // 选身份
    public void PickOperator()
    {
        Role = "operator";
        Password = "";
        Error = "";
        _shell.CloseKeyboard();
    }

    public void PickAdmin()
    {
        Role = "admin";
        Password = "";
        Error = "";
        _shell.OpenKeyboard(this);   // 管理员模式自动升起键盘
    }

    public void BackToSelect()
    {
        Role = "operator";
        Password = "";
        Error = "";
        _shell.CloseKeyboard();
    }

    // 普通用户：直接进系统（无需密码）
    public void EnterOperator()
    {
        var svc = AppServices.Instance;
        svc.CurrentUser = new User { Id = 0, Username = "operator", Role = UserRole.Operator, Enabled = true };
        svc.Logs.LogLogin(svc.CurrentUser, "login");
        _shell.GoToMain();
    }

    // 管理员：校验密码
    public void SubmitAdmin()
    {
        if (_password.Length == 0) { Error = "请输入管理员密码"; return; }
        var svc = AppServices.Instance;
        var user = svc.Users.VerifyAdminPassword(_password);
        if (user != null)
        {
            svc.CurrentUser = user;
            svc.Logs.LogLogin(user, "login");
            _shell.GoToMain();
        }
        else
        {
            Error = "密码错误，请重试";
            Password = "";
        }
    }

    public void Reset()
    {
        Role = "operator";
        Password = "";
        Error = "";
        ShowPassword = false;
    }

    /// <summary>点密码框：管理员模式下重新升起键盘。</summary>
    public void FocusPassword()
    {
        if (IsAdmin) _shell.OpenKeyboard(this);
    }

    // ===== IKeyboardTarget =====
    public void OnKey(string ch)
    {
        if (!IsAdmin) return;
        if (ch == "\t") return;            // 登录密码忽略 Tab
        Error = "";
        if (_password.Length < 32) Password += ch;
    }

    public void OnBackspace()
    {
        if (!IsAdmin) return;
        Error = "";
        if (_password.Length > 0) Password = _password[..^1];
    }

    public void OnSpace()
    {
        if (!IsAdmin) return;
        Error = "";
        if (_password.Length < 32) Password += " ";
    }

    public bool OnConfirm()
    {
        SubmitAdmin();
        return false;  // 不自动收键盘（成功会切页，失败要继续输）
    }

    public void OnCancel() { /* 登录页密码不需要特殊取消处理 */ }

    // ===== 预览栏 =====
    public string KeyboardTitle => "管理员密码";
    public string KeyboardPreview => _password.Length == 0 ? "请输入密码" : new string('●', _password.Length);
    public string? KeyboardUnit => null;
    public event EventHandler? PreviewChanged;

    private void Notify([CallerMemberName] string? n = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
}
