# DotMotion Lab

A small **.NET 11 MAUI** playground for [DotMotion BorderBeam](https://github.com/HorusSoftwareUY/DotMotion): a moving gradient border that you can attach to a normal MAUI control, with optional inner and outer glow.

**A big shout-out to [Horus Studio](https://horus.com.uy/) for creating and sharing DotMotion.** The animation in this sample comes from their package. This repository is a separate demo to help you try it, understand the settings, and see how little code is needed to use it.

<img src="docs/screenshots/01-borderbeam-overview.png" width="300" alt="DotMotion Lab showing a Spectrum gradient around a rounded MAUI card and controls for changing the effect." />

## What can I try?

There is one page, with a live card preview that stays visible while you scroll through the settings.

1. **Choose a palette.** Try Spectrum, Aurora, Ocean, Sunset, Ember, Rose, Meadow, Pastel, Moonlight or Graphite.
2. **Compare the three switches.** Attach effect installs or removes the decoration. Light visible fades the light in or out. Motion pauses it while keeping the light visible. All three affect the preview card.
3. **Make it your own.** Change the seconds per lap, how much of the perimeter is lit, the line width and breathing intensity. Turn the contour line, inner glow and outer glow on or off independently. A longer lap duration means slower movement; 0% breathing switches the pulse off.
4. **Try real controls.** Press and hold the native button for press feedback, then release to register a click. Type in the entry to see its full, stationary focus outline. Tap Done to end editing and return to the travelling beam. These examples keep their own settings.
5. **Take the XAML.** The code panel follows the card's current settings. Copy includes the namespace and a standalone card example you can paste into another app with the connector registered. Scroll the code horizontally to see long lines.

Reset returns the card settings to the package defaults.

## Get the DotMotion packages

The main effect package is **[HorusStudio.DotMotion.BorderBeam.Maui on NuGet](https://www.nuget.org/packages/HorusStudio.DotMotion.BorderBeam.Maui/1.0.1)**.

A MAUI app also needs one rendering connector. This demo uses the **[direct SkiaSharp connector](https://www.nuget.org/packages/HorusStudio.DotMotion.Maui.SkiaSharp/1.0.1)**. Both references are pinned to **1.0.1**:

```xml
<PackageReference Include="HorusStudio.DotMotion.BorderBeam.Maui" Version="[1.0.1]" />
<PackageReference Include="HorusStudio.DotMotion.Maui.SkiaSharp" Version="[1.0.1]" />
```

The shared **[HorusStudio.DotMotion.Maui.Core](https://www.nuget.org/packages/HorusStudio.DotMotion.Maui.Core/1.0.1)** package is restored automatically as a dependency. You do not need to add it separately. Horus also offers a DrawnUI connector; install one connector for your app. This sample uses native MAUI controls and direct SkiaSharp throughout.

For the library itself, head to [Horus Studio's DotMotion repository](https://github.com/HorusSoftwareUY/DotMotion) and [integration guide](https://github.com/HorusSoftwareUY/DotMotion/blob/main/QUICKSTART.md).

## How the integration works

Register the connector in `MauiProgram.cs`:

```csharp
using DotMotion;

builder
    .UseMauiApp<App>()
    .UseDotMotionSkiaSharp();
```

Add the attached-property namespace to your page:

```xml
xmlns:dotmotion="clr-namespace:DotMotion.Effects;assembly=DotMotion.BorderBeam.Maui"
```

Then decorate a control inside an existing layout:

```xml
<Grid Padding="24">
    <Border StrokeShape="RoundRectangle 24"
            BackgroundColor="#151D30"
            Padding="24"
            dotmotion:BorderBeam.Palette="Ocean"
            dotmotion:BorderBeam.IsEnabled="True">
        <Label Text="A little light. A lot of character."
               TextColor="White" />
    </Border>
</Grid>
```

`MainPage.xaml` takes this further by binding the attached properties to the sliders, switches and palette picker. The package owns rendering, animation and reduced-motion handling. The sample has no animation timer of its own.

## Run the sample

You need:

- **.NET SDK 11.0.100** with the MAUI workload. `global.json` selects this SDK feature band and allows patch updates.
- **Android:** SDK/API 37, a compatible JDK, and an emulator or device. This sample was built using Android Studio's bundled JDK 21.
- **iOS:** a Mac with the Xcode version required by your .NET 11 iOS workload, plus a simulator or device signing setup.

Clone and restore:

```sh
git clone https://github.com/tonyedwardspz/dot-motion-demo.git
cd dot-motion-demo

dotnet workload restore DotMotionDemo.csproj
dotnet restore DotMotionDemo.csproj
```

Start an Android emulator, then run:

```sh
dotnet build DotMotionDemo.csproj -f net11.0-android -t:Run
```

If the Android toolchain is not detected automatically on macOS, specify its paths:

```sh
dotnet build DotMotionDemo.csproj -f net11.0-android -t:Run \
  -p:JavaSdkDirectory="/Applications/Android Studio.app/Contents/jbr/Contents/Home" \
  -p:AndroidSdkDirectory="$HOME/Library/Android/sdk"
```

For an Apple Silicon iOS simulator, with a compatible Xcode selected and a simulator running:

```sh
dotnet build DotMotionDemo.csproj -f net11.0-ios -t:Run \
  -p:RuntimeIdentifier=iossimulator-arm64
```

You can also open `DotMotionDemo.slnx` in an IDE with .NET 11 MAUI support and choose an Android or iOS target.

Android builds embed managed assemblies, so the signed Debug APK can be installed directly:

```sh
adb install -r bin/Debug/net11.0-android/com.tonyedwards.dotmotiondemo-Signed.apk
```

## Platform support and behaviour

The sample targets **Android and iOS on .NET 11**. DotMotion 1.0.1 supplies .NET 10 mobile assets, which this app consumes. The current effect release supports iOS and Android; Mac Catalyst and Windows are not targets of this demo. On a Mac, run an Android emulator or a compatible iOS simulator to try it.

BorderBeam follows rectangular bounds with uniform corners. The card and button use matching native shapes with automatic effect radius inference. The entry deliberately uses a square contour and opts into removing its own native frame.

Leave space around a control for the outer halo. `GlowPadding` extends drawing bounds; it does not reserve layout space or override ancestor clipping. System reduced motion can keep the light still even when Motion is on. The control's native `IsEnabled` is independent of the attached effect's `IsEnabled`.

## Project guide

| File | What it demonstrates |
| --- | --- |
| [MainPage.xaml](MainPage.xaml) | Live attached-property bindings, the native button and entry, and explanations on the page. |
| [MainPage.xaml.cs](MainPage.xaml.cs) | Native clicks, ending entry focus, copying XAML and opening the library's repository. |
| [PlaygroundViewModel.cs](ViewModels/PlaygroundViewModel.cs) | Observable settings, resetting defaults and generating the current XAML. |
| [MauiProgram.cs](MauiProgram.cs) | Registering the direct SkiaSharp connector. |
| [DotMotionDemo.csproj](DotMotionDemo.csproj) | .NET 11 mobile targets and pinned DotMotion package references. |

## Screenshots for a blog post

Four **1080 × 2400 PNGs**, with suggested captions and alt text, are in [docs/screenshots](docs/screenshots/README.md):

- [Overview and Spectrum preview](docs/screenshots/01-borderbeam-overview.png)
- [Animation and glow settings](docs/screenshots/02-animation-settings.png)
- [Native button and input feedback](docs/screenshots/03-native-controls.png)
- [Generated XAML](docs/screenshots/04-generated-xaml.png)

[Download the complete screenshot set](docs/DotMotion-blog-screenshots.zip).

## Validation

The Android Debug build passed on .NET SDK 11.0.100 / MAUI 11.0.0 with **zero warnings and errors**. The resolved packages include DotMotion BorderBeam, Core and the SkiaSharp connector at 1.0.1, and SkiaSharp 4.148.0.

Android API 37 emulator checks covered rendered pause/resume, visibility and attach/remove behaviour, palette selection, setting changes, a native button click, text entry and focus feedback, and copying the current XAML.

The iOS build was attempted but stopped at the toolchain check: the installed .NET 11 iOS workload requires **Xcode 27.2**, while the development Mac has Xcode 26.x. iOS runtime, physical devices, and Release/AOT builds have not been validated.

## Credit

DotMotion BorderBeam is created by **[Horus Studio](https://github.com/HorusSoftwareUY)** and is [MIT licensed](https://github.com/HorusSoftwareUY/DotMotion/blob/main/LICENSE). Thanks to the Horus team for making the library available to the .NET community.
