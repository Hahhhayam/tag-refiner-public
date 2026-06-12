using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using TagRefiner.Application.Common.Abstractions.ExternalServices;

namespace TagRefiner.Infrastructure.Messaging;

/// <summary>
/// Publishes NER skill-recognition requests to RabbitMQ.
/// The NER Python service consumes the message and POSTs results back to
/// POST /api/internal/analyses/{analysisId}/ner/complete.
/// </summary>
internal sealed class RabbitMqSkillRecognizerService : ISkillRecognizerService, IAsyncDisposable
{
    private readonly RabbitMqSettings _settings;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqSkillRecognizerService(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
    }

    public async Task PublishAsync(Guid nerAnalysisId, Guid analysisId, string resumeText, CancellationToken ct)
    {
        var channel = await GetChannelAsync(ct);

        var payload = new
        {
            nerAnalysisId,
            analysisId,
            resumeText,
            callbackUrl = $"{_settings.TagRefinerCallbackBaseUrl}/api/internal/analyses/{analysisId}/ner/complete",
            failureCallbackUrl = $"{_settings.TagRefinerCallbackBaseUrl}/api/internal/analyses/{analysisId}/ner/fail",
        };

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        var properties = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
        };

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: _settings.NerQueue,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: ct);
    }

    private async ValueTask<IChannel> GetChannelAsync(CancellationToken ct)
    {
        if (_channel is { IsOpen: true })
            return _channel;

        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password,
            VirtualHost = _settings.VirtualHost,
        };

        _connection = await factory.CreateConnectionAsync(ct);
        _channel = await _connection.CreateChannelAsync(cancellationToken: ct);

        await _channel.QueueDeclareAsync(
            queue: _settings.NerQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: ct);

        return _channel;
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null) await _channel.DisposeAsync();
        if (_connection is not null) await _connection.DisposeAsync();
    }
}
