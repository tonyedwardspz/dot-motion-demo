using System.ComponentModel;
using System.Runtime.CompilerServices;
using DotMotion;

namespace DotMotionDemo.ViewModels;

public sealed class PlaygroundViewModel : INotifyPropertyChanged
{
    private BorderBeamPalette palette = BorderBeamPalette.Spectrum;
    private bool effectEnabled = true, active = true, animating = true;
    private bool lineEnabled = true, innerGlow = true, outerGlow = true;
    private double duration = 2.6, lengthRatio = .47, lineWidth = 1, pulseAmount;
    private string message = string.Empty;
    private int presses;

    public IReadOnlyList<BorderBeamPalette> Palettes { get; } = Enum.GetValues<BorderBeamPalette>();
    public BorderBeamPalette Palette { get => palette; set => Set(ref palette, value); }
    public bool EffectEnabled { get => effectEnabled; set => Set(ref effectEnabled, value); }
    public bool Active { get => active; set => Set(ref active, value); }
    public bool Animating { get => animating; set => Set(ref animating, value); }
    public bool LineEnabled { get => lineEnabled; set => Set(ref lineEnabled, value); }
    public bool InnerGlow { get => innerGlow; set => Set(ref innerGlow, value); }
    public bool OuterGlow { get => outerGlow; set => Set(ref outerGlow, value); }
    public double Duration { get => duration; set => Set(ref duration, Math.Round(value, 1)); }
    public double LengthRatio { get => lengthRatio; set => Set(ref lengthRatio, Math.Round(value, 2)); }
    public double LineWidth { get => lineWidth; set => Set(ref lineWidth, Math.Round(value, 1)); }
    public double PulseAmount { get => pulseAmount; set => Set(ref pulseAmount, Math.Round(value, 2)); }
    public string Message { get => message; set => Set(ref message, value); }
    public string ButtonResult => presses == 0 ? "Press the button. Its native click still works." : $"Native button clicked {presses} {(presses == 1 ? "time" : "times")}.";
    public string PreviewState => !EffectEnabled ? "EFFECT REMOVED" : !Active ? "LIGHT HIDDEN" : !Animating ? "MOTION PAUSED" : "LIVE PREVIEW";

    // The snippet is a standalone card example. It deliberately uses literal values
    // so it can be pasted into another page without this sample's view model.
    public string XamlSnippet => FormattableString.Invariant($"""
        <Border StrokeShape="RoundRectangle 24"
                BackgroundColor="#151D30"
                Padding="24"
                dotmotion:BorderBeam.IsEnabled="{EffectEnabled}"
                dotmotion:BorderBeam.IsActive="{Active}"
                dotmotion:BorderBeam.IsAnimating="{Animating}"
                dotmotion:BorderBeam.Palette="{Palette}"
                dotmotion:BorderBeam.Duration="{Duration:0.0}"
                dotmotion:BorderBeam.LengthRatio="{LengthRatio:0.00}"
                dotmotion:BorderBeam.LineEnabled="{LineEnabled}"
                dotmotion:BorderBeam.LineWidth="{LineWidth:0.0}"
                dotmotion:BorderBeam.InnerGlowEnabled="{InnerGlow}"
                dotmotion:BorderBeam.OuterGlowEnabled="{OuterGlow}"
                dotmotion:BorderBeam.PulseAmount="{PulseAmount:0.00}">
            <Label Text="A little light. A lot of character."
                   TextColor="White" />
        </Border>
        """);

    public void RecordPress()
    {
        presses++;
        PropertyChanged?.Invoke(this, new(nameof(ButtonResult)));
    }

    public void Reset()
    {
        Palette = BorderBeamPalette.Spectrum;
        EffectEnabled = Active = Animating = LineEnabled = InnerGlow = OuterGlow = true;
        Duration = 2.6;
        LengthRatio = .47;
        LineWidth = 1;
        PulseAmount = 0;
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new(name));
        if (name == nameof(Message)) return;
        PropertyChanged?.Invoke(this, new(nameof(XamlSnippet)));
        PropertyChanged?.Invoke(this, new(nameof(PreviewState)));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
