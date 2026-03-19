using Microsoft.Extensions.Logging;
using System.CommandLine;
using Wolverine;

namespace Wolverine.RabbitMq.Publisher.Commands
{
    public class PublishSampleDelayEventCommand : Command
    {
        private readonly IMessageBus _bus;
        private readonly ILogger<PublishSampleDelayEventCommand> _logger;

        public PublishSampleDelayEventCommand(IMessageBus bus, ILogger<PublishSampleDelayEventCommand> logger) : base("publish-sample-delay-event", "Publishes a SampleDelayEvent to RabbitMQ")
        {
            _bus = bus;
            _logger = logger;

            this.Options.Add(new Option<int>("--number_event", "-num") { Description = "Number event to send", DefaultValueFactory = _ => 1 });

            this.SetAction(SetHandler);
        }

        private async Task SetHandler(ParseResult parseResult)
        {
            for (int i = 0; i < parseResult.GetValue<int>("--number_event"); i++)
            {
                var message = new Common.SampleDelayEvent
                {
                    Id = Guid.NewGuid(),
                    Description = $"Hello RabbitMQ {i}"
                };

                await _bus.PublishAsync(message);
                _logger.LogInformation("Published SampleDelayEvent {Id} with description '{Description}'", message.Id, message.Description);
            }
        }
    }
}
