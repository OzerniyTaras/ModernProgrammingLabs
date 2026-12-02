using Microsoft.Extensions.Logging;
using OnlineStore.Domain;

namespace OnlineStore.App.Services;

public sealed class OrderApplicationService
{
    private readonly INotificationService _notifications;
    private readonly ILogger<OrderApplicationService> _logger;

    public OrderApplicationService(
        INotificationService notifications,
        ILogger<OrderApplicationService> logger)
    {
        _notifications = notifications;
        _logger = logger;
    }

    public void PayOrder(
        Order order,
        IPaymentMethod paymentMethod)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(paymentMethod);

        _logger.LogInformation(
            "Starting payment for order {OrderId}. Total: {Total}",
            order.Id,
            order.Total);

        if (order.Status == OrderStatus.Cancelled)
        {
            _logger.LogWarning(
                "Attempt to pay cancelled order {OrderId}",
                order.Id);
        }

        order.Pay(paymentMethod);

        _notifications.Notify(
            $"Order #{order.Id} successfully paid. " +
            $"Total: {order.Total:F2}");

        _logger.LogInformation(
            "Order {OrderId} successfully paid. Total: {Total}",
            order.Id,
            order.Total);
    }
}
