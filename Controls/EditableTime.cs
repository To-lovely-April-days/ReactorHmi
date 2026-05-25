using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace ReactorHmi.Controls;

/// <summary>
/// HH:MM:SS 可编辑（值是秒数）。点击进入编辑态，请求全局软键盘。
/// 编辑缓冲只接受数字，确认时解释为：从右往左每两位 = 秒/分/时。
/// </summary>
public sealed class EditableTime : TemplatedControl, IKeyboardTarget
{
    public static readonly StyledProperty<int> ValueProperty =
        AvaloniaProperty.Register<EditableTime, int>(nameof(Value),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsEditingProperty =
        AvaloniaProperty.Register<EditableTime, bool>(nameof(IsEditing));

    public static readonly StyledProperty<bool> ActiveProperty =
        AvaloniaProperty.Register<EditableTime, bool>(nameof(Active));

    public static readonly DirectProperty<EditableTime, string> DisplayProperty =
        AvaloniaProperty.RegisterDirect<EditableTime, string>(nameof(Display), o => o.Display);

    public static readonly DirectProperty<EditableTime, string> EditBufferProperty =
        AvaloniaProperty.RegisterDirect<EditableTime, string>(nameof(EditBuffer), o => o._editBuffer);

    public int Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public bool IsEditing { get => GetValue(IsEditingProperty); set => SetValue(IsEditingProperty, value); }
    public bool Active { get => GetValue(ActiveProperty); set => SetValue(ActiveProperty, value); }

    public string Display => Format(Value);

    private string _editBuffer = "";
    public string EditBuffer
    {
        get => _editBuffer;
        private set { var old = _editBuffer; _editBuffer = value; RaisePropertyChanged(EditBufferProperty, old, value); PreviewChanged?.Invoke(this, EventArgs.Empty); }
    }

    // ===== 预览栏 =====
    public string KeyboardTitle => Tag?.ToString() ?? "时间";
    public string KeyboardPreview
    {
        get
        {
            // 把已输入的数字按 HH:MM:SS 右对齐显示
            if (_editBuffer.Length == 0) return "--:--:--";
            var s = _editBuffer.PadLeft(6, '0');
            return $"{s.Substring(0, 2)}:{s.Substring(2, 2)}:{s.Substring(4, 2)}";
        }
    }
    public string? KeyboardUnit => null;
    public event EventHandler? PreviewChanged;

    public event EventHandler<IKeyboardTarget>? EditRequested;
    public event EventHandler<(int oldVal, int newVal)>? ValueCommitted;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
            RaisePropertyChanged(DisplayProperty, "", Display);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEditing)
        {
            IsEditing = true;
            EditBuffer = "";   // 计时器从空开始输入更直观
            EditRequested?.Invoke(this, this);
            var host = this.FindAncestorOfType<Avalonia.Controls.Window>() as IKeyboardHost;
            host?.ShowKeyboardFor(this);
        }
    }

    // ===== IKeyboardTarget =====
    public void OnKey(string ch)
    {
        if (!IsEditing) return;
        if (ch.Length == 1 && ch[0] >= '0' && ch[0] <= '9')
            if (_editBuffer.Length < 6) EditBuffer += ch;
    }

    public void OnBackspace()
    {
        if (!IsEditing) return;
        if (_editBuffer.Length > 0) EditBuffer = _editBuffer[..^1];
    }

    public void OnSpace() { }

    public bool OnConfirm()
    {
        Commit();
        return true;
    }

    public void OnCancel() => IsEditing = false;

    public void CancelEdit() => IsEditing = false;

    private void Commit()
    {
        if (_editBuffer.Length > 0)
        {
            // 从右往左：ss mm hh
            var s = _editBuffer.PadLeft(6, '0');
            var hh = int.Parse(s.Substring(0, 2));
            var mm = int.Parse(s.Substring(2, 2));
            var ss = int.Parse(s.Substring(4, 2));
            var total = hh * 3600 + mm * 60 + ss;
            var old = Value;
            if (total != old)
            {
                Value = total;
                ValueCommitted?.Invoke(this, (old, total));
            }
        }
        IsEditing = false;
    }

    public static string Format(int seconds)
    {
        if (seconds < 0) seconds = 0;
        var h = seconds / 3600;
        var m = seconds % 3600 / 60;
        var s = seconds % 60;
        return $"{h:00}:{m:00}:{s:00}";
    }
}
