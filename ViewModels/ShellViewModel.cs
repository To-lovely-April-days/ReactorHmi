using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReactorHmi.Controls;

namespace ReactorHmi.ViewModels;

/// <summary>
/// 应用外壳：负责在登录页 / 主界面之间切换，并持有全局软键盘的开关与当前输入目标。
/// </summary>
public sealed class ShellViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public LoginViewModel Login { get; }
    public MainViewModel Main { get; }

    // 当前页面："login" 或 "main"
    private string _page = "login";
    public string Page
    {
        get => _page;
        private set { if (_page == value) return; _page = value; Notify(); Notify(nameof(IsLogin)); Notify(nameof(IsMain)); }
    }
    public bool IsLogin => Page == "login";
    public bool IsMain => Page == "main";

    // ===== 全局键盘 =====
    private bool _keyboardOpen;
    public bool KeyboardOpen
    {
        get => _keyboardOpen;
        set { if (_keyboardOpen == value) return; _keyboardOpen = value; Notify(); }
    }

    /// <summary>当前正在接收键盘输入的目标。</summary>
    public IKeyboardTarget? KeyboardTarget { get; private set; }

    /// <summary>键盘目标变化（ShellWindow 据此把 target 绑到键盘预览栏）。</summary>
    public event EventHandler<IKeyboardTarget?>? KeyboardTargetChanged;

    public void OpenKeyboard(IKeyboardTarget target)
    {
        KeyboardTarget = target;
        KeyboardOpen = true;
        KeyboardTargetChanged?.Invoke(this, target);
    }

    public void CloseKeyboard()
    {
        var t = KeyboardTarget;
        KeyboardOpen = false;
        KeyboardTarget = null;
        KeyboardTargetChanged?.Invoke(this, null);
        t?.OnCancel();
    }

    public ShellViewModel()
    {
        Login = new LoginViewModel(this);
        Main = new MainViewModel(this);
    }

    public void GoToMain()
    {
        CloseKeyboard();
        Page = "main";
    }

    public void GoToLogin()
    {
        CloseKeyboard();
        Login.Reset();
        Page = "login";
    }

    private void Notify([CallerMemberName] string? n = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
}
