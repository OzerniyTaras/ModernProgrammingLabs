using OnlineStore.Domain;

namespace OnlineStore.App.Services;

public sealed class OrderApplicationService
{
    private readonly INotificationService _notifications;

    public OrderApplicationService(
        INotificationService notifications)
    {
        _notifications = notifications;
    }

    public void PayOrder(
        Order order,
        IPaymentMethod paymentMethod)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(paymentMethod);

        order.Pay(paymentMethod);

        _notifications.Notify(
            $"Order #{order.Id} successfully paid. " +
            $"Total: {order.Total:F2}");
    }
}
