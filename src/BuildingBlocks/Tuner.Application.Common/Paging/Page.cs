namespace Tuner.Application.Common.Paging
{
    /// <param name="NextCursor">Null on the last page.</param>
    public sealed record Page<T>(IReadOnlyList<T> Items, string? NextCursor);
}
