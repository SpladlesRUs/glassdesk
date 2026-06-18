using System.Runtime.InteropServices;
using System.Text;
using GlassDesk.Core.Models;
using GlassDesk.Core.Utilities;
using Microsoft.Extensions.Logging;
using Windows.Management.Deployment;
using Windows.System;

namespace GlassDesk.Core.Services;

public sealed class AppDiscoveryService : IAppDiscoveryService
{
    private readonly IConfigService _configService;
    private readonly ILogger<AppDiscoveryService> _logger;
    private List<AppEntry> _apps = [];
    private DateTimeOffset _lastRefresh = DateTimeOffset.MinValue;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    public AppDiscoveryService(IConfigService configService, ILogger<AppDiscoveryService> logger)
    {
        _configService = configService;
        _logger = logger;
    }

    public IReadOnlyList<AppEntry> Apps => _apps;

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (DateTimeOffset.UtcNow - _lastRefresh < CacheTtl && _apps.Count > 0)
            return;

        var discovered = new Dictionary<string, AppEntry>(StringComparer.OrdinalIgnoreCase);

        AddBuiltInApps(discovered);
        await Task.Run(() =>
        {
            ScanStartMenu(discovered);
            ScanStoreApps(discovered);
        }, cancellationToken).ConfigureAwait(false);

        var pinned = _configService.Current.Dock.PinnedAppIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
        _apps = discovered.Values
            .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .Select(a =>
            {
                a.IsPinned = pinned.Contains(a.Id);
                return a;
            })
            .ToList();

