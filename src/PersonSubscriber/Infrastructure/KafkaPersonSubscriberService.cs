using App.Core;
using App.Infrastructure;

namespace PersonSubscriber.Infrastructure;

public class KafkaPersonSubscriberService : ISubscriberService
{
    private readonly KafkaSubscriberService _subscriber;
    public KafkaPersonSubscriberService(string bootstrapServers, string topic)
    {
        _subscriber = new KafkaSubscriberService(
            bootstrapServers,
            topic,
            groupId: "person-subscriber-group",
            onMessage: person =>
            {
                Console.WriteLine($"[PersonSubscriber]: {person.Name}, Date: {person.DateOfBirth:dd MMMM yyyy}, Email: {person.Email}");
            });
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        return _subscriber.StartAsync(cancellationToken);
    }
}