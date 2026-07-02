using System.Text.Json;
using FluentAssertions;
using Shared;

namespace Shared.Tests
{
    public class OrderCreatedEventTests
    {
        [Fact]
        public void OrderCreatedEvent_CanBeInitializedWithCorrectData()
        {
            // Arrange & Act
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = 123,
                CustomerEmail = "customer@example.com",
                Items = new List<OrderItemEventDto>
                {
                    new() { BookId = 1, Quantity = 2 },
                    new() { BookId = 2, Quantity = 1 }
                }
            };

            // Assert
            orderEvent.OrderId.Should().Be(123);
            orderEvent.CustomerEmail.Should().Be("customer@example.com");
            orderEvent.Items.Should().HaveCount(2);
            orderEvent.Items[0].BookId.Should().Be(1);
            orderEvent.Items[0].Quantity.Should().Be(2);
        }

        [Fact]
        public void OrderCreatedEvent_CanBeSerializedAndDeserialized()
        {
            // Arrange
            var originalEvent = new OrderCreatedEvent
            {
                OrderId = 999,
                CustomerEmail = "test@domain.com",
                Items = new List<OrderItemEventDto>
                {
                    new() { BookId = 42, Quantity = 5 }
                }
            };

            // Act
            var json = JsonSerializer.Serialize(originalEvent);
            var deserializedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(json);

            // Assert
            deserializedEvent.Should().NotBeNull();
            deserializedEvent!.OrderId.Should().Be(originalEvent.OrderId);
            deserializedEvent.CustomerEmail.Should().Be(originalEvent.CustomerEmail);
            deserializedEvent.Items.Should().HaveCount(originalEvent.Items.Count);
            deserializedEvent.Items[0].BookId.Should().Be(originalEvent.Items[0].BookId);
            deserializedEvent.Items[0].Quantity.Should().Be(originalEvent.Items[0].Quantity);
        }
    }
}
