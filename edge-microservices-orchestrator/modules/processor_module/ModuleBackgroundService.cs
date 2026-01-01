using Microsoft.Azure.Devices.Client;
using Microsoft.Azure.Devices.Client.Transport.Mqtt;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace processor_module
{
    internal class ModuleBackgroundService : BackgroundService
    {
        private ModuleClient? _moduleClient;
        private readonly ILogger<ModuleBackgroundService> _logger;
        private int _counter;

        public ModuleBackgroundService(ILogger<ModuleBackgroundService> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var mqttSettings = new MqttTransportSettings(TransportType.Mqtt_Tcp_Only);
            ITransportSettings[] settings = { mqttSettings };

            // Create module client from Edge environment
            _moduleClient = await ModuleClient.CreateFromEnvironmentAsync(settings);

            _moduleClient.SetConnectionStatusChangesHandler((status, reason) =>
                _logger.LogWarning("Connection status changed: {status}, Reason: {reason}", status, reason));

            await _moduleClient.OpenAsync(stoppingToken);
            _logger.LogInformation("Processor module initialized.");

            // Listen for messages from sensor module
            await _moduleClient.SetInputMessageHandlerAsync(
                "input1",
                ProcessMessageAsync,
                null,
                stoppingToken
            );

            // Keep the service alive
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task<MessageResponse> ProcessMessageAsync(Message message, object userContext)
        {
            int count = Interlocked.Increment(ref _counter);

            byte[] messageBytes = message.GetBytes();
            string messageString = Encoding.UTF8.GetString(messageBytes);

            _logger.LogInformation(
                "Processed message #{count}: {message}",
                count,
                messageString
            );

            // Forward processed data to output
            using Message outputMessage = new(messageBytes);
            foreach (var prop in message.Properties)
            {
                outputMessage.Properties.Add(prop.Key, prop.Value);
            }

            await _moduleClient!.SendEventAsync("output1", outputMessage);
            _logger.LogInformation("Message forwarded to output1.");

            return MessageResponse.Completed;
        }
    }
}
