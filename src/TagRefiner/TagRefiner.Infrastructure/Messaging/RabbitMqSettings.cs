namespace TagRefiner.Infrastructure.Messaging;

public sealed class RabbitMqSettings
{
    public const string Section = "RabbitMq";

    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 5672;
    public string Username { get; init; } = "guest";
    public string Password { get; init; } = "guest";
    public string VirtualHost { get; init; } = "/";

    /// <summary>Queue name consumed by the NER (skill-recognizer) Python service.</summary>
    public string NerQueue { get; init; } = "ner.requests";

    /// <summary>Queue name consumed by the LLM (skill-leveler) Python service.</summary>
    public string LlmQueue { get; init; } = "llm.requests";

    /// <summary>Base URL of the TagRefiner API, used by Python services for callbacks.</summary>
    public string TagRefinerCallbackBaseUrl { get; init; } = "http://localhost:5000";
}
