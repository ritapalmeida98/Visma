using System.Text.Json;
using App.Core;
using App.Domain;
using Confluent.Kafka;
namespace App.Infrastructure;

public class KafkaPublisherService : IPublisherService
{
    private readonly IProducer<Null, string> _producer;
    private readonly string _topic;

    public KafkaPublisherService(IProducer<Null, string> producer, string topic)
    {
        _producer = producer;
        _topic = topic;
    }

    public async Task PublishAsync(Person person)
    {
        var message = JsonSerializer.Serialize(person);
        await _producer.ProduceAsync(_topic, new Message<Null, string> { Value = message });
    }
}