using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop
{
    public partial class MainWindow : Window
    {
        private static readonly TimeSpan AnimationLength = TimeSpan.FromMilliseconds(220);

        private readonly ShellViewModel _shell;
        private PageViewModel? _page;

        public MainWindow(ShellViewModel shell, ThemeService theme)
        {
            InitializeComponent();
            DataContext = shell;

            _shell = shell;
            _shell.PropertyChanged += OnShellChanged;
            SourceInitialized += (_, _) => theme.ApplyTitleBar(this);
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
            {
                SearchBox.Focus();
                SearchBox.SelectAll();
                e.Handled = true;
            }
            base.OnPreviewKeyDown(e);
        }

        private void OnShellChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(ShellViewModel.Current))
                return;

            if (_page != null)
                _page.ScrollOffset = PageScroll.VerticalOffset;

            _page = _shell.Current;
            RestoreScroll(_page);

            if (SystemParameters.ClientAreaAnimation)
                Animate();
        }

        private void RestoreScroll(PageViewModel? page)
        {
            PageScroll.ScrollToTop();

            // The new page has no height before its layout, so the old position can only be restored after it
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
            {
                if (page != null && page == _page)
                    PageScroll.ScrollToVerticalOffset(page.ScrollOffset);
            });
        }

        private void Animate()
        {
            var shift = new TranslateTransform();
            PageHost.RenderTransform = shift;
            shift.BeginAnimation(TranslateTransform.YProperty, CreateAnimation(10, 0));
            PageHost.BeginAnimation(OpacityProperty, CreateAnimation(0, 1));
        }

        private static DoubleAnimation CreateAnimation(double from, double to)
            => new DoubleAnimation(from, to, AnimationLength)
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };
    }
}
