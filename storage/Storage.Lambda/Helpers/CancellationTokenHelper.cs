namespace Storage.Lambda.Helpers;

public static class CancellationTokenHelper
{
    private static readonly TimeSpan _bufferTime = TimeSpan.FromSeconds(3);

    public static CancellationToken Create(TimeSpan remainingTime)
    {
        var timeout = remainingTime > _bufferTime
            ? remainingTime.Subtract(_bufferTime)
            : TimeSpan.Zero;

        using CancellationTokenSource cts = new(timeout);

        return cts.Token;
    }
}
