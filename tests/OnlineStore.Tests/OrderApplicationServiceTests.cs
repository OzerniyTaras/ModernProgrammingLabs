using Microsoft.Extensions.Logging.Abstractions;
using OnlineStore.App.Services;
using OnlineStore.Domain;
using Xunit;

namespace OnlineStore.Tests;

public class OrderApplicationServiceTests
{
    private static Order CreateOrder()
    {
        var customer = new Customer
        {
            Id = 1,
            Name = "Test Customer",
            Email = "test@example.com",
            Address = new Address(
                "Poltava",
                "Central Street",
                "10",
                "36000")
        };

        var order = new Order(1, customer);

        order.AddItem(
            new Product(1, "Mouse", 500m),
            2);

        return order;
    }

    [Fact]
    public void PayOrder_WhenSuccessful_SendsNotification()
    {
        // Arrange
        var notifications =
            new InMemoryNotificationService();

        var service = new OrderApplicationService(
            notifications,
            NullLogger<OrderApplicationService>.Instance);

        var order = CreateOrder();

        // Act
        service.PayOrder(order, new CardPayment());

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Single(notifications.Messages);

        Assert.Contains(
            "successfully paid",
            notifications.Messages[0]);
    }

    [Fact]
    public void PayOrder_WhenCancelled_DoesNotSendNotification()
    {
        // Arrange
        var notifications =
            new InMemoryNotificationService();

        var service = new OrderApplicationService(
            notifications,
            NullLogger<OrderApplicationService>.Instance);

        var order = CreateOrder();
        order.Cancel();

        // Act
        Assert.Throws<InvalidOperationException>(
            () => service.PayOrder(
                order,
                new CardPayment()));

        // Assert
        Assert.Empty(notifications.Messages);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void PayOrder_WhenRepeated_DoesNotSendExtraNotification()
    {
        // Arrange
        var notifications =
            new InMemoryNotificationService();

        var service = new OrderApplicationService(
            notifications,
            NullLogger<OrderApplicationService>.Instance);

        var order = CreateOrder();

        service.PayOrder(order, new CardPayment());

        // Act
        Assert.Throws<InvalidOperationException>(
            () => service.PayOrder(
                order,
                new CardPayment()));

        // Assert
        Assert.Single(notifications.Messages);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }
}
