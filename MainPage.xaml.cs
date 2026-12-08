using DotMotionDemo.ViewModels;

namespace DotMotionDemo;

public partial class MainPage : ContentPage
{
    private readonly PlaygroundViewModel viewModel = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnResetClicked(object? sender, EventArgs e) => viewModel.Reset();
    private void OnDemoClicked(object? sender, EventArgs e) => viewModel.RecordPress();
    private void OnEntryCompleted(object? sender, EventArgs e) => DemoEntry.Unfocus();

    private async void OnCopyClicked(object? sender, EventArgs e)
    {
        const string xmlNamespace = "xmlns:dotmotion=\"clr-namespace:DotMotion.Effects;assembly=DotMotion.BorderBeam.Maui\"";
        try
        {
            await Clipboard.Default.SetTextAsync($"<!-- Add to the page root: {xmlNamespace} -->\n{viewModel.XamlSnippet}");
            CopyStatus.Text = "Copied the namespace and current card XAML.";
            SemanticScreenReader.Default.Announce(CopyStatus.Text);
        }
        catch (Exception)
        {
            CopyStatus.Text = "Clipboard unavailable. The XAML is shown above.";
        }
    }

    private async void OnRepositoryClicked(object? sender, EventArgs e)
    {
        if (!await Launcher.Default.TryOpenAsync(new Uri("https://github.com/HorusSoftwareUY/DotMotion")))
            await DisplayAlertAsync("DotMotion", "Visit github.com/HorusSoftwareUY/DotMotion for the source and documentation.", "OK");
    }
}
