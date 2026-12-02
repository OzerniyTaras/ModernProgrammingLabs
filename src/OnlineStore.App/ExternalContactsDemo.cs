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

        int[] ids = [1, 2, 3];

        var tasks = ids.Select(id =>
            service.GetUserAsync(id, CancellationToken.None));

        ExternalUser?[] users = await Task.WhenAll(tasks);

        var contacts = users.OfType<ExternalUser>().ToList();

        Console.WriteLine($"Received: {contacts.Count}");

        foreach (var user in contacts)
        {
            Console.WriteLine(
                $"{user.Id} | {user.Name} | {user.Email}");
        }
    }
}
