# GlassDesk

GlassDesk is an open-source desktop enhancement for Windows that adds a clean, glassy, macOS-inspired desktop experience without replacing Windows.

It includes a floating dock, top status bar, app launcher, widgets, quick settings, and theme support.

GlassDesk is designed to be beautiful, lightweight, customizable, and safe to use.

## Requirements

- Windows 11 (22H2 or newer recommended)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Windows App SDK / WinUI 3 workload](https://learn.microsoft.com/windows/apps/windows-app-sdk/set-up-your-development-environment)

## Build

```powershell
git clone https://github.com/your-org/glassdesk.git
cd glassdesk
dotnet restore GlassDesk.sln
dotnet build GlassDesk.sln -c Release
```

## Run

```powershell
dotnet run --project src/GlassDesk.App/GlassDesk.App.csproj
```

On first launch, GlassDesk creates `%LocalAppData%\GlassDesk\config.json` seeded from the defaults in `docs/config.example.json`.

## MVP features (v0.1)

- System tray icon with quick actions
- Frosted glass dock with pinned and running apps
- Top bar with date/time and system status placeholders
- Launcher (`Ctrl+Alt+Space`) with app grid and categories
- Spotlight-style search (`Ctrl+Space`)
- Widgets panel (`Ctrl+Alt+W`): clock, calendar, recent files, system stats
- Settings window (`Ctrl+Alt+S`)
- JSON config persistence

## Keyboard shortcuts

| Shortcut | Action |
|----------|--------|
| Ctrl+Space | Toggle search |
| Ctrl+Alt+Space | Toggle launcher |
| Ctrl+Alt+W | Toggle widgets |
| Ctrl+Alt+D | Toggle dock |
| Ctrl+Alt+S | Open settings |
| Esc | Close active panel |

## Repository layout

```text
GlassDesk/
  src/
    GlassDesk.App/       Main app, tray, settings, hotkeys
    GlassDesk.Core/      Config, app discovery, system services
    GlassDesk.Shell/     Dock, top bar, launcher, search
    GlassDesk.Widgets/   Built-in widgets
    GlassDesk.Themes/    Theme resources
    GlassDesk.Plugins/   Future plugin surface (stub)
  tests/
  docs/
```

## Development principles

- Build safely on top of Windows
- Do not break normal Windows behavior
- Keep everything optional
- Prefer supported APIs
- Avoid invasive system modifications

## Licensing

Use original GlassDesk branding only. Do not use Apple logos, names, or proprietary assets.
