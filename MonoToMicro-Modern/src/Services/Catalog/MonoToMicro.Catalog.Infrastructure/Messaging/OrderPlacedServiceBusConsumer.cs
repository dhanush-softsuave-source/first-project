using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MonoToMicro.Catalog.Application.Features.Products.Commands;
using MonoToMicro.Contracts.Constants;
using MonoToMicro.Contracts.Events;

namespace MonoToMicro.Catalog.Infrastructure.Messaging;

public class OrderPlacedServiceBusConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrderPlacedServiceBusConsumer> _logger;
    private ServiceBusClient? _client;
    private ServiceBusProcessor? _processor;

    public OrderPlacedServiceBusConsumer(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<OrderPlacedServiceBusConsumer> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderPlacedServiceBusConsumer started.");
        var connectionString = _configuration.GetConnectionString("ServiceBus") 
            ?? "Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";

        try
        {
            _client = new ServiceBusClient(connectionString);
            _processor = _client.CreateProcessor(
                ServiceBusConstants.OrderEventsTopic,
                ServiceBusConstants.CatalogInventorySubscription,
                new ServiceBusProcessorOptions
                {
                    AutoCompleteMessages = false,
                    MaxConcurrentCalls = 1
                });

            _processor.ProcessMessageAsync += MessageHandler;
            _processor.ProcessErrorAsync += ErrorHandler;

            await _processor.StartProcessingAsync(stoppingToken);
            _logger.LogInformation("Listening for OrderPlacedEvent messages on Service Bus topic '{Topic}'...", ServiceBusConstants.OrderEventsTopic);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not start Service Bus processor. Verify Service Bus Emulator is running.");
        }
    }

    private async Task MessageHandler(ProcessMessageEventArgs args)
    {
        var body = args.Message.Body.ToString();
        _logger.LogInformation("Received Service Bus message: {MessageId}", args.Message.MessageId);

        try
        {
            var orderPlacedEvent = JsonSerializer.Deserialize<OrderPlacedEvent>(body);
            if (orderPlacedEvent != null)
            {
                using var scope = _serviceProvider.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<DeductStockHandler>();
                var processed = await handler.HandleEventAsync(orderPlacedEvent, args.CancellationToken);
                if (processed)
                {
                    _logger.LogInformation("Successfully deducted stock for Order #{OrderId} (EventId: {EventId})", orderPlacedEvent.OrderId, orderPlacedEvent.EventId);
                }
                else
                {
                    _logger.LogInformation("Skipped duplicate OrderPlacedEvent {EventId} for Order #{OrderId}", orderPlacedEvent.EventId, orderPlacedEvent.OrderId);
                }
            }

            await args.CompleteMessageAsync(args.Message, args.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing OrderPlacedEvent from Service Bus.");
            await args.AbandonMessageAsync(args.Message, cancellationToken: args.CancellationToken);
        }
    }

    private Task ErrorHandler(ProcessErrorEventArgs args)
    {
        _logger.LogDebug(args.Exception, "Service Bus error (Emulator may be starting up). Identifier: {Identifier}", args.Identifier);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor != null)
        {
            await _processor.StopProcessingAsync(cancellationToken);
            await _processor.DisposeAsync();
        }

        if (_client != null)
        {
            await _client.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}
