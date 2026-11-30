using System.Globalization;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AiGateway.Infrastructure.Persistence;

/// <summary>
/// Preserves the eight-digit migration IDs used by existing databases while
/// generating new IDs with EF Core's standard fourteen-digit timestamp.
/// </summary>
public sealed class LegacyCompatibleMigrationsIdGenerator : IMigrationsIdGenerator
{
    private const int LegacyTimestampLength = 8;
    private const int StandardTimestampLength = 14;
    private const string StandardTimestampFormat = "yyyyMMddHHmmss";

    private readonly object _lock = new();
    private DateTime _lastTimestamp = DateTime.MinValue;

    public string GetName(string id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);

        var separatorIndex = id.IndexOf('_');
        if (separatorIndex < 0)
        {
            throw new ArgumentException("A migration ID must contain a timestamp separator.", nameof(id));
        }

        return id[(separatorIndex + 1)..];
    }

    public bool IsValidId(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var separatorIndex = value.IndexOf('_');
        if (separatorIndex is not (LegacyTimestampLength or StandardTimestampLength)
            || separatorIndex == value.Length - 1)
        {
            return false;
        }

        for (var index = 0; index < separatorIndex; index++)
        {
            if (!char.IsAsciiDigit(value[index]))
            {
                return false;
            }
        }

        return true;
    }

    public string GenerateId(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        var now = DateTime.UtcNow;
        var timestamp = new DateTime(
            now.Year,
            now.Month,
            now.Day,
            now.Hour,
            now.Minute,
            now.Second,
            DateTimeKind.Utc);

        lock (_lock)
        {
            if (timestamp <= _lastTimestamp)
            {
                timestamp = _lastTimestamp.AddSeconds(1);
            }

            _lastTimestamp = timestamp;
        }

        return timestamp.ToString(StandardTimestampFormat, CultureInfo.InvariantCulture) + "_" + name;
    }
}
