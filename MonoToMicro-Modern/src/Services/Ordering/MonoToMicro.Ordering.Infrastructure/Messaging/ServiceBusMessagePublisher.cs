using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MonoToMicro.Contracts.Constants;
using MonoToMicro.Contracts.Events;
using MonoToMicro.Ordering.Application.Interfaces;

namespace MonoToMicro.Ordering.Infrastructure.Messaging;

public class ServiceBusMessagePublisher : IMessagePublisher, IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;
    private readonly ILogger<ServiceBusMessagePublisher> _logger;

    public ServiceBusMessagePublisher(IConfiguration configuration, ILogger<ServiceBusMessagePublisher> logger)
    {
        _logger = logger;
        var connectionString = configuration.GetConnectionString("ServiceBus") 
            ?? "Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
        
        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender(ServiceBusConstants.OrderEventsTopic);
    }

    public async Task PublishOrderPlacedEventAsync(OrderPlacedEvent orderPlacedEvent)
    {
        try
        {
            var json = JsonSerializer.Serialize(orderPlacedEvent);
            var message = new ServiceBusMessage(json)
            {
                MessageId = orderPlacedEvent.EventId.ToString(),
                Subject = nameof(OrderPlacedEvent),
                ContentType = "application/json"
            };

            await _sender.SendMessageAsync(message);
            _logger.LogInformation("Successfully published OrderPlacedEvent for Order #{OrderId} to Service Bus topic '{Topic}'.", 
                orderPlacedEvent.OrderId, ServiceBusConstants.OrderEventsTopic);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish OrderPlacedEvent for Order #{OrderId} to Service Bus.", orderPlacedEvent.OrderId);
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
        await _client.DisposeAsync();
    }
}
