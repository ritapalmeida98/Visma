using App.Domain;

namespace App.Core;

public interface IPublisherService
{
    Task PublishAsync(Person person);
}