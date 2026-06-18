# GlassDesk

GlassDesk is an open-source desktop enhancement for Windows that adds a clean, glassy, macOS-inspired desktop experience without replacing Windows.

It includes a floating dock, top status bar, app launcher, widgets, quick settings, and theme support.

GlassDesk is designed to be beautiful, lightweight, customizable, and safe to use.

## Repository layout

```text
GlassDesk/
  src/
    GlassDesk.App/
    GlassDesk.Core/
    GlassDesk.Shell/
    GlassDesk.Widgets/
    GlassDesk.Plugins/
    GlassDesk.Themes/
  assets/
  docs/
  themes/
  plugins/
  tests/
```

## MVP (v0.1): Desktop Overlay

Deliverables:

* App runs on Windows
* System tray icon
* Dock appears at bottom
* Dock launches pinned apps
* Top bar displays date/time/system icons
* Launcher opens with keyboard shortcut
* Launcher lists installed apps
* Settings page exists
* Config persists between launches

Non-goals for v0.1:

* Full plugin system
* Weather widget/API integration
* Advanced animations
* Window previews
* File Explorer replacement
* Taskbar replacement

## Configuration

See `/docs/config.example.json` for the baseline local JSON config structure used by GlassDesk.

## Development principles

* Build safely on top of Windows
* Do not break normal Windows behavior
* Keep everything optional
* Prefer supported APIs
* Keep performance lightweight
* Avoid invasive system modifications

## Licensing

Use original GlassDesk branding only. Do not use Apple logos, names, or proprietary assets.
