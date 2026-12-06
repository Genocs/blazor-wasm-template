# Customize colors and fonts

This guide explains how to customize the visual theme of a Blazor WebAssembly application created from this template.

The template uses MudBlazor themes for both light and dark modes. Theme settings are divided between application defaults and user preferences:

- **Application defaults** define the initial brand colors, surfaces, and typography.
- **User preferences** are stored in the browser and can override the primary color, secondary color, dark mode, and border radius.
- **Component overrides** should be used sparingly for a page or control that intentionally differs from the shared theme.

## Theme entry points

| File | Responsibility |
| --- | --- |
| [CustomColors.cs](../src/template/src/Infrastructure/Themes/CustomColors.cs) | Light and dark brand color constants and the Theme Manager color list |
| [LightTheme.cs](../src/template/src/Infrastructure/Themes/LightTheme.cs) | Light palette, layout, and typography configuration |
| [DarkTheme.cs](../src/template/src/Infrastructure/Themes/DarkTheme.cs) | Dark palette, layout, and typography configuration |
| [CustomTypography.cs](../src/template/src/Infrastructure/Themes/CustomTypography.cs) | Font family, size, weight, line height, and letter spacing |
| [index.html](../src/template/src/Client/wwwroot/index.html) | External font loading |
| [ClientPreference.cs](../src/template/src/Infrastructure/Preferences/ClientPreference.cs) | Persisted theme preferences |
| [BaseLayout.razor.cs](../src/template/src/Client/Shared/BaseLayout.razor.cs) | Applies the selected theme and runtime preference values |
| [ThemeDrawer.razor.cs](../src/template/src/Client/Components/ThemeManager/ThemeDrawer.razor.cs) | Handles Theme Manager changes |

## Customize the default colors

Start with [CustomColors.cs](../src/template/src/Infrastructure/Themes/CustomColors.cs). The `Light` and `Dark` nested classes contain the application's default color roles:

```csharp
public static class Light
{
    public const string Primary = "#3eaf7c";
    public const string Secondary = "#2196f3";
    public const string Background = "#FFF";
    public const string AppbarBackground = "#FFF";
    public const string AppbarText = "#6e6e6e";
}

public static class Dark
{
    public const string Primary = "#3eaf7c";
    public const string Secondary = "#2196f3";
    public const string Background = "#1b1f22";
    public const string AppbarBackground = "#1b1f22";
    public const string DrawerBackground = "#121212";
    public const string Surface = "#202528";
    public const string Disabled = "#545454";
}
```

Replace these values with the application's brand colors. Use normal hex, RGB, RGBA, or other CSS/MudBlazor-supported color strings.

Common roles are:

- `Primary`: main actions, active states, links, progress indicators, and page accents.
- `Secondary`: supporting actions and secondary controls.
- `Background`: the page canvas.
- `Surface`: cards and elevated surfaces.
- `AppbarBackground` and `AppbarText`: application bar colors.
- `DrawerBackground` and `DrawerText`: navigation drawer colors.
- `TextPrimary`, `TextSecondary`, and `TextDisabled`: text hierarchy.
- `Success`, `Warning`, `Error`, and `Info`: feedback and validation states.

The light and dark themes consume these constants in [LightTheme.cs](../src/template/src/Infrastructure/Themes/LightTheme.cs) and [DarkTheme.cs](../src/template/src/Infrastructure/Themes/DarkTheme.cs).

### Add or remove Theme Manager color choices

The Theme Manager uses `CustomColors.ThemeColors`:

```csharp
public static readonly List<string> ThemeColors =
[
    Light.Primary,
    Colors.Blue.Default,
    Colors.BlueGray.Default,
    Colors.Purple.Default,
    // Add or remove choices here.
];
```

Add application-approved brand colors to this list if they should be selectable from the theme drawer. The list only controls the preset choices; a default can be changed in `CustomColors.Light.Primary` and `CustomColors.Light.Secondary`.

### Runtime primary and secondary overrides

The Theme Manager saves the selected colors in `ClientPreference` and applies them in [BaseLayout.razor.cs](../src/template/src/Client/Shared/BaseLayout.razor.cs):

```csharp
_currentTheme.PaletteLight.Primary = themePreference.PrimaryColor;
_currentTheme.PaletteLight.Secondary = themePreference.SecondaryColor;
```

The defaults are declared in [ClientPreference.cs](../src/template/src/Infrastructure/Preferences/ClientPreference.cs):

```csharp
public string PrimaryColor { get; set; } = CustomColors.Light.Primary;
public string SecondaryColor { get; set; } = CustomColors.Light.Secondary;
```

If the application must enforce brand colors and disallow runtime changes, remove or disable the primary and secondary controls in [ThemeDrawer.razor](../src/template/src/Client/Components/ThemeManager/ThemeDrawer.razor), and keep `SetCurrentTheme` aligned with the static defaults.

### Dark palette settings

[DarkTheme.cs](../src/template/src/Infrastructure/Themes/DarkTheme.cs) defines both `PaletteLight` and `PaletteDark`. Keep the brand primary and secondary values visually accessible in both palettes. Then verify text, borders, disabled controls, and elevation surfaces against the dark background.

Avoid using the same text color for both normal and disabled states. In particular, review:

