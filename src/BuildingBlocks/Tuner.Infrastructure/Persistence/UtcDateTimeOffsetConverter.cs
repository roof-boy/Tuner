using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Tuner.Infrastructure.Persistence
{
    // Npgsql refuses to write any other offset to timestamptz.
    internal sealed class UtcDateTimeOffsetConverter()
        : ValueConverter<DateTimeOffset, DateTimeOffset>(value => value.ToUniversalTime(), value => value);
}
