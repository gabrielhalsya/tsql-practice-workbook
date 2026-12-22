using System.Threading;

namespace CSharpFieldcraft.Demos;

internal static class AsyncDemo
{
    public static async Task RunAsync()
    {
        RunDedicatedThreadDemo();

        var fleet = DemoData.CreateFleet();
        var pooledThreadId = await Task.Run(() => Environment.CurrentManagedThreadId);
        Console.WriteLine($"Task.Run worker thread ID: {pooledThreadId} (thread-pool scheduling).");
        var checks = fleet.Select(vehicle => InspectVehicleAsync(vehicle.RegistrationNumber)).ToArray();
        var inspected = await Task.WhenAll(checks);
        Console.WriteLine($"Completed {inspected.Length} independent async inspections.");

        var counter = 0;
        var workers = Enumerable.Range(0, 4)
            .Select(_ => Task.Run(() =>
            {
                for (var index = 0; index < 10_000; index++)
                {
                    Interlocked.Increment(ref counter);
                }
            }))
            .ToArray();

        await Task.WhenAll(workers);
        Console.WriteLine($"Atomic counter result: {counter:N0} (expected 40,000).");

        using var cancellation = new CancellationTokenSource();
        var longRunningWork = SimulateLongWorkAsync(cancellation.Token);
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(25));

        try
        {
            await longRunningWork;
            Console.WriteLine("Work completed before cancellation was requested.");
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            Console.WriteLine("Cancellation was observed and handled.");
        }
    }

    private static void RunDedicatedThreadDemo()
    {
        var dedicatedThread = new Thread(static () =>
        {
            Console.WriteLine($"Dedicated thread ID: {Environment.CurrentManagedThreadId}.");
        })
        {
            Name = "fieldcraft-dedicated-worker",
            IsBackground = true
        };

        dedicatedThread.Start();
        dedicatedThread.Join();
        Console.WriteLine("Dedicated thread completed and was joined.");
    }

    private static async Task<string> InspectVehicleAsync(string registrationNumber)
    {
        await Task.Delay(30);
        return registrationNumber;
    }

    private static async Task SimulateLongWorkAsync(CancellationToken cancellationToken)
    {
        for (var step = 1; step <= 10; step++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(20, cancellationToken);
        }
    }
}
