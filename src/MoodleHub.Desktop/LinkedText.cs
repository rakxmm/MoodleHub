using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop
{
    /// <summary>Fills a TextBlock with text and links: local:LinkedText.Parts="{Binding ...}".</summary>
    public static class LinkedText
    {
        public static readonly DependencyProperty PartsProperty = DependencyProperty.RegisterAttached(
            "Parts", typeof(IReadOnlyList<TextPart>), typeof(LinkedText), new PropertyMetadata(null, OnPartsChanged));

        public static IReadOnlyList<TextPart>? GetParts(DependencyObject target)
            => (IReadOnlyList<TextPart>?)target.GetValue(PartsProperty);

        public static void SetParts(DependencyObject target, IReadOnlyList<TextPart>? value)
            => target.SetValue(PartsProperty, value);

        private static void OnPartsChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            var inlines = ((TextBlock)target).Inlines;
            inlines.Clear();
            inlines.AddRange((e.NewValue as IReadOnlyList<TextPart> ?? []).Select(ToInline));
        }

        private static Inline ToInline(TextPart part)
        {
            var run = new Run(part.Text);
            if (part.Url == null)
                return run;

            // The text of a link can say anything, the address under the mouse is the real one
            var link = new Hyperlink(run) { ToolTip = part.Url, TextDecorations = null };
            link.SetResourceReference(TextElement.ForegroundProperty, "AccentTextBrush");
            link.Click += (_, _) => Browser.Open(part.Url);
            return link;
        }
    }
}
