using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace RyzenTune.Controls;

public sealed class SparklineControl : Control
{
    public static readonly DirectProperty<SparklineControl, IEnumerable<double>?> ValuesProperty =
        AvaloniaProperty.RegisterDirect<SparklineControl, IEnumerable<double>?>(
            nameof(Values),
            control => control.Values,
            (control, value) => control.Values = value);

    public static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<SparklineControl, IBrush?>(nameof(Stroke));

    private IEnumerable<double>? _values;

    public IEnumerable<double>? Values
    {
        get => _values;
        set
        {
            if (ReferenceEquals(_values, value)) return;
            if (_values is INotifyCollectionChanged oldCollection)
                oldCollection.CollectionChanged -= ValuesChanged;
            SetAndRaise(ValuesProperty, ref _values, value);
            if (_values is INotifyCollectionChanged newCollection)
                newCollection.CollectionChanged += ValuesChanged;
            InvalidateVisual();
        }
    }

    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var bounds = new Rect(Bounds.Size);
        context.DrawRectangle(new SolidColorBrush(Color.Parse("#0B111A")), null, bounds, 6, 6);

        var gridPen = new Pen(new SolidColorBrush(Color.Parse("#1F2A38")), 1);
        context.DrawLine(gridPen, new Point(0, bounds.Height / 2), new Point(bounds.Width, bounds.Height / 2));

        var values = Values?.Where(double.IsFinite).ToArray() ?? [];
        if (values.Length == 0 || bounds.Width <= 2 || bounds.Height <= 2) return;

        var minimum = values.Min();
        var maximum = values.Max();
        if (Math.Abs(maximum - minimum) < 0.001)
        {
            minimum -= 1;
            maximum += 1;
        }

        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            for (var index = 0; index < values.Length; index++)
            {
                var x = values.Length == 1 ? bounds.Width : index * bounds.Width / (values.Length - 1);
                var y = bounds.Height - ((values[index] - minimum) / (maximum - minimum) * (bounds.Height - 8)) - 4;
                var point = new Point(x, y);
                if (index == 0) path.BeginFigure(point, false);
                else path.LineTo(point);
            }
        }

        context.DrawGeometry(null, new Pen(Stroke ?? Brushes.DodgerBlue, 2), geometry);
    }

    private void ValuesChanged(object? sender, NotifyCollectionChangedEventArgs e) => InvalidateVisual();
}
