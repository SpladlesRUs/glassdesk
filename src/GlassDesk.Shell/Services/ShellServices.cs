using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Core.Utilities;
using Microsoft.Extensions.Logging;

namespace GlassDesk.Shell.Services;

public interface IRunningAppsService
{
    void RefreshRunningState(IReadOnlyList<AppEntry> apps);
}

public sealed class RunningAppsService : IRunningAppsService
{
    private readonly ILogger<RunningAppsService> _logger;

    public RunningAppsService(ILogger<RunningAppsService> logger)
    {
        _logger = logger;
    }

    public void RefreshRunningState(IReadOnlyList<AppEntry> apps)
    {
        var runningNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var process in System.Diagnostics.Process.GetProcesses())
        {
            try
            {
                if (process.MainWindowHandle == IntPtr.Zero)
                    continue;
                runningNames.Add(process.ProcessName);
            }
            catch
            {
                // Ignore inaccessible processes.
            }
        }

        foreach (var app in apps)
        {
            var exeName = GetExecutableName(app);
            app.IsRunning = !string.IsNullOrWhiteSpace(exeName) && runningNames.Contains(exeName);
        }
    }

    private static string? GetExecutableName(AppEntry app)
    {
        if (!string.IsNullOrWhiteSpace(app.ExecutablePath))
            return System.IO.Path.GetFileNameWithoutExtension(app.ExecutablePath);

        return app.Id switch
        {
            "builtin:explorer" => "explorer",
            "builtin:edge" => "msedge",
            "builtin:notepad" => "notepad",
            _ => null
        };
    }
}

public interface ITaskbarService
{
    void ApplyMode(TaskbarMode mode);
    void Restore();
}

public sealed class TaskbarService : ITaskbarService
{
    private readonly ILogger<TaskbarService> _logger;
    private TaskbarMode _appliedMode = TaskbarMode.KeepVisible;

    public TaskbarService(ILogger<TaskbarService> logger)
    {
        _logger = logger;
    }

    public void ApplyMode(TaskbarMode mode)
    {
        if (mode == TaskbarMode.HideWhileGlassDeskRunning)
        {
            var hwnd = NativeMethods.FindWindow("Shell_TrayWnd", null);
            if (hwnd != IntPtr.Zero)
            {
                NativeMethods.ShowWindow(hwnd, NativeMethods.SW_HIDE);
                _appliedMode = mode;
                _logger.LogInformation("Taskbar hidden (experimental)");
            }
        }
        else
        {
            Restore();
        }
    }

    public void Restore()
    {
        if (_appliedMode != TaskbarMode.HideWhileGlassDeskRunning)
            return;

        var hwnd = NativeMethods.FindWindow("Shell_TrayWnd", null);
        if (hwnd != IntPtr.Zero)
            NativeMethods.ShowWindow(hwnd, NativeMethods.SW_SHOW);

        _appliedMode = TaskbarMode.KeepVisible;
    }
}
