using System.Diagnostics;
using AgeSubscriber.Infrastructure;
using App.Core;
using Microsoft.Extensions.DependencyInjection;

namespace AgeSubscriber;

internal class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddSingleton<ISubscriberService, KafkaAgeSubscriberService>(sp =>
        {
            return new KafkaAgeSubscriberService("kafka:29092", "demo-topic");
        });

        var serviceProvider = services.BuildServiceProvider();
        var subscriber = serviceProvider.GetRequiredService<ISubscriberService>();

        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        await subscriber.StartAsync(cts.Token);
        cts.Token.WaitHandle.WaitOne();
    }
}