namespace GlassDesk.Core.Services;

public interface ISearchProvider
{
    string Name { get; }
    Task<IReadOnlyList<object>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
