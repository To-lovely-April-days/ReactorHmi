using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace ReactorHmi.Controls;

/// <summary>
/// 底栏菜单 - 顶部 LED + 底部红色下划线（active 态）。
/// </summary>
public sealed class NavPill : TemplatedControl
{
    public static readonly StyledProperty<string?> EnTextProperty =
        AvaloniaProperty.Register<NavPill, string?>(nameof(EnText));

    public static readonly StyledProperty<string?> ZhTextProperty =
        AvaloniaProperty.Register<NavPill, string?>(nameof(ZhText));

    public static readonly StyledProperty<Geometry?> IconDataProperty =
        AvaloniaProperty.Register<NavPill, Geometry?>(nameof(IconData));

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<NavPill, bool>(nameof(IsActive));

    public string? EnText { get => GetValue(EnTextProperty); set => SetValue(EnTextProperty, value); }
    public string? ZhText { get => GetValue(ZhTextProperty); set => SetValue(ZhTextProperty, value); }
    public Geometry? IconData { get => GetValue(IconDataProperty); set => SetValue(IconDataProperty, value); }
    public bool IsActive { get => GetValue(IsActiveProperty); set => SetValue(IsActiveProperty, value); }
}
