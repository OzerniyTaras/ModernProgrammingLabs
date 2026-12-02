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
        // Arrange
        var order = CreateOrder();

        var laptop = new Product(1, "Laptop", 25000m);
        var mouse = new Product(2, "Mouse", 500m);

        // Act
        order.AddItem(laptop, 1);
        order.AddItem(mouse, 2);

        // Assert
        Assert.Equal(26000m, order.Total);
    }

    [Theory]
    [InlineData(1, 500)]
    [InlineData(2, 1000)]
    [InlineData(3, 1500)]
    public void Total_WhenQuantityChanges_ReturnsCorrectSum(
        int quantity, int expectedTotal)
    {
        // Arrange
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        // Act
        order.AddItem(product, quantity);

        // Assert
        Assert.Equal((decimal)expectedTotal, order.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WhenQuantityIsInvalid_ThrowsException(
        int quantity)
    {
        // Arrange
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        // Act and Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => order.AddItem(product, quantity));

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Equal(OrderStatus.Created, order.Status);
    }

    [Fact]
    public void Pay_WhenPaymentSucceeds_ChangesStatusToPaid()
    {
        // Arrange
        var order = CreateOrder();
        var product = new Product(1, "Mouse", 500m);

        order.AddItem(product, 2);

        // Act
        order.Pay(new CardPayment());

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(1000m, order.Total);
    }
}
