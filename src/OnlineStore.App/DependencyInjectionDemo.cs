using Microsoft.Extensions.DependencyInjection;
using OnlineStore.App.Services;
using OnlineStore.Domain;

namespace OnlineStore.App;

public static class DependencyInjectionDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Dependency Injection Demo ===");

        var services = new ServiceCollection();

        services.AddTransient<
            INotificationService,
            ConsoleNotificationService>();

        services.AddTransient<OrderApplicationService>();

        using var provider = services.BuildServiceProvider();

        var orderService =
            provider.GetRequiredService<OrderApplicationService>();

        var order = CreateOrder(101);

        orderService.PayOrder(order, new CardPayment());

        Console.WriteLine($"Order status: {order.Status}");

        Console.WriteLine("\n=== Alternative Implementation ===");

        var alternativeServices = new ServiceCollection();

        alternativeServices.AddSingleton<
            INotificationService,
            InMemoryNotificationService>();

        alternativeServices.AddTransient<OrderApplicationService>();

        using var alternativeProvider =
            alternativeServices.BuildServiceProvider();

        var alternativeOrderService =
            alternativeProvider
                .GetRequiredService<OrderApplicationService>();

        var alternativeOrder = CreateOrder(102);

        alternativeOrderService.PayOrder(
            alternativeOrder,
            new CardPayment());

        var notifications =
            (InMemoryNotificationService)alternativeProvider
                .GetRequiredService<INotificationService>();

        Console.WriteLine(
            $"Stored notifications: {notifications.Messages.Count}");

        foreach (var message in notifications.Messages)
        {
            Console.WriteLine(message);
        }

        Console.WriteLine(
            $"Order status: {alternativeOrder.Status}");

        Console.WriteLine("DI demonstration completed.");
    }

    private static Order CreateOrder(int id)
    {
        var customer = new Customer
        {
            Id = id,
            Name = "Test Customer",
            Email = "customer@example.com",
            Address = new Address(
                "Poltava",
                "Central Street",
                "10",
                "36000")
        };

        var order = new Order(id, customer);

        var product = new Product(1, "Mouse", 500m);

        order.AddItem(product, 2);

        return order;
    }
}
