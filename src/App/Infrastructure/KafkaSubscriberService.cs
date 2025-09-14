using System.Text.Json;
using Confluent.Kafka;
using App.Domain;
namespace App.Infrastructure;

public class KafkaSubscriberService
{
    private readonly string _bootstrapServers;
    private readonly string _topic;
    private readonly string _groupId;
    private readonly Action<Person> _onMessage;

    public KafkaSubscriberService(string bootstrapServers, string topic, string groupId, Action<Person> onMessage)
    {
        _bootstrapServers = bootstrapServers;
        _topic = topic;
        _groupId = groupId;
        _onMessage = onMessage;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _bootstrapServers,
            GroupId = _groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        consumer.Subscribe(_topic);

        await Task.Run(() =>
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var result = consumer.Consume(cancellationToken);
                    if (result?.Message?.Value != null)
                    {
                        HandleMessage(result.Message.Value);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                consumer.Close();
            }
        }, cancellationToken);
    }

    protected virtual void HandleMessage(string messageValue)
    {
        var person = JsonSerializer.Deserialize<Person>(messageValue);
        if (person != null)
        {
            _onMessage(person);
        }
    }
}