        _lastRefresh = DateTimeOffset.UtcNow;
        _logger.LogInformation("Discovered {Count} apps", _apps.Count);
    }

    public AppEntry? FindById(string id) => _apps.FirstOrDefault(a => string.Equals(a.Id, id, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<AppEntry> Search(string query, AppCategory category = AppCategory.All)
    {
        var apps = _apps.AsEnumerable();
        if (category != AppCategory.All)
            apps = apps.Where(a => a.Category == category);

        if (string.IsNullOrWhiteSpace(query))
            return apps;

        return apps.Where(a => a.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    private static void AddBuiltInApps(Dictionary<string, AppEntry> discovered)
    {
        discovered["builtin:explorer"] = new AppEntry
        {
            Id = "builtin:explorer",
            Name = "File Explorer",
            ExecutablePath = "explorer.exe",
            Category = AppCategory.Utilities
        };
        discovered["builtin:edge"] = new AppEntry
        {
            Id = "builtin:edge",
            Name = "Microsoft Edge",
            ExecutablePath = "msedge",
            Category = AppCategory.Utilities
        };
        discovered["builtin:notepad"] = new AppEntry
        {
            Id = "builtin:notepad",
            Name = "Notepad",
            ExecutablePath = "notepad.exe",
            Category = AppCategory.Utilities
        };
    }

    private void ScanStartMenu(Dictionary<string, AppEntry> discovered)
    {
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
            Environment.GetFolderPath(Environment.SpecialFolder.Programs)
        };

        foreach (var root in roots.Where(Directory.Exists))
        {
            foreach (var file in Directory.EnumerateFiles(root, "*.lnk", SearchOption.AllDirectories))
            {
                try
                {
                    if (!TryParseShortcut(file, out var target, out var arguments, out var iconPath))
                        continue;

                    if (string.IsNullOrWhiteSpace(target) || !LooksLikeLaunchable(target))
                        continue;

                    var name = Path.GetFileNameWithoutExtension(file);
                    var id = $"lnk:{target.ToLowerInvariant()}";
                    if (discovered.ContainsKey(id))
                        continue;

                    var folder = Path.GetDirectoryName(file);
                    discovered[id] = new AppEntry
                    {
                        Id = id,
                        Name = name,
                        ExecutablePath = target,
                        Arguments = arguments,
                        IconPath = iconPath ?? target,
                        Category = AppCategoryHeuristic.Infer(folder, name)
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "Failed to parse shortcut {File}", file);
                }
            }
        }
    }

    private void ScanStoreApps(Dictionary<string, AppEntry> discovered)
    {
        try
        {
            var packageManager = new PackageManager();
            foreach (var package in packageManager.FindPackagesForUser(string.Empty))
            {
                if (package.IsFramework || package.IsResourcePackage)
                    continue;

                var familyName = package.Id.FamilyName;
                var id = $"store:{familyName}";
                if (discovered.ContainsKey(id))
                    continue;

                discovered[id] = new AppEntry
                {
                    Id = id,
                    Name = package.DisplayName,
                    PackageFamilyName = familyName,
                    IsStoreApp = true,
                    Category = AppCategoryHeuristic.Infer(null, package.DisplayName, package.PublisherDisplayName)
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Store app discovery failed");
        }
    }

    private static bool LooksLikeLaunchable(string target)
    {
        if (target.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            return true;
        if (target.StartsWith("ms-", StringComparison.OrdinalIgnoreCase))
            return true;
        return File.Exists(target);
    }

    private static bool TryParseShortcut(string path, out string target, out string arguments, out string? iconPath)
    {
        target = string.Empty;
        arguments = string.Empty;
        iconPath = null;

        if (!NativeShellLink.TryResolve(path, out var linkTarget, out var linkArgs, out var linkIcon))
            return false;

        target = linkTarget;
        arguments = linkArgs;
        iconPath = linkIcon;
        return true;
    }
}

internal static class NativeShellLink
{
    public static bool TryResolve(string path, out string target, out string arguments, out string? iconPath)
    {
        target = string.Empty;
        arguments = string.Empty;
        iconPath = null;

        IShellLinkW? shellLink = null;
        try
        {
            var clsid = new Guid("00021401-0000-0000-C000-000000000046");
            var iid = typeof(IShellLinkW).GUID;
            var hr = CoCreateInstance(ref clsid, IntPtr.Zero, 1, ref iid, out var punk);
            if (hr != 0 || punk is not IShellLinkW link)
                return false;

            shellLink = link;
            ((IPersistFile)link).Load(path, 0);

            var targetBuffer = new StringBuilder(260);
            link.GetPath(targetBuffer, targetBuffer.Capacity, IntPtr.Zero, 0);
            target = targetBuffer.ToString();

            var argsBuffer = new StringBuilder(260);
            link.GetArguments(argsBuffer, argsBuffer.Capacity);
            arguments = argsBuffer.ToString();

            var iconBuffer = new StringBuilder(260);
            link.GetIconLocation(iconBuffer, iconBuffer.Capacity, out _);
            var icon = iconBuffer.ToString();
            iconPath = string.IsNullOrWhiteSpace(icon) ? null : icon;
            return !string.IsNullOrWhiteSpace(target);
        }
        catch
        {
            return false;
        }
    }

    [DllImport("ole32.dll")]
    private static extern int CoCreateInstance(ref Guid rclsid, IntPtr pUnkOuter, uint dwClsContext, ref Guid riid, out object ppv);

    [ComImport]
    [Guid("000214F9-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cchMaxPath, IntPtr pfd, int fFlags);
        void GetIDList(out IntPtr ppidl);
        void SetIDList(IntPtr pidl);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName, int cchMaxName);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir, int cchMaxPath);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cchMaxPath);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
        void GetHotkey(out short pwHotkey);
        void SetHotkey(short wHotkey);
        void GetShowCmd(out int piShowCmd);
        void SetShowCmd(int iShowCmd);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath, int cchIconPath, out int piIcon);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);
        void Resolve(IntPtr hwnd, int fFlags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
    }

    [ComImport]
    [Guid("0000010B-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IPersistFile
    {
        void GetClassID(out Guid pClassID);
        [PreserveSig]
        int IsDirty();
        void Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, uint dwMode);
        void Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, bool fRemember);
        void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);
        void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
    }
}
