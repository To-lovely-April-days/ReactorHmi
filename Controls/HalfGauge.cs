using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ReactorHmi.Controls;

/// <summary>
/// 半圆仪表 - 对应 React 版 HalfGauge。
/// 尺寸 100×62，半径 38，5 个刻度，0 / max 文字在左右下角。
/// 弧从 180°（左）扫到 360°（右），下半圆从外侧画。
/// </summary>
public sealed class HalfGauge : Control
{
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<HalfGauge, double>(nameof(Value), 0d);

    public static readonly StyledProperty<double> MaxProperty =
        AvaloniaProperty.Register<HalfGauge, double>(nameof(Max), 100d);

    static HalfGauge()
    {
        AffectsRender<HalfGauge>(ValueProperty, MaxProperty);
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

    // 控件固有尺寸，与 SVG viewBox 对应
    private const double W = 100;
    private const double H = 62;
    private const double Cx = W / 2;
    private const double Cy = H - 12;
    private const double R = 38;

    protected override Size MeasureOverride(Size availableSize) => new(W, H);
    protected override Size ArrangeOverride(Size finalSize) => new(W, H);

    public override void Render(DrawingContext ctx)
    {
        var pct = Math.Max(0, Math.Min(1, Value / Math.Max(0.0001, Max)));

        const double startA = 180;
        const double endA = 360;
        var fillA = startA + (endA - startA) * pct;

        var (sx, sy) = ToXY(startA, R);
        var (ex, ey) = ToXY(endA, R);
        var (fx, fy) = ToXY(fillA, R);

        // ---- 背景弧 ----
        var bgArc = new StreamGeometry();
        using (var c = bgArc.Open())
        {
            c.BeginFigure(new Point(sx, sy), false);
            c.ArcTo(new Point(ex, ey), new Size(R, R), 0, true, SweepDirection.Clockwise);
            c.EndFigure(false);
        }
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)), 5)
        {
            LineCap = PenLineCap.Flat
        }, bgArc);

        // ---- 填充弧（红） ----
        if (pct > 0)
        {
            var fillArc = new StreamGeometry();
            using (var c = fillArc.Open())
            {
                c.BeginFigure(new Point(sx, sy), false);
                // 当 pct > 0.5 时需要 isLargeArc - 但因为半圆总弧度 = 180°，pct=1 时 fillA-startA=180°
                // 实际上从 startA 到 fillA，角度 = (endA-startA)*pct = 180*pct，永远 <=180°
                // 所以 isLargeArc 永远为 false
                c.ArcTo(new Point(fx, fy), new Size(R, R), 0, false, SweepDirection.Clockwise);
                c.EndFigure(false);
            }
            ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromRgb(0xA4, 0x16, 0x26)), 5)
            {
                LineCap = PenLineCap.Flat
            }, fillArc);
        }

        // ---- 5 个刻度 ----
        var tickPen = new Pen(new SolidColorBrush(Color.FromRgb(0xBE, 0xBE, 0xBE)), 1);
        for (var i = 0; i <= 4; i++)
        {
            var a = startA + (endA - startA) * (i / 4.0);
            var (x1, y1) = ToXY(a, R - 4);
            var (x2, y2) = ToXY(a, R + 3);
            ctx.DrawLine(tickPen, new Point(x1, y1), new Point(x2, y2));
        }

        // ---- 0 / max 文字 ----
        // 原 SVG: text x = cx + (r+8) * cos(180°) = cx - 46，textAnchor=start
        //         text x = cx + (r+8) * cos(0)   = cx + 46，textAnchor=end
        // Avalonia 的 FormattedText 默认是 left align，所以要换算
        var labelTypeface = new Typeface("Inter", FontStyle.Normal, FontWeight.Bold);
        var labelBrush = new SolidColorBrush(Color.FromRgb(0x7E, 0x7E, 0x7E));

        var zero = new FormattedText("0", System.Globalization.CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight, labelTypeface, 9, labelBrush);
        // 起点 x = cx + (r+8)*cos(180°) = cx - 46（这是 textAnchor=start 的起点）
        ctx.DrawText(zero, new Point(Cx - (R + 8), H - 1 - zero.Height + 2));
        // 上面的 baseline 调整：原 SVG y=H-1 是 baseline，FormattedText 是 top-left，所以减去 height

        var maxText = new FormattedText(Max.ToString("0.##"), System.Globalization.CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight, labelTypeface, 9, labelBrush);
        // textAnchor=end，所以右端点在 cx + (r+8)，起点 = 右端点 - text 宽
        ctx.DrawText(maxText, new Point(Cx + (R + 8) - maxText.Width, H - 1 - maxText.Height + 2));

        // ---- 指针 ----
        if (pct > 0)
        {
            var (nx, ny) = ToXY(fillA, R - 11);
            var needlePen = new Pen(new SolidColorBrush(Color.FromRgb(0x25, 0x28, 0x2B)), 2)
            {
                LineCap = PenLineCap.Round
            };
            ctx.DrawLine(needlePen, new Point(Cx, Cy), new Point(nx, ny));
        }

        // ---- 中心圆点 ----
        ctx.DrawEllipse(new SolidColorBrush(Color.FromRgb(0x25, 0x28, 0x2B)), null,
            new Point(Cx, Cy), 4, 4);
    }

    private static (double X, double Y) ToXY(double angleDeg, double r)
    {
        var rad = angleDeg * Math.PI / 180.0;
        return (Cx + r * Math.Cos(rad), Cy + r * Math.Sin(rad));
    }
}
