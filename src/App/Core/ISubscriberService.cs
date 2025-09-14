namespace App.Core;

public interface ISubscriberService
{
    Task StartAsync(CancellationToken cancellationToken);
}