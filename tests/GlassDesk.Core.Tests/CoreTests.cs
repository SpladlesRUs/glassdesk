using System.Text.Json;
using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Core.Utilities;
using Microsoft.Extensions.Logging.Abstractions;

namespace GlassDesk.Core.Tests;

public class ConfigServiceTests
{
    [Fact]
    public async Task SaveAndLoad_RoundTripsConfig()
    {
        var path = Path.Combine(Path.GetTempPath(), $"glassdesk-test-{Guid.NewGuid():N}.json");
        try
        {
            var service = new ConfigService(NullLogger<ConfigService>.Instance, path);
            await service.LoadAsync();
            await service.UpdateAsync(c =>
            {
                c.AccentColor = "#ABCDEF";
                c.Dock.Size = 64;
                c.Theme = ThemeMode.Dark;
            });

            var reloaded = new ConfigService(NullLogger<ConfigService>.Instance, path);
            await reloaded.LoadAsync();

            Assert.Equal("#ABCDEF", reloaded.Current.AccentColor);
            Assert.Equal(64, reloaded.Current.Dock.Size);
            Assert.Equal(ThemeMode.Dark, reloaded.Current.Theme);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}

public class AppCategoryHeuristicTests
{
    [Theory]
    [InlineData(@"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\Games\Steam", "Steam", AppCategory.Games)]
    [InlineData(@"C:\Programs\Development\Git", "Git Bash", AppCategory.Development)]
    [InlineData(@"C:\Programs\Unknown", "My App", AppCategory.Utilities)]
    public void Infer_MapsKnownFolders(string folder, string name, AppCategory expected)
    {
        var category = AppCategoryHeuristic.Infer(folder, name);
        Assert.Equal(expected, category);
    }
}

public class ShortcutParserTests
{
    [Theory]
    [InlineData("Ctrl+Space", true)]
    [InlineData("Ctrl+Alt+Space", true)]
    [InlineData("Ctrl+Alt+W", true)]
    [InlineData("", false)]
    public void TryParse_ParsesKnownShortcuts(string shortcut, bool expected)
    {
        var result = ShortcutParser.TryParse(shortcut, out _, out _);
        Assert.Equal(expected, result);
    }
}
