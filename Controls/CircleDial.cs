using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ReactorHmi.Controls;

/// <summary>
/// 圆形仪表 - 对应 React 版 CircleDial。
/// 尺寸 90×90，半径 38，12 个刻度（每 30°），从 -90°（顶部）顺时针。
/// </summary>
public sealed class CircleDial : Control
{
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<CircleDial, double>(nameof(Value), 0d);

    public static readonly StyledProperty<double> MaxProperty =
        AvaloniaProperty.Register<CircleDial, double>(nameof(Max), 1000d);

    static CircleDial()
    {
        AffectsRender<CircleDial>(ValueProperty, MaxProperty);
    }

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Max
    {
        get => GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    private const double W = 90;
    private const double H = 90;
    private const double Cx = W / 2;
    private const double Cy = H / 2;
    private const double R = 38;

    protected override Size MeasureOverride(Size availableSize) => new(W, H);
    protected override Size ArrangeOverride(Size finalSize) => new(W, H);

    public override void Render(DrawingContext ctx)
    {
        var pct = Math.Max(0, Math.Min(1, Value / Math.Max(0.0001, Max)));

        // 外圈
        ctx.DrawEllipse(null,
            new Pen(new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)), 2),
            new Point(Cx, Cy), R, R);

        // 12 刻度
        var tickPen = new Pen(new SolidColorBrush(Color.FromRgb(0xBE, 0xBE, 0xBE)), 1);
        for (var i = 0; i < 12; i++)
        {
            var a = (i / 12.0 * 360 - 90) * Math.PI / 180.0;
            var x1 = Cx + (R - 3) * Math.Cos(a);
            var y1 = Cy + (R - 3) * Math.Sin(a);
            var x2 = Cx + (R + 2) * Math.Cos(a);
            var y2 = Cy + (R + 2) * Math.Sin(a);
            ctx.DrawLine(tickPen, new Point(x1, y1), new Point(x2, y2));
        }

        // 指针
        var nA = (pct * 360 - 90) * Math.PI / 180.0;
        var nx = Cx + (R - 9) * Math.Cos(nA);
        var ny = Cy + (R - 9) * Math.Sin(nA);
        ctx.DrawLine(
            new Pen(new SolidColorBrush(Color.FromRgb(0xA4, 0x16, 0x26)), 2.5)
            {
                LineCap = PenLineCap.Round
            },
            new Point(Cx, Cy), new Point(nx, ny));

        // 中心
        ctx.DrawEllipse(new SolidColorBrush(Color.FromRgb(0x25, 0x28, 0x2B)), null,
            new Point(Cx, Cy), 4, 4);
    }
}
