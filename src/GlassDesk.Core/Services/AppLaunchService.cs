using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using GlassDesk.Core.Models;
using GlassDesk.Core.Utilities;
using Microsoft.Extensions.Logging;
using Windows.Management.Deployment;

namespace GlassDesk.Core.Services;

public sealed class AppLaunchService : IAppLaunchService
{
    private readonly IConfigService _configService;
    private readonly ILogger<AppLaunchService> _logger;

    public AppLaunchService(IConfigService configService, ILogger<AppLaunchService> logger)
    {
        _configService = configService;
        _logger = logger;
    }

    public async Task LaunchAsync(AppEntry app, CancellationToken cancellationToken = default)
    {
        if (await TryActivateRunningAsync(app, cancellationToken).ConfigureAwait(false))
            return;

        try
        {
            if (app.IsStoreApp && !string.IsNullOrWhiteSpace(app.PackageFamilyName))
            {
                var pm = new PackageManager();
                await pm.LaunchPackageFamilyNameAsync(app.PackageFamilyName).AsTask(cancellationToken).ConfigureAwait(false);
            }
            else if (!string.IsNullOrWhiteSpace(app.ExecutablePath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = app.ExecutablePath,
                    Arguments = app.Arguments ?? string.Empty,
                    UseShellExecute = true
                });
            }
            else
            {
                _logger.LogWarning("Cannot launch app {Name} - no executable path", app.Name);
                return;
            }

            await RecordRecentAsync(app.Id).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to launch {Name}", app.Name);
            throw;
        }
    }

    public Task<bool> TryActivateRunningAsync(AppEntry app, CancellationToken cancellationToken = default)
    {
        var exeName = GetExecutableName(app);
        if (string.IsNullOrWhiteSpace(exeName))
            return Task.FromResult(false);

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (!process.ProcessName.Equals(exeName, StringComparison.OrdinalIgnoreCase))
                    continue;

                var hwnd = process.MainWindowHandle;
                if (hwnd == IntPtr.Zero)
                    continue;

                if (NativeMethods.IsIconic(hwnd))
                    NativeMethods.ShowWindowAsync(hwnd, NativeMethods.SW_RESTORE);

                NativeMethods.SetForegroundWindow(hwnd);
                return Task.FromResult(true);
            }
            catch
            {
                // Ignore inaccessible processes.
            }
        }

        return Task.FromResult(false);
    }

    private async Task RecordRecentAsync(string appId)
    {
        await _configService.UpdateAsync(config =>
        {
            config.RecentlyUsedAppIds.Remove(appId);
            config.RecentlyUsedAppIds.Insert(0, appId);
            if (config.RecentlyUsedAppIds.Count > 10)
                config.RecentlyUsedAppIds = config.RecentlyUsedAppIds.Take(10).ToList();
        }).ConfigureAwait(false);
    }

    private static string? GetExecutableName(AppEntry app)
    {
        if (!string.IsNullOrWhiteSpace(app.ExecutablePath))
        {
            var fileName = Path.GetFileNameWithoutExtension(app.ExecutablePath);
            if (!string.IsNullOrWhiteSpace(fileName))
                return fileName;
        }

        return app.Id switch
        {
            "builtin:explorer" => "explorer",
            "builtin:edge" => "msedge",
            "builtin:notepad" => "notepad",
            _ => null
        };
    }
}
