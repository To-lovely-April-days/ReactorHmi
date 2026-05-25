using System;
using System.Net.NetworkInformation;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace ReactorHmi.Controls;

/// <summary>
/// 复用顶栏：logo + 标题 + 服务热线 + WiFi + 时钟。
/// 自带时钟和网络轮询，登录页 / 主界面直接放一个 &lt;ctrl:TopBar/&gt; 即可。
/// </summary>
public partial class TopBar : UserControl
{
    public static readonly StyledProperty<string> TimeStrProperty =
        AvaloniaProperty.Register<TopBar, string>(nameof(TimeStr), "00:00:00");

    public static readonly StyledProperty<string> DateStrProperty =
        AvaloniaProperty.Register<TopBar, string>(nameof(DateStr), "2026-01-01");

    public static readonly StyledProperty<bool> OnlineProperty =
        AvaloniaProperty.Register<TopBar, bool>(nameof(Online), true);

    public string TimeStr { get => GetValue(TimeStrProperty); set => SetValue(TimeStrProperty, value); }
    public string DateStr { get => GetValue(DateStrProperty); set => SetValue(DateStrProperty, value); }
    public bool Online { get => GetValue(OnlineProperty); set => SetValue(OnlineProperty, value); }

    private DispatcherTimer? _clock;
    private DispatcherTimer? _net;

    public TopBar()
    {
        InitializeComponent();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Tick();
        _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clock.Tick += (_, _) => Tick();
        _clock.Start();

        UpdateNet();
        _net = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _net.Tick += (_, _) => UpdateNet();
        _net.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _clock?.Stop();
        _net?.Stop();
        _clock = null;
        _net = null;
    }

    private void Tick()
    {
        var now = DateTime.Now;
        TimeStr = now.ToString("HH:mm:ss");
        DateStr = now.ToString("yyyy-MM-dd");
    }

    private void UpdateNet()
    {
        try { Online = NetworkInterface.GetIsNetworkAvailable(); }
        catch { /* ignore */ }
    }
}
