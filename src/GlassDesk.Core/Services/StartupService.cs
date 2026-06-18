using Microsoft.Extensions.Logging;

namespace GlassDesk.Core.Services;

public sealed class StartupService : IStartupService
{
    private readonly ILogger<StartupService> _logger;
    private readonly string _shortcutPath;

    public StartupService(ILogger<StartupService> logger)
    {
        _logger = logger;
        var startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        _shortcutPath = Path.Combine(startupFolder, "GlassDesk.lnk");
    }

    public bool IsRegistered => File.Exists(_shortcutPath);

    public Task SetRegisteredAsync(bool enabled, CancellationToken cancellationToken = default)
    {
        try
        {
            if (enabled)
            {
                var exePath = Environment.ProcessPath;
                if (string.IsNullOrWhiteSpace(exePath))
                {
                    _logger.LogWarning("Cannot register startup - process path unknown");
                    return Task.CompletedTask;
                }

                CreateShortcut(_shortcutPath, exePath, "GlassDesk");
                _logger.LogInformation("Registered startup shortcut at {Path}", _shortcutPath);
            }
            else if (File.Exists(_shortcutPath))
            {
                File.Delete(_shortcutPath);
                _logger.LogInformation("Removed startup shortcut");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update startup registration");
        }

        return Task.CompletedTask;
    }

    private static void CreateShortcut(string shortcutPath, string targetPath, string description)
    {
        var shellLinkType = Type.GetTypeFromProgID("WScript.Shell");
        if (shellLinkType is null)
            throw new InvalidOperationException("WScript.Shell unavailable");

        dynamic shell = Activator.CreateInstance(shellLinkType)!;
        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        shortcut.TargetPath = targetPath;
        shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
        shortcut.Description = description;
        shortcut.Save();
    }
}
