using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace ReactorHmi.Controls;

/// <summary>
/// 工业风开关卡片：左侧图标方块 + 中间名称/状态 + 右侧 toggle。
/// 整卡可点击，激活后红边 + 红 toggle + LED 绿点呼吸。
/// </summary>
public sealed class OpCard : TemplatedControl
{
    public static readonly StyledProperty<string?> NameZhProperty =
        AvaloniaProperty.Register<OpCard, string?>(nameof(NameZh));

    public static readonly StyledProperty<string?> NameEnProperty =
        AvaloniaProperty.Register<OpCard, string?>(nameof(NameEn));

    public static readonly StyledProperty<bool> IsOnProperty =
        AvaloniaProperty.Register<OpCard, bool>(nameof(IsOn),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<Geometry?> IconDataProperty =
        AvaloniaProperty.Register<OpCard, Geometry?>(nameof(IconData));

    public static readonly StyledProperty<string?> OnTextProperty =
        AvaloniaProperty.Register<OpCard, string?>(nameof(OnText), "ON · 运行中");

    public static readonly StyledProperty<string?> OffTextProperty =
        AvaloniaProperty.Register<OpCard, string?>(nameof(OffText), "OFF · 已停止");

    public static readonly DirectProperty<OpCard, string> CurrentStateTextProperty =
        AvaloniaProperty.RegisterDirect<OpCard, string>(
            nameof(CurrentStateText),
            o => o.CurrentStateText);

    public string? NameZh { get => GetValue(NameZhProperty); set => SetValue(NameZhProperty, value); }
    public string? NameEn { get => GetValue(NameEnProperty); set => SetValue(NameEnProperty, value); }
    public bool IsOn { get => GetValue(IsOnProperty); set => SetValue(IsOnProperty, value); }
    public Geometry? IconData { get => GetValue(IconDataProperty); set => SetValue(IconDataProperty, value); }
    public string? OnText { get => GetValue(OnTextProperty); set => SetValue(OnTextProperty, value); }
    public string? OffText { get => GetValue(OffTextProperty); set => SetValue(OffTextProperty, value); }

    public string CurrentStateText => IsOn ? OnText ?? "" : OffText ?? "";

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOnProperty
            || change.Property == OnTextProperty
            || change.Property == OffTextProperty)
        {
            RaisePropertyChanged(CurrentStateTextProperty, "", CurrentStateText);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        IsOn = !IsOn;
    }
}
