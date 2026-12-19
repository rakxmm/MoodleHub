using System.Windows;
using System.Windows.Controls;

namespace MoodleHub.Desktop
{
    /// <summary>Equal cards in as many columns as fit, stretched so the row is always full.</summary>
    public class CardGrid : Panel
    {
        public double MinCardWidth { get; set; } = 220;

        public double Gap { get; set; } = 16;

        protected override Size MeasureOverride(Size available)
        {
            var (columns, width) = Layout(available.Width);
            double height = 0, row = 0;
            for (var i = 0; i < InternalChildren.Count; i++)
            {
                var child = InternalChildren[i];
                child.Measure(new Size(width, double.PositiveInfinity));
                row = Math.Max(row, child.DesiredSize.Height);
                if (i % columns == columns - 1 || i == InternalChildren.Count - 1)
                {
                    height += row + (i >= columns ? Gap : 0);
                    row = 0;
                }
            }
            return new Size(columns * (width + Gap) - Gap, height);
        }

        protected override Size ArrangeOverride(Size final)
        {
            var (columns, width) = Layout(final.Width);
            double top = 0;
            for (var start = 0; start < InternalChildren.Count; start += columns)
            {
                var row = InternalChildren.Cast<UIElement>().Skip(start).Take(columns).ToList();
                var height = row.Max(c => c.DesiredSize.Height);
                for (var i = 0; i < row.Count; i++)
                    row[i].Arrange(new Rect(i * (width + Gap), top, width, height));
                top += height + Gap;
            }
            return final;
        }

        private (int Columns, double Width) Layout(double available)
        {
            if (double.IsInfinity(available))
                return (Math.Max(1, InternalChildren.Count), MinCardWidth);

            var columns = Math.Max(1, (int)((available + Gap) / (MinCardWidth + Gap)));
            return (columns, Math.Max(0, (available + Gap) / columns - Gap));
        }
    }
}
