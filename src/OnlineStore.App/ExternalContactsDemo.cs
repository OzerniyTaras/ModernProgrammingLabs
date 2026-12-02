using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace OnlineStore.App;

public static class ExternalContactsDemo
{
    public static async Task RunAsync()
    {
        string configFile = Path.Combine(
            AppContext.BaseDirectory, "appsettings.json");

        var config = new ConfigurationBuilder()
            .AddJsonFile(configFile, optional: false)
            .Build();

        string baseUrl = config["ExternalApi:BaseUrl"]
            ?? throw new InvalidOperationException(
                "External API URL is missing.");

        using var client = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };

        var service = new ExternalUserService(client);

        Console.WriteLine();
        Console.WriteLine("=== Контакти покупців ===");
        Console.WriteLine("Loading external contacts...");

        try
        {
            int[] ids = [1, 2, 3];

            using var cts = new CancellationTokenSource(
                TimeSpan.FromSeconds(10));

            var stopwatch = Stopwatch.StartNew();

            var tasks = ids.Select(id =>
                service.GetUserAsync(id, cts.Token));

            ExternalUser?[] users = await Task.WhenAll(tasks);

            stopwatch.Stop();

            var contacts = users.OfType<ExternalUser>().ToList();

            Console.WriteLine($"Received: {contacts.Count}");

            foreach (var user in contacts)
            {
                Console.WriteLine(
                    $"{user.Id} | {user.Name} | {user.Email}");
            }

            Console.WriteLine(
                $"Execution time: {stopwatch.ElapsedMilliseconds} ms");

            Console.WriteLine();
            Console.WriteLine("=== HTTP Performance Comparison ===");

            // Sequential requests
            using var sequentialCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(10));

            var sequentialWatch = Stopwatch.StartNew();

            foreach (int id in ids)
            {
                await service.GetUserAsync(
                    id, sequentialCts.Token);
            }

            sequentialWatch.Stop();

            // Concurrent requests
            using var concurrentCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(10));

            var concurrentWatch = Stopwatch.StartNew();

            var concurrentTasks = ids.Select(id =>
                service.GetUserAsync(id, concurrentCts.Token));

            await Task.WhenAll(concurrentTasks);

            concurrentWatch.Stop();

            Console.WriteLine(
                $"Sequential requests: {sequentialWatch.ElapsedMilliseconds} ms");

            Console.WriteLine(
                $"Concurrent requests: {concurrentWatch.ElapsedMilliseconds} ms");

            if (concurrentWatch.Elapsed.TotalMilliseconds > 0)
            {
                double speedup =
                    sequentialWatch.Elapsed.TotalMilliseconds /
                    concurrentWatch.Elapsed.TotalMilliseconds;

                Console.WriteLine($"Speedup: {speedup:F2}x");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                "Error: Request cancelled or timed out.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine(
                $"HTTP error: {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine(
                $"JSON error: {ex.Message}");
        }

        Console.WriteLine(
            "Program continues after HTTP error handling.");
    }
}
