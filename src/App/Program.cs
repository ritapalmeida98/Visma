using App.Core;
using App.Domain;
using App.Infrastructure;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;

namespace App;

internal class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddSingleton(new ProducerConfig { BootstrapServers = "localhost:9092" });
        services.AddSingleton<IProducer<Null, string>>(sp =>
        {
            var config = sp.GetRequiredService<ProducerConfig>();
            return new ProducerBuilder<Null, string>(config).Build();
        });

        services.AddSingleton<IPublisherService, KafkaPublisherService>(sp =>
        {
            var producer = sp.GetRequiredService<IProducer<Null, string>>();
            return new KafkaPublisherService(producer, "demo-topic");
        });

        var serviceProvider = services.BuildServiceProvider();
        var publisher = serviceProvider.GetRequiredService<IPublisherService>();

        Console.WriteLine("Publisher started. Type 'exit' to quit.");

        while (true)
        {
            Console.Write("Name: ");
            var name = Console.ReadLine();
            if (string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase)) break;

            Console.Write("Date of Birth (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out var dob))
            {
                Console.WriteLine("Invalid date, try again.");
                continue;
            }

            Console.Write("Email: ");
            var email = Console.ReadLine() ?? string.Empty;

            var person = new Person
            {
                Name = name,
                DateOfBirth = dob,
                Email = email
            };

            await publisher.PublishAsync(person);
        }
    }
}