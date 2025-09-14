using App.Core;
using App.Infrastructure;

namespace AgeSubscriber.Infrastructure;

public class KafkaAgeSubscriberService : ISubscriberService
{
    private readonly KafkaSubscriberService _subscriber;
    public KafkaAgeSubscriberService(string bootstrapServers, string topic)
    {
        _subscriber = new KafkaSubscriberService(
            bootstrapServers,
            topic,
            groupId: "age-subscriber-group",
            onMessage: person =>
            {
                Console.WriteLine($"[AgeSubscriber]: {person.Name}, Age: {person.Age}");
            });
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        return _subscriber.StartAsync(cancellationToken);
    }
}