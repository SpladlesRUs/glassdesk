using System.Text.Json;
using System.Text.Json.Serialization;
using GlassDesk.Core.Models;
using Microsoft.Extensions.Logging;

namespace GlassDesk.Core.Services;

public sealed class ConfigService : IConfigService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private readonly ILogger<ConfigService> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private GlassDeskConfig _current = new();

    public ConfigService(ILogger<ConfigService> logger, string? configPath = null)
    {
        _logger = logger;
        ConfigPath = configPath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GlassDesk",
            "config.json");
    }

    public GlassDeskConfig Current => _current;
    public string ConfigPath { get; }
    public event EventHandler<GlassDeskConfig>? ConfigChanged;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var directory = Path.GetDirectoryName(ConfigPath)!;
            Directory.CreateDirectory(directory);

            if (!File.Exists(ConfigPath))
            {
                _current = CreateDefaultConfig();
                await WriteConfigAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Created default config at {Path}", ConfigPath);
                return;
            }

            await using var stream = File.OpenRead(ConfigPath);
            var loaded = await JsonSerializer.DeserializeAsync<GlassDeskConfig>(stream, JsonOptions, cancellationToken)
                .ConfigureAwait(false);
            _current = loaded ?? CreateDefaultConfig();
            EnsureDefaults(_current);
            _logger.LogInformation("Loaded config from {Path}", ConfigPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load config; using defaults");
            _current = CreateDefaultConfig();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await WriteConfigAsync(cancellationToken).ConfigureAwait(false);
            ConfigChanged?.Invoke(this, _current);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(Action<GlassDeskConfig> mutate, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            mutate(_current);
            await WriteConfigAsync(cancellationToken).ConfigureAwait(false);
            ConfigChanged?.Invoke(this, _current);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task WriteConfigAsync(CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(ConfigPath)!;
        Directory.CreateDirectory(directory);
        await using var stream = File.Create(ConfigPath);
        await JsonSerializer.SerializeAsync(stream, _current, JsonOptions, cancellationToken).ConfigureAwait(false);
    }

    private static GlassDeskConfig CreateDefaultConfig()
    {
        var config = new GlassDeskConfig();
        EnsureDefaults(config);
        return config;
    }

    private static void EnsureDefaults(GlassDeskConfig config)
    {
        config.Dock ??= new DockConfig();
        config.TopBar ??= new TopBarConfig();
        config.Widgets ??= new WidgetsConfig();
        config.Shortcuts ??= new ShortcutsConfig();
        config.Dock.PinnedAppIds ??= [];
        config.RecentlyUsedAppIds ??= [];

        if (config.Dock.PinnedAppIds.Count == 0)
        {
            config.Dock.PinnedAppIds.AddRange(
            [
                "builtin:explorer",
                "builtin:edge",
                "builtin:notepad"
            ]);
        }
    }
}
