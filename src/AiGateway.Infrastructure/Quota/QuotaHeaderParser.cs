using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using AiGateway.Domain.Quota;

namespace AiGateway.Infrastructure.Quota;

public static class QuotaHeaderParser
{
    public static IReadOnlyCollection<QuotaObservation> Parse(
        string providerId,
        string? modelId,
        HttpResponseHeaders headers,
        HttpStatusCode? statusCode = null,
        DateTimeOffset? observedAt = null)
    {
        var now = observedAt ?? DateTimeOffset.UtcNow;
        var observations = new List<QuotaObservation>();

        AddMetric(
            observations,
            providerId,
            modelId,
            headers,
            "requests",
            QuotaUnit.Requests,
            now);

        AddMetric(
            observations,
            providerId,
            modelId,
            headers,
            "tokens",
            QuotaUnit.Tokens,
            now);

        AddStandardRateLimit(
            observations,
            providerId,
            modelId,
            headers,
            now);

        if (statusCode == HttpStatusCode.TooManyRequests &&
            !observations.Any(x => x.Unit == QuotaUnit.Requests))
        {
            var retryAt = TryGetRetryAt(headers, now);

            if (retryAt is not null)
            {
                observations.Add(new QuotaObservation(
                    providerId,
                    modelId,
                    GetScope(modelId),
                    QuotaUnit.Requests,
                    null,
                    0,
                    null,
                    retryAt,
                    "retry-after",
                    QuotaConfidence.Observed,
                    "ResponseHeaders:retry-after",
                    now));
            }
        }

        return observations;
    }

    private static void AddMetric(
        ICollection<QuotaObservation> observations,
        string providerId,
        string? modelId,
        HttpResponseHeaders headers,
        string suffix,
        QuotaUnit unit,
        DateTimeOffset observedAt)
    {
        var limit = GetLong(headers,
            $"x-ratelimit-limit-{suffix}",
            $"x-rate-limit-limit-{suffix}");

        var remaining = GetLong(headers,
            $"x-ratelimit-remaining-{suffix}",
            $"x-rate-limit-remaining-{suffix}");

        var used = GetLong(headers,
            $"x-ratelimit-used-{suffix}",
            $"x-rate-limit-used-{suffix}");

        var reset = GetReset(headers,
            observedAt,
            $"x-ratelimit-reset-{suffix}",
            $"x-rate-limit-reset-{suffix}");

        if (limit is null && remaining is null && used is null && reset is null)
            return;

        observations.Add(new QuotaObservation(
            providerId,
            modelId,
            GetScope(modelId),
            unit,
            limit,
            remaining,
            used,
            reset,
            GetWindow(headers, suffix),
            QuotaConfidence.Observed,
            $"ResponseHeaders:x-ratelimit-{suffix}",
            observedAt));
    }

    private static void AddStandardRateLimit(
        ICollection<QuotaObservation> observations,
        string providerId,
        string? modelId,
        HttpResponseHeaders headers,
        DateTimeOffset observedAt)
    {
        var limit = GetLong(headers, "ratelimit-limit");
        var remaining = GetLong(headers, "ratelimit-remaining");
        var used = GetLong(headers, "ratelimit-used");
        var reset = GetReset(headers, observedAt, "ratelimit-reset");

        if (limit is null && remaining is null && used is null && reset is null)
            return;

        observations.Add(new QuotaObservation(
            providerId,
            modelId,
            GetScope(modelId),
            QuotaUnit.Requests,
            limit,
            remaining,
            used,
            reset,
            "rate-limit",
            QuotaConfidence.Observed,
            "ResponseHeaders:ratelimit",
            observedAt));
    }

    private static QuotaScope GetScope(string? modelId) =>
        modelId is null ? QuotaScope.Provider : QuotaScope.Model;

    private static long? GetLong(HttpResponseHeaders headers, params string[] names)
    {
        foreach (var name in names)
        {
            if (!headers.TryGetValues(name, out var values))
                continue;

            foreach (var value in values)
            {
                var token = value.Trim().Split(',', 2)[0].Trim();

                if (long.TryParse(
                    token,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var result) &&
                    result >= 0)
                {
                    return result;
                }
            }
        }

        return null;
    }

    private static DateTimeOffset? GetReset(
        HttpResponseHeaders headers,
        DateTimeOffset observedAt,
        params string[] names)
    {
        foreach (var name in names)
        {
            if (!headers.TryGetValues(name, out var values))
                continue;

            foreach (var value in values)
            {
                if (TryParseReset(value.Trim(), observedAt, out var resetAt))
                    return resetAt;
            }
        }

        return null;
    }

    private static bool TryParseReset(
        string value,
        DateTimeOffset observedAt,
        out DateTimeOffset resetAt)
    {
        resetAt = default;

        if (long.TryParse(
            value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var numeric) &&
            numeric >= 0)
        {
            // Large values are commonly Unix timestamps; small values are
            // conventionally delta-seconds.
            if (numeric >= observedAt.ToUnixTimeSeconds() - 60)
            {
                resetAt = DateTimeOffset.FromUnixTimeSeconds(numeric);
            }
            else
            {
                resetAt = observedAt.AddSeconds(numeric);
            }

            return true;
        }

        if (TryParseDuration(value, out var duration))
        {
            resetAt = observedAt.Add(duration);
            return true;
        }

        if (DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out resetAt))
        {
            return true;
        }

        return false;
    }

    private static bool TryParseDuration(string value, out TimeSpan duration)
    {
        duration = default;

        if (value.Length < 2)
            return false;

        var unit = char.ToLowerInvariant(value[^1]);
        if (!decimal.TryParse(
            value[..^1],
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var amount) ||
            amount < 0)
        {
            return false;
        }

        duration = unit switch
        {
            's' => TimeSpan.FromSeconds((double)amount),
            'm' => TimeSpan.FromMinutes((double)amount),
            'h' => TimeSpan.FromHours((double)amount),
            'd' => TimeSpan.FromDays((double)amount),
            _ => default
        };

        return duration != default;
    }

    private static string? GetWindow(
        HttpResponseHeaders headers,
        string suffix)
    {
        var policy = GetSingle(headers, "ratelimit-policy");
        if (!string.IsNullOrWhiteSpace(policy))
            return policy;

        var lower = suffix.ToLowerInvariant();

        if (lower.Contains("minute", StringComparison.Ordinal))
            return "minute";
        if (lower.Contains("hour", StringComparison.Ordinal))
            return "hour";
        if (lower.Contains("day", StringComparison.Ordinal))
            return "day";

        return null;
    }

    private static string? GetSingle(
        HttpResponseHeaders headers,
        string name)
    {
        return headers.TryGetValues(name, out var values)
            ? values.FirstOrDefault()
            : null;
    }

    private static DateTimeOffset? TryGetRetryAt(
        HttpResponseHeaders headers,
        DateTimeOffset observedAt)
    {
        if (!headers.TryGetValues("retry-after", out var values))
            return null;

        var value = values.FirstOrDefault()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (long.TryParse(
            value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var seconds) &&
            seconds >= 0)
        {
            return observedAt.AddSeconds(seconds);
        }

        if (DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var retryAt))
        {
            return retryAt;
        }

        return null;
    }
}
