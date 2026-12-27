namespace Tuner.Application.Common.Paging
{
    /// <param name="Cursor">The last id of the page before. UUIDv7 keeps ids in time order.</param>
    /// <param name="Size">Kept between 1 and <see cref="MaxSize"/>.</param>
    public sealed record PageRequest(string? Cursor = null, int Size = 50)
    {
        public const int MaxSize = 200;

        public int Size { get; init; } = Math.Clamp(Size, 1, MaxSize);
    }
}
