# Blog screenshots

Four original **1080 × 2400 PNG** captures from the running Android API 37 emulator, using .NET 11 MAUI, DotMotion BorderBeam 1.0.1, and the direct SkiaSharp connector. Captured on 8 December 2026. No emulator chrome, image resizing, or compositing. Android presentation mode supplies a consistent 10:00 clock and battery indicator.

| Image | Suggested caption | Suggested alt text |
| --- | --- | --- |
| [01 — Overview](01-borderbeam-overview.png) | BorderBeam adds a travelling Spectrum gradient to an ordinary MAUI Border. | DotMotion demo with a glowing rounded card, Spectrum palette selector, and effect, visibility and motion switches. |
| [02 — Settings](02-animation-settings.png) | Tune the beam's length, line width and breathing, with independent contour and glow layers. | Ocean palette preview above controls set to a 2.6-second lap, 84% lit perimeter, 1.8 dp line width and 29% breathing intensity. |
| [03 — Native controls](03-native-controls.png) | Native buttons and text inputs keep their normal behaviour, with press and focus feedback added by BorderBeam. | Glowing native button with one successful click and a focused input containing “Light up your next idea”, with a full gradient outline. |
| [04 — Generated XAML](04-generated-xaml.png) | Copy the current preview's attached-property settings straight into XAML. | Ocean preview above the generated Border XAML and confirmation that the namespace and current settings were copied. |

Use **01** as the introductory image, **02** for customization, **03** for interactions, and **04** alongside an integration/code section. The XAML panel scrolls horizontally in the app, so some long lines extend beyond the visible viewport in screenshot 04.

The files are also packaged, byte-for-byte, in `../DotMotion-blog-screenshots.zip` with this caption sheet.
