namespace AiGateway.Api;

internal sealed class RequestBodyTooLargeException(long maxBytes)
    : Exception($"Request body exceeds the configured limit of {maxBytes} bytes.");

internal sealed class LimitedReadStream(
    Stream inner,
    long maxBytes) : Stream
{
    private long _bytesRead;

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var readLimit = GetReadLimit(count);
        var read = inner.Read(buffer, offset, readLimit);
        RecordRead(read);
        return read;
    }

    public override int Read(Span<byte> buffer)
    {
        var readLimit = GetReadLimit(buffer.Length);
        var read = inner.Read(buffer[..readLimit]);
        RecordRead(read);
        return read;
    }

    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default)
    {
        var readLimit = GetReadLimit(buffer.Length);
        var read = await inner.ReadAsync(
            buffer[..readLimit],
            cancellationToken);
        RecordRead(read);
        return read;
    }

    public override Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var readLimit = GetReadLimit(count);
        return ReadAndRecordAsync(
            buffer,
            offset,
            readLimit,
            cancellationToken);
    }

    private async Task<int> ReadAndRecordAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken)
    {
        var read = await inner.ReadAsync(
            buffer,
            offset,
            count,
            cancellationToken);
        RecordRead(read);
        return read;
    }

    private int GetReadLimit(int requestedCount)
    {
        if (requestedCount == 0)
            return 0;

        var remaining = maxBytes - _bytesRead;

        if (remaining < requestedCount)
            return checked((int)remaining + 1);

        return requestedCount;
    }

    private void RecordRead(int read)
    {
        if (read == 0)
            return;

        var remaining = maxBytes - _bytesRead;

        if (read > remaining)
            throw new RequestBodyTooLargeException(maxBytes);

        _bytesRead += read;
    }

    public override void Flush() { }

    public override long Seek(long offset, SeekOrigin origin) =>
        throw new NotSupportedException();

    public override void SetLength(long value) =>
        throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();
}
