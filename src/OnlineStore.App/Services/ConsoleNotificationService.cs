namespace OnlineStore.App.Services;

public sealed class ConsoleNotificationService
    : INotificationService
{
    public void Notify(string message)
    {
        Console.WriteLine($"Notification: {message}");
    }
}
