using System.Windows.Data;

namespace MoodleHub.Desktop.Languages
{
    /// <summary>A text in XAML: {l:Text Settings} shows <see cref="Strings.Settings"/> in the chosen language.</summary>
    public class TextExtension : Binding
    {
        public TextExtension(string name) : base($"{nameof(Translator.Strings)}.{name}")
        {
            Source = Translator.Instance;
            Mode = BindingMode.OneWay;
        }
    }
}
