using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace ReactorHmi.Controls;

/// <summary>
/// 可编辑数值。点击进入编辑态（红框），并通过 EditRequested 事件请求宿主升起全局软键盘。
/// 软键盘按键经 IKeyboardTarget 写入内部编辑缓冲；确认时夹紧到 [Min,Max] 并提交到 Value。
/// </summary>
public sealed class EditableValue : TemplatedControl, IKeyboardTarget
{
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<EditableValue, double>(nameof(Value),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string?> UnitProperty =
        AvaloniaProperty.Register<EditableValue, string?>(nameof(Unit));

    public static readonly StyledProperty<int> DecimalsProperty =
        AvaloniaProperty.Register<EditableValue, int>(nameof(Decimals), 1);

    public static readonly StyledProperty<double> MinProperty =
        AvaloniaProperty.Register<EditableValue, double>(nameof(Min), 0);

    public static readonly StyledProperty<double> MaxProperty =
        AvaloniaProperty.Register<EditableValue, double>(nameof(Max), 9999);

    public static readonly StyledProperty<bool> IsEditingProperty =
        AvaloniaProperty.Register<EditableValue, bool>(nameof(IsEditing));

    public static readonly StyledProperty<bool> BigProperty =
        AvaloniaProperty.Register<EditableValue, bool>(nameof(Big));

    // 编辑态显示的缓冲串（绑定到模板里的 TextBlock）
    public static readonly DirectProperty<EditableValue, string> EditBufferProperty =
        AvaloniaProperty.RegisterDirect<EditableValue, string>(nameof(EditBuffer), o => o._editBuffer);

    public static readonly DirectProperty<EditableValue, string> DisplayTextProperty =
        AvaloniaProperty.RegisterDirect<EditableValue, string>(nameof(DisplayText), o => o.DisplayText);

    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string? Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int Decimals { get => GetValue(DecimalsProperty); set => SetValue(DecimalsProperty, value); }
    public double Min { get => GetValue(MinProperty); set => SetValue(MinProperty, value); }
    public double Max { get => GetValue(MaxProperty); set => SetValue(MaxProperty, value); }
    public bool IsEditing { get => GetValue(IsEditingProperty); set => SetValue(IsEditingProperty, value); }
    public bool Big { get => GetValue(BigProperty); set => SetValue(BigProperty, value); }

    public string DisplayText => Value.ToString("F" + Decimals, CultureInfo.InvariantCulture);

    private string _editBuffer = "";
    public string EditBuffer
    {
        get => _editBuffer;
        private set { var old = _editBuffer; _editBuffer = value; RaisePropertyChanged(EditBufferProperty, old, value); PreviewChanged?.Invoke(this, EventArgs.Empty); }
    }

    // ===== 预览栏 =====
    public string KeyboardTitle => Tag?.ToString() ?? "设定值";
    public string KeyboardPreview => _editBuffer;
    public string? KeyboardUnit => Unit;
    public event EventHandler? PreviewChanged;

    /// <summary>请求宿主升起软键盘并把 this 设为输入目标。</summary>
    public event EventHandler<IKeyboardTarget>? EditRequested;
    /// <summary>提交了新值（已夹紧）。参数：旧值, 新值。供宿主写操作日志。</summary>
    public event EventHandler<(double oldVal, double newVal)>? ValueCommitted;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty || change.Property == DecimalsProperty)
            RaisePropertyChanged(DisplayTextProperty, "", DisplayText);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEditing)
        {
            IsEditing = true;
            EditBuffer = Value.ToString("0.###", CultureInfo.InvariantCulture);
            EditRequested?.Invoke(this, this);
            // 沿视觉树向上找键盘宿主（ShellWindow），直接升起键盘
            var host = this.FindAncestorOfType<Avalonia.Controls.Window>() as IKeyboardHost;
            host?.ShowKeyboardFor(this);
        }
    }

    // ===== IKeyboardTarget =====
    public void OnKey(string ch)
    {
        if (!IsEditing) return;
        if (ch == "\t") return;
        // 只接受数字、小数点、负号
        if (ch == "." || ch == "-" || (ch.Length == 1 && ch[0] >= '0' && ch[0] <= '9'))
        {
            if (ch == "." && _editBuffer.Contains('.')) return;
            if (ch == "-" && _editBuffer.Length > 0) return;
            if (_editBuffer.Length < 12) EditBuffer += ch;
        }
    }

    public void OnBackspace()
    {
        if (!IsEditing) return;
        if (_editBuffer.Length > 0) EditBuffer = _editBuffer[..^1];
    }

    public void OnSpace() { /* 数值忽略空格 */ }

    public bool OnConfirm()
    {
        Commit();
        return true;  // 收起键盘
    }

    public void OnCancel() => IsEditing = false;

    public void CancelEdit() => IsEditing = false;

    private void Commit()
    {
        if (double.TryParse(_editBuffer, NumberStyles.Float, CultureInfo.InvariantCulture, out var n))
        {
            var clamped = Math.Max(Min, Math.Min(Max, n));
            var rounded = Math.Round(clamped, Decimals);
            var old = Value;
            if (Math.Abs(rounded - old) > 1e-9)
            {
                Value = rounded;
                ValueCommitted?.Invoke(this, (old, rounded));
            }
        }
        IsEditing = false;
    }
}
