using App.Domain;
using App.Infrastructure;
using Confluent.Kafka;
using System.Text.Json;

namespace IntegrationTests;

public class KafkaIntegrationTests
{
    private const string BootstrapServers = "localhost:9092";
    private const string Topic = "demo-topic";

    [Fact(Timeout = 15000)]
    public async Task PublisherAndSubscriber_ShouldCommunicate()
    {
        // Arrange
        var received = new List<Person>();
        using var cts = new CancellationTokenSource();

        var subscriber = new KafkaSubscriberService(
            BootstrapServers,
            Topic,
            groupId: "integration-test-group-" + Guid.NewGuid(),
            onMessage: p => received.Add(p)
        );

        var subscriberTask = subscriber.StartAsync(cts.Token);

        var producerConfig = new ProducerConfig { BootstrapServers = BootstrapServers };
        using var producer = new ProducerBuilder<Null, string>(producerConfig).Build();

        var person = new Person
        {
            Name = "Rita",
            DateOfBirth = new DateTime(1998, 4, 3),
            Email = "rita@example.com"
        };
        var json = JsonSerializer.Serialize(person);

        // Act
        await producer.ProduceAsync(Topic, new Message<Null, string> { Value = json });

        await Task.WhenAny(
            Task.Run(async () =>
            {
                while (!received.Any())
                    await Task.Delay(200);
            }),
            Task.Delay(TimeSpan.FromSeconds(10))
        );

        cts.Cancel();
        await subscriberTask;

        // Assert
        Assert.Contains(received, p =>
            p.Name == "Rita" &&
            p.Email == "rita@example.com" &&
            p.Age == 27 &&
            p.DateOfBirth == new DateTime(1998, 4, 3)
        );

    }
}
