using Microsoft.Maui.Layouts;

namespace Plugin.Maui.PillEntry;

internal sealed class PillWrapLayout : Layout
{
    public static readonly BindableProperty SpacingProperty =
        BindableProperty.Create(nameof(Spacing), typeof(double), typeof(PillWrapLayout), 6d, propertyChanged: OnLayoutPropertyChanged);

    public static readonly BindableProperty MinimumInputWidthProperty =
        BindableProperty.Create(nameof(MinimumInputWidth), typeof(double), typeof(PillWrapLayout), 80d, propertyChanged: OnLayoutPropertyChanged);

    public double Spacing
    {
        get => (double)GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    public double MinimumInputWidth
    {
        get => (double)GetValue(MinimumInputWidthProperty);
        set => SetValue(MinimumInputWidthProperty, value);
    }

    protected override ILayoutManager CreateLayoutManager() => new PillWrapLayoutManager(this);

    static void OnLayoutPropertyChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((IView)bindable).InvalidateMeasure();
}

internal sealed class PillWrapLayoutManager(PillWrapLayout layout) : LayoutManager(layout)
{
    public override Size Measure(double widthConstraint, double heightConstraint)
    {
        var padding = layout.Padding;
        var available = Math.Max(0, widthConstraint - padding.HorizontalThickness);

        foreach (var child in layout)
        {
            if (child.Visibility != Visibility.Collapsed)
                child.Measure(available, double.PositiveInfinity);
        }

        var content = Place(available, null);
        var view = (IView)layout;
        var width = double.IsInfinity(widthConstraint) ? content.Width + padding.HorizontalThickness : widthConstraint;
        var height = content.Height + padding.VerticalThickness;

        return new Size(
            ResolveConstraints(widthConstraint, view.Width, width, view.MinimumWidth, view.MaximumWidth),
            ResolveConstraints(heightConstraint, view.Height, height, view.MinimumHeight, view.MaximumHeight));
    }

    public override Size ArrangeChildren(Rect bounds)
    {
        var padding = layout.Padding;
        var available = Math.Max(0, bounds.Width - padding.HorizontalThickness);
        var content = Place(available, new Point(bounds.X + padding.Left, bounds.Y + padding.Top));

        return new Size(bounds.Width, content.Height + padding.VerticalThickness);
    }

    Size Place(double width, Point? origin)
    {
        var spacing = layout.Spacing;
        var row = new List<(IView View, double Width)>();
        double rowWidth = 0, top = 0, widest = 0;

        void CompleteRow()
        {
            if (row.Count == 0)
                return;

            var rowHeight = row.Max(item => item.View.DesiredSize.Height);

            if (origin is { } start)
            {
                var x = start.X;
                foreach (var (view, viewWidth) in row)
                {
                    var height = view.DesiredSize.Height;
                    view.Arrange(new Rect(x, start.Y + top + (rowHeight - height) / 2, viewWidth, height));
                    x += viewWidth + spacing;
                }
            }

            widest = Math.Max(widest, rowWidth);
            top += rowHeight + spacing;
            row.Clear();
            rowWidth = 0;
        }

        foreach (var child in layout)
        {
            if (child.Visibility == Visibility.Collapsed)
                continue;

            var isInput = child is PillEntryInput;
            var minimumWidth = isInput
                ? double.IsInfinity(width) ? Math.Max(layout.MinimumInputWidth, child.DesiredSize.Width) : Math.Min(layout.MinimumInputWidth, width)
                : Math.Min(child.DesiredSize.Width, width);

            var offset = row.Count == 0 ? 0 : rowWidth + spacing;
            if (row.Count > 0 && offset + minimumWidth > width)
            {
                CompleteRow();
                offset = 0;
            }

            var childWidth = isInput && !double.IsInfinity(width) ? width - offset : minimumWidth;
            row.Add((child, childWidth));
            rowWidth = offset + childWidth;
        }

        CompleteRow();

        return new Size(widest, Math.Max(0, top - spacing));
    }
}
