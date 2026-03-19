using Microsoft.Extensions.Logging;
using Wolverine.RabbitMq.Common;

namespace Wolverine.RabbitMq.Consumer.Consumers
{
    public class SampleDelayEventConsumer
    {
        private readonly ILogger<SampleDelayEventConsumer> _logger;

        public SampleDelayEventConsumer(ILogger<SampleDelayEventConsumer> logger)
        {
            _logger = logger;
        }

        public Task Handle(SampleDelayEvent sampleDelayEvent)
        {
            _logger.LogInformation("SampleEvent received: {Id} - {Description}", sampleDelayEvent.Id, sampleDelayEvent.Description);

            throw new Exception("Simulated exception to demonstrate retry mechanism.");
        }
    }
}