- `TextPrimary`
- `TextSecondary`
- `TextDisabled`
- `ActionDefault`
- `ActionDisabled`
- `ActionDisabledBackground`
- `Divider`
- `TableLines`

## Customize fonts

The template loads Nunito through Google Fonts and applies it through `CustomTypography.GNXTypography`.

Both locations must be updated together:

1. Add or change the font link in [index.html](../src/template/src/Client/wwwroot/index.html).
2. Replace or update the font family array in [CustomTypography.cs](../src/template/src/Infrastructure/Themes/CustomTypography.cs).

The current loading declaration is:

```html
<link href="https://fonts.googleapis.com/css?family=Nunito:400,500,600,700,800&display=swap"
      rel="stylesheet" />
```

The current MudBlazor typography declaration is:

```csharp
private static readonly string[] NunitoFontFamily =
[
    "Nunito",
    "Helvetica",
    "Arial",
    "sans-serif"
];
```

To switch to a font named `Inter`, for example:

```html
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap"
      rel="stylesheet" />
```

```csharp
private static readonly string[] FontFamily =
[
    "Inter",
    "Helvetica",
    "Arial",
    "sans-serif"
];
```

Replace every `NunitoFontFamily` assignment in `CustomTypography.GNXTypography` with `FontFamily`. Keeping a generic fallback such as `sans-serif` prevents text layout failures if the web font cannot load.

### Typography variants

[CustomTypography.cs](../src/template/src/Infrastructure/Themes/CustomTypography.cs) defines the font family and dimensions for:

- `Default`
- `H1` through `H6`
- `Button`
- `Body1` and `Body2`
- `Caption`
- `Subtitle1` and `Subtitle2`

Each variant can customize:

- `FontFamily`
- `FontSize`
- `FontWeight`
- `LineHeight`
- `LetterSpacing`

For example:

```csharp
Default = new DefaultTypography()
{
    FontFamily = FontFamily,
    FontSize = ".875rem",
    FontWeight = "400",
    LineHeight = "1.43",
    LetterSpacing = ".01071em"
};
```

Font weights in the CSS link and in `FontWeight` must be compatible. For example, do not configure a weight of `700` unless the loaded font stylesheet includes weight `700`.

To use only a subset of variants, keep the shared font family array but adjust only the variants that need a different size or weight. Avoid setting inline typography styles on individual components unless that component is intentionally exceptional.

### Host a font locally

For applications that must not depend on Google Fonts, place the font files in `Client/wwwroot` and declare them in `index.html`:

```html
<style>
    @font-face {
        font-family: "Inter";
        src: url("fonts/inter-regular.woff2") format("woff2");
        font-style: normal;
        font-weight: 400;
        font-display: swap;
    }
</style>
```

Add a separate `@font-face` rule for every font weight that MudBlazor or the application uses. Then use the same family name in `CustomTypography.cs`.

## Customize border radius

Both theme classes set `DefaultBorderRadius` to `5px`, and [ClientPreference.cs](../src/template/src/Infrastructure/Preferences/ClientPreference.cs) persists a border-radius value of `5`.

[BaseLayout.razor.cs](../src/template/src/Client/Shared/BaseLayout.razor.cs) reapplies the preference when the theme changes:

```csharp
_currentTheme.LayoutProperties.DefaultBorderRadius =
    $"{themePreference.BorderRadius}px";
```

Change the default in both places to keep first-load and runtime behavior consistent. The Theme Manager slider in [ThemeDrawer.razor](../src/template/src/Client/Components/ThemeManager/ThemeDrawer.razor) can then alter the persisted value.

## Runtime theme flow

1. `BaseLayout` reads `ClientPreference` from the preferences service.
2. It creates `LightTheme` or `DarkTheme` based on `IsDarkMode`.
3. It applies the persisted primary, secondary, border radius, and RTL values.
4. `ThemeDrawer` updates the preference and invokes `ThemePreferenceChanged`.
5. `BaseLayout` recreates the theme and saves the preference.

For a first implementation or to reset the selected theme, clear the browser-local data used by the preferences service or use a known default `ClientPreference`.

## Component overrides

MudBlazor component parameters can override a theme locally:

```razor
<MudButton Color="Color.Primary" Variant="Variant.Filled">
    Save
</MudButton>
```

Use component parameters for state or component semantics, not to duplicate the complete brand palette. Repeated inline colors in Razor files make theme changes harder to maintain.

For a one-off CSS override, prefer a scoped stylesheet next to the component. Keep shared brand rules in `CustomColors`, `LightTheme`, `DarkTheme`, and `CustomTypography`.

## Verification checklist

After changing colors or fonts:

1. Build and run the application.
2. Check every theme variant:
   - Light mode
   - Dark mode
   - Persisted Theme Manager selection
   - A first-load/default preference
3. Check representative UI surfaces:
   - App bar and navigation drawer
   - Buttons and icon buttons
   - Inputs, validation messages, switches, and checkboxes
   - Tables and table hover/striped states
   - Cards and dialogs
   - Snackbar and loading indicators
   - Headings and body text
4. Confirm sufficient contrast for normal text, large text, disabled controls, and focus indicators.
5. Confirm the selected font loads in the browser and has a working fallback.
6. Test desktop and mobile layouts, including long localized text.
7. Clear or replace browser preferences when verifying changed defaults.
