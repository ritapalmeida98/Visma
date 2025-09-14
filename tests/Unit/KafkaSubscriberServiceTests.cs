using App.Domain;
using App.Infrastructure;

namespace UnitTests;

public class KafkaSubscriberServiceTests
{
    private class TestableSubscriber : KafkaSubscriberService
    {
        public TestableSubscriber(Action<Person> onMessage)
            : base("dummy", "demo-topic", "group1", onMessage)
        {
        }

        public void InvokeHandle(string json) => HandleMessage(json);
    }

    [Fact]
    public void HandleMessage_ShouldDeserializeAndInvokeCallback()
    {
        // Arrange
        var received = new List<Person>();
        var subscriber = new TestableSubscriber(p => received.Add(p));

        var json = "{\"Name\":\"Rita\",\"DateOfBirth\":\"1998-04-03\",\"Email\":\"rita@example.com\"}";

        // Act
        subscriber.InvokeHandle(json);

        // Assert
        Assert.Single(received);
        Assert.Equal("Rita", received[0].Name);
        Assert.Equal(27, received[0].Age);
        Assert.Equal(new DateTime(1998, 04, 03), received[0].DateOfBirth);
        Assert.Equal("rita@example.com", received[0].Email);
    }
}
