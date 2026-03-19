using Microsoft.Extensions.Logging;
using Wolverine.RabbitMq.Common;

namespace Wolverine.RabbitMq.Consumer.Consumers
{
    public class CriticalEventConsumer
    {
        private readonly ILogger<CriticalEventConsumer> _logger;

        public CriticalEventConsumer(ILogger<CriticalEventConsumer> logger)
        {
            _logger = logger;
        }

        public Task Handle(CriticalEvent criticalEvent)
        {
            _logger.LogInformation("CriticalEvent received: {Id} - {Description}", criticalEvent.Id, criticalEvent.Description);

            return Task.CompletedTask;
        }
    }
}
