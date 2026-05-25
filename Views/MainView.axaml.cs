using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using ReactorHmi.Controls;
using ReactorHmi.ViewModels;

namespace ReactorHmi.Views;

public partial class MainView : UserControl
{
    private bool _wired;

    public MainView()
    {
        InitializeComponent();
        AttachedToVisualTree += (_, _) =>
            Avalonia.Threading.Dispatcher.UIThread.Post(WireEditors,
                Avalonia.Threading.DispatcherPriority.Loaded);
        DataContextChanged += (_, _) => { _wired = false; WireEditors(); };
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private MainViewModel? Vm => DataContext as MainViewModel;

    // 把所有可编辑控件的「提交」事件接到日志（弹键盘已由控件自身处理）
    private void WireEditors()
    {
        if (_wired) return;
        var values = this.GetVisualDescendants().OfType<EditableValue>().ToList();
        var times = this.GetVisualDescendants().OfType<EditableTime>().ToList();
        if (values.Count == 0 && times.Count == 0) return;  // 模板还没展开，下次再来
        _wired = true;

        foreach (var ev in values)
        {
            ev.ValueCommitted += (s, vals) =>
            {
                var tag = (s as EditableValue)?.Tag?.ToString() ?? "SV";
                Vm?.LogSvChange(tag, vals.oldVal, vals.newVal);
            };
        }
        foreach (var et in times)
        {
            et.ValueCommitted += (s, vals) =>
            {
                var tag = (s as EditableTime)?.Tag?.ToString() ?? "计时器";
                Vm?.LogTimerChange(tag, vals.oldVal, vals.newVal);
            };
        }
    }

    private void SetNav(string id)
    {
        if (Vm != null) Vm.ActiveNav = id;
    }

    private void OnNavHome(object? sender, PointerPressedEventArgs e) => SetNav("HOME");
    private void OnNavGraph(object? sender, PointerPressedEventArgs e) => SetNav("GRAPH");
    private void OnNavData(object? sender, PointerPressedEventArgs e) => SetNav("DATA");
    private void OnNavSetting(object? sender, PointerPressedEventArgs e) => SetNav("SETTING");
    private void OnNavError(object? sender, PointerPressedEventArgs e) => SetNav("ERROR");

    private void OnLogout(object? sender, RoutedEventArgs e) => Vm?.Logout();
}
