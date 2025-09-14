using Moq;
using Confluent.Kafka;
using Xunit;
using App.Infrastructure;
using App.Domain;

namespace UnitTests;

public class KafkaPublisherServiceTests
{
    [Fact]
    public async Task PublishAsync_ShouldCallProduceAsync()
    {
        // Arrange
        var mockProducer = new Mock<IProducer<Null, string>>();
        mockProducer
            .Setup(p => p.ProduceAsync(It.IsAny<string>(), It.IsAny<Message<Null, string>>(), default))
            .ReturnsAsync(new DeliveryResult<Null, string>());

        var service = new KafkaPublisherService(mockProducer.Object, "demo-topic");

        var person = new Person { Name = "Rita", DateOfBirth = new DateTime(1998, 4, 3), Email = "rita@example.com" };

        // Act
        await service.PublishAsync(person);

        // Assert
        mockProducer.Verify(p => p.ProduceAsync("demo-topic", It.IsAny<Message<Null, string>>(), default), Times.Once);
    }
}
