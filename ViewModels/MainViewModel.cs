using System;
using System.ComponentModel;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using Avalonia.Threading;

namespace ReactorHmi.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // ====== 时钟 ======
    private DateTime _now = DateTime.Now;
    public DateTime Now
    {
        get => _now;
        set
        {
            if (_now == value) return;
            _now = value;
            Notify();
            Notify(nameof(TimeStr));
            Notify(nameof(DateStr));
        }
    }
    public string TimeStr => Now.ToString("HH:mm:ss");
    public string DateStr => Now.ToString("yyyy/MM/dd");

    // ====== 网络 ======
    private bool _online = true;
    public bool Online { get => _online; set { if (_online == value) return; _online = value; Notify(); } }

    // ====== 实时测量值（PV） ======
    public double PvKettleTemp { get; } = 26.1;
    public int PvStirring { get; } = 0;
    public double PvPressure { get; } = 0.00;
    public double PvFurnace { get; } = 164.8;

    // ====== 设定值（SV，可编辑） ======
    private double _svKettleTemp = 135.0;
    public double SvKettleTemp { get => _svKettleTemp; set { _svKettleTemp = value; Notify(); } }

    private int _svStirring = 300;
    public int SvStirring { get => _svStirring; set { _svStirring = value; Notify(); } }

    private double _svFurnace = 200.0;
    public double SvFurnace { get => _svFurnace; set { _svFurnace = value; Notify(); Notify(nameof(FurnacePctText)); } }

    private double _limitFurnace = 450.0;
    public double LimitFurnace { get => _limitFurnace; set { _limitFurnace = value; Notify(); Notify(nameof(FurnacePctText)); } }

    public string FurnacePctText =>
        $"已用 {Math.Round(PvFurnace / LimitFurnace * 100)}% · 上限 {LimitFurnace}°C";

    // ====== 开关 ======
    private bool _heating = true;
    public bool Heating
    {
        get => _heating;
        set
        {
            if (_heating == value) return;
            _heating = value;
            Notify();
            LogOp("toggle_heating", "加热", null, value ? "ON" : "OFF");
        }
    }

    private bool _stirring;
    public bool Stirring
    {
        get => _stirring;
        set
        {
            if (_stirring == value) return;
            _stirring = value;
            Notify();
            LogOp("toggle_stirring", "搅拌", null, value ? "ON" : "OFF");
        }
    }

    // ====== 计时器 ======
    private int _totalTimerSec = 5702;   // 01:35:02
    public int TotalTimerSec
    {
        get => _totalTimerSec;
        set { _totalTimerSec = value; Notify(); Notify(nameof(TotalTimerText)); }
    }
    public string TotalTimerText => Controls.EditableTime.Format(TotalTimerSec);

    private int _presetTime = 30 * 60;
    public int PresetTime { get => _presetTime; set { _presetTime = value; Notify(); } }

    private int _holdTime;
    public int HoldTime { get => _holdTime; set { _holdTime = value; Notify(); } }

    // ====== 当前激活的导航 ======
    private string _activeNav = "HOME";
    public string ActiveNav
    {
        get => _activeNav;
        set
        {
            if (_activeNav == value) return;
            _activeNav = value;
            Notify();
            Notify(nameof(IsHomeActive));
            Notify(nameof(IsGraphActive));
            Notify(nameof(IsDataActive));
            Notify(nameof(IsSettingActive));
            Notify(nameof(IsErrorActive));
        }
    }
    public bool IsHomeActive => ActiveNav == "HOME";
    public bool IsGraphActive => ActiveNav == "GRAPH";
    public bool IsDataActive => ActiveNav == "DATA";
    public bool IsSettingActive => ActiveNav == "SETTING";
    public bool IsErrorActive => ActiveNav == "ERROR";

    private readonly ShellViewModel? _shell;

    public MainViewModel() : this(null) { }

    /// <summary>请求为某个输入目标升起全局软键盘。</summary>
    public void RequestKeyboard(Controls.IKeyboardTarget target) => _shell?.OpenKeyboard(target);

    public MainViewModel(ShellViewModel? shell)
    {
        _shell = shell;

        // 时钟（1s）+ 计时器自增
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) =>
        {
            Now = DateTime.Now;
            if (Heating) TotalTimerSec++;
        };
        timer.Start();

        // 网络状态（轻量轮询，3s 一次）
        var net = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        net.Tick += (_, _) =>
        {
            try { Online = NetworkInterface.GetIsNetworkAvailable(); }
            catch { /* ignore */ }
        };
        net.Start();
        try { Online = NetworkInterface.GetIsNetworkAvailable(); } catch { }
    }

    /// <summary>退出登录：写登出日志 → 回登录页。</summary>
    public void Logout()
    {
        var svc = AppServices.Instance;
        svc.Logs.LogLogin(svc.CurrentUser, "logout");
        svc.CurrentUser = null;
        _shell?.GoToLogin();
    }

    /// <summary>SV 设定值改变后记日志（由 View 在 EditableValue.ValueCommitted 时调用）。</summary>
    public void LogSvChange(string target, double oldVal, double newVal)
        => LogOp("set_sv", target,
                 oldVal.ToString(CultureInfo.InvariantCulture),
                 newVal.ToString(CultureInfo.InvariantCulture));

    /// <summary>计时器设定改变记日志。</summary>
    public void LogTimerChange(string target, int oldSec, int newSec)
        => LogOp("set_timer", target,
                 Controls.EditableTime.Format(oldSec),
                 Controls.EditableTime.Format(newSec));

    private static void LogOp(string action, string target, string? oldVal, string? newVal)
    {
        var svc = AppServices.Instance;
        svc.Logs.LogOperation(svc.CurrentUser, action, target, oldVal, newVal);
    }

    private void Notify([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
