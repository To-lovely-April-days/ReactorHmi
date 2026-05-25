using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ReactorHmi.Controls;

/// <summary>
/// 全局软键盘（QWERTY），从底部升起。登录页和主界面共用一个实例。
/// 宿主订阅 KeyPressed / BackspacePressed / ConfirmPressed / SpacePressed。
/// </summary>
public partial class OnScreenKeyboard : UserControl
{
    public event EventHandler<string>? KeyPressed;
    public event EventHandler? BackspacePressed;
    public event EventHandler? ConfirmPressed;
    public event EventHandler? SpacePressed;
    public event EventHandler? CancelPressed;

    private bool _caps;
    private readonly List<Button> _letterKeys = new();
    private Button? _capsKey;
    private IKeyboardTarget? _target;

    public OnScreenKeyboard()
    {
        InitializeComponent();
        BuildKeys();

        var cancel = this.FindControl<Button>("CancelBtn");
        if (cancel != null) cancel.Click += (_, _) => CancelPressed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>设置当前输入目标，刷新预览栏并订阅其变化。</summary>
    public void BindTarget(IKeyboardTarget? target)
    {
        if (_target != null) _target.PreviewChanged -= OnTargetPreviewChanged;
        _target = target;
        if (_target != null) _target.PreviewChanged += OnTargetPreviewChanged;
        RefreshPreview();
    }

    private void OnTargetPreviewChanged(object? sender, EventArgs e) => RefreshPreview();

    private void RefreshPreview()
    {
        var title = this.FindControl<TextBlock>("PreviewTitle");
        var val = this.FindControl<TextBlock>("PreviewValue");
        var unit = this.FindControl<TextBlock>("PreviewUnit");
        if (title != null) title.Text = _target?.KeyboardTitle ?? "";
        if (val != null) val.Text = _target?.KeyboardPreview ?? "";
        if (unit != null) unit.Text = _target?.KeyboardUnit ?? "";
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private static readonly string[] Row1 = { "`", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-" };
    private static readonly string[] Row2 = { "q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "[", "]", "\\" };
    private static readonly string[] Row3 = { "a", "s", "d", "f", "g", "h", "j", "k", "l", ";", "'" };
    private static readonly string[] Row4 = { "z", "x", "c", "v", "b", "n", "m", ",", ".", "/" };

    private void BuildKeys()
    {
        var rows = this.FindControl<StackPanel>("Rows");
        if (rows == null) return;
        rows.Children.Clear();
        _letterKeys.Clear();

        var r1 = NewRow();
        foreach (var k in Row1) AddChar(r1, k, 1);
        AddFn(r1, "\u232B", 1.5, (_, _) => BackspacePressed?.Invoke(this, EventArgs.Empty));
        rows.Children.Add(r1);

        var r2 = NewRow();
        AddFn(r2, "Tab", 1.2, (_, _) => KeyPressed?.Invoke(this, "\t"));
        foreach (var k in Row2) AddChar(r2, k, 1);
        rows.Children.Add(r2);

        var r3 = NewRow();
        _capsKey = AddFn(r3, "Caps", 1.5, (_, _) => ToggleCaps());
        foreach (var k in Row3) AddChar(r3, k, 1);
        AddAccent(r3, "\u21B5 \u786E\u8BA4", 1.8, (_, _) => ConfirmPressed?.Invoke(this, EventArgs.Empty));
        rows.Children.Add(r3);

        var r4 = NewRow();
        AddFn(r4, "\u21E7 Shift", 2.0, (_, _) => ToggleCaps());
        foreach (var k in Row4) AddChar(r4, k, 1);
        AddFn(r4, "\u21E7 Shift", 2.0, (_, _) => ToggleCaps());
        rows.Children.Add(r4);

        var r5 = NewRow();
        AddFn(r5, "?123", 1.5, (_, _) => { });
        AddFn(r5, "\u4E2D/En", 1.5, (_, _) => { });
        AddFn(r5, "\u7A7A\u683C", 6.0, (_, _) => SpacePressed?.Invoke(this, EventArgs.Empty));
        AddFn(r5, "\u232B", 1.2, (_, _) => BackspacePressed?.Invoke(this, EventArgs.Empty));
        AddAccent(r5, "\u5B8C\u6210", 1.5, (_, _) => ConfirmPressed?.Invoke(this, EventArgs.Empty));
        rows.Children.Add(r5);
    }

    private static Grid NewRow() => new() { Margin = new Avalonia.Thickness(0, 3.5, 0, 3.5) };

    private Button AddChar(Grid row, string ch, double flex)
    {
        var b = new Button { Content = ch, Tag = ch };
        b.Classes.Add("key");
        b.Click += (_, _) => KeyPressed?.Invoke(this, Transform(ch));
        if (IsLetter(ch)) _letterKeys.Add(b);
        Place(row, b, flex);
        return b;
    }

    private Button AddFn(Grid row, string label, double flex, EventHandler<RoutedEventArgs> onClick)
    {
        var b = new Button { Content = label };
        b.Classes.Add("key");
        b.Classes.Add("fn");
        b.Click += (s, e) => onClick(s, e);
        Place(row, b, flex);
        return b;
    }

    private Button AddAccent(Grid row, string label, double flex, EventHandler<RoutedEventArgs> onClick)
    {
        var b = new Button { Content = label };
        b.Classes.Add("key");
        b.Classes.Add("accent");
        b.Click += (s, e) => onClick(s, e);
        Place(row, b, flex);
        return b;
    }

    private static void Place(Grid row, Button b, double flex)
    {
        var col = row.ColumnDefinitions.Count;
        row.ColumnDefinitions.Add(new ColumnDefinition(flex, GridUnitType.Star));
        Grid.SetColumn(b, col);
        b.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
        b.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
        row.Children.Add(b);
    }

    private static bool IsLetter(string s) => s.Length == 1 && s[0] is >= 'a' and <= 'z';

    private string Transform(string ch) => _caps && IsLetter(ch) ? ch.ToUpperInvariant() : ch;

    private void ToggleCaps()
    {
        _caps = !_caps;
        foreach (var b in _letterKeys)
            if (b.Tag is string ch) b.Content = Transform(ch);

        if (_capsKey != null)
        {
            if (_caps) _capsKey.Classes.Add("capson");
            else _capsKey.Classes.Remove("capson");
        }
    }
}
