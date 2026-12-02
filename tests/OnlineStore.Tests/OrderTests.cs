using OnlineStore.Domain;
using Xunit;

namespace OnlineStore.Tests;

public class OrderTests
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

        return new Order(1, customer);
    }

    [Fact]
    public void Total_WhenProductsAdded_ReturnsCorrectSum()
    {
        var order = CreateOrder();

        var laptop = new Product(1, "Laptop", 25000m);
        var mouse = new Product(2, "Mouse", 500m);

        order.AddItem(laptop, 1);
        order.AddItem(mouse, 2);

        Assert.Equal(26000m, order.Total);
    }

    [Theory]
    [InlineData(1, 500)]
    [InlineData(2, 1000)]
    [InlineData(3, 1500)]
    public void Total_WhenQuantityChanges_ReturnsCorrectSum(
        int quantity, int expectedTotal)
    {
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        order.AddItem(product, quantity);

        Assert.Equal((decimal)expectedTotal, order.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WhenQuantityIsInvalid_ThrowsException(
        int quantity)
    {
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => order.AddItem(product, quantity));

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Equal(OrderStatus.Created, order.Status);
    }

    [Fact]
    public void Pay_WhenPaymentSucceeds_ChangesStatusToPaid()
    {
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        order.AddItem(product, 2);

        order.Pay(new CardPayment());

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(1000m, order.Total);
    }

    [Fact]
    public void Pay_WhenAlreadyPaid_ThrowsException()
    {
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        order.AddItem(product, 2);
        order.Pay(new CardPayment());

        Assert.Throws<InvalidOperationException>(
            () => order.Pay(new CardPayment()));

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(1000m, order.Total);
    }

    [Fact]
    public void Pay_WhenSuccessful_RaisesOrderPaidEvent()
    {
        var order = CreateOrder();
        order.AddItem(new Product(1, "Mouse", 500m), 1);

        int eventCount = 0;

        order.OrderPaid += _ => eventCount++;

        order.Pay(new CardPayment());

        Assert.Equal(1, eventCount);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void Pay_WhenRepeated_DoesNotRaiseEventAgain()
    {
        var order = CreateOrder();
        order.AddItem(new Product(1, "Mouse", 500m), 1);

        int eventCount = 0;

        order.OrderPaid += _ => eventCount++;

        order.Pay(new CardPayment());

        Assert.Throws<InvalidOperationException>(
            () => order.Pay(new CardPayment()));

        Assert.Equal(1, eventCount);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void Pay_WhenSuccessful_NotifiesTwoSubscribers()
    {
        var order = CreateOrder();
        order.AddItem(new Product(1, "Mouse", 500m), 1);

        int notificationCount = 0;
        int loggingCount = 0;

        order.OrderPaid += _ => notificationCount++;
        order.OrderPaid += _ => loggingCount++;

        order.Pay(new CardPayment());

        Assert.Equal(1, notificationCount);
        Assert.Equal(1, loggingCount);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void Pay_WhenPaymentFails_DoesNotRaiseEvent()
    {
        var order = CreateOrder();
        order.AddItem(new Product(1, "Mouse", 500m), 1);

        int eventCount = 0;

        order.OrderPaid += _ => eventCount++;

        var exception = Record.Exception(
            () => order.Pay(new FailedPayment()));

        Assert.NotNull(exception);
        Assert.Equal(0, eventCount);
        Assert.Equal(OrderStatus.Created, order.Status);
        Assert.Equal(500m, order.Total);
    }
}
