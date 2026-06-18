using GlassDesk.Core.Models;

namespace GlassDesk.Core.Utilities;

public static class AppCategoryHeuristic
{
    private static readonly Dictionary<string, AppCategory> FolderMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Productivity"] = AppCategory.Productivity,
        ["Office"] = AppCategory.Productivity,
        ["Creativity"] = AppCategory.Creativity,
        ["Adobe"] = AppCategory.Creativity,
        ["Development"] = AppCategory.Development,
        ["Developer"] = AppCategory.Development,
        ["Visual Studio"] = AppCategory.Development,
        ["Entertainment"] = AppCategory.Entertainment,
        ["Games"] = AppCategory.Games,
        ["Steam"] = AppCategory.Games,
        ["Utilities"] = AppCategory.Utilities,
        ["Tools"] = AppCategory.Utilities,
        ["System Tools"] = AppCategory.Utilities
    };

    public static AppCategory Infer(string? folderPath, string? name, string? publisher = null)
    {
        var haystack = $"{folderPath} {name} {publisher}".ToLowerInvariant();

        if (haystack.Contains("game") || haystack.Contains("steam") || haystack.Contains("xbox"))
            return AppCategory.Games;
        if (haystack.Contains("visual studio") || haystack.Contains("git") || haystack.Contains("developer"))
            return AppCategory.Development;
        if (haystack.Contains("adobe") || haystack.Contains("creative") || haystack.Contains("paint"))
            return AppCategory.Creativity;
        if (haystack.Contains("office") || haystack.Contains("word") || haystack.Contains("excel") || haystack.Contains("outlook"))
            return AppCategory.Productivity;
        if (haystack.Contains("media") || haystack.Contains("spotify") || haystack.Contains("netflix"))
            return AppCategory.Entertainment;

        if (!string.IsNullOrWhiteSpace(folderPath))
        {
            foreach (var segment in folderPath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            {
                if (FolderMap.TryGetValue(segment.Trim(), out var category))
                    return category;
            }
        }

        return AppCategory.Utilities;
    }
}
