using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Infrastructure.Messaging;

/// <summary>
/// Publishes LLM skill-level classification requests to RabbitMQ.
/// The LLM Python service consumes the message and POSTs results back to
/// POST /api/internal/analyses/{analysisId}/llm/{llmAnalysisId}/complete.
/// </summary>
internal sealed class RabbitMqSkillLevelClassifier : ISkillLevelClassifier, IAsyncDisposable
{
    private readonly RabbitMqSettings _settings;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqSkillLevelClassifier(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
    }

    public async Task PublishAsync(Guid llmAnalysisId, Guid analysisId, string skillName, AnalysysContext contextWindow, CancellationToken ct)
    {
        var channel = await GetChannelAsync(ct);

        var payload = new
        {
            llmAnalysisId,
            analysisId,
            skillName,
            context = contextWindow.Context,
            callbackUrl = $"{_settings.TagRefinerCallbackBaseUrl}/api/internal/analyses/{analysisId}/llm/{llmAnalysisId}/complete",
            failureCallbackUrl = $"{_settings.TagRefinerCallbackBaseUrl}/api/internal/analyses/{analysisId}/llm/{llmAnalysisId}/fail",
        };

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        var properties = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
        };

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: _settings.LlmQueue,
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
            queue: _settings.LlmQueue,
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
