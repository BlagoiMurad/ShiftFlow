using System.Text;
using System.Text.Json;
using ShiftFlow.Services.Messaging.Events;

namespace ShiftFlow.Services.Messaging;

/// <summary>Превръща събитията в JSON (и обратно), за да се пренасят през RabbitMQ.</summary>
public static class MessageSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private static readonly Dictionary<string, Type> TypesByName = typeof(ShiftFlowEvent).Assembly
        .GetTypes()
        .Where(t => !t.IsAbstract && typeof(ShiftFlowEvent).IsAssignableFrom(t))
        .ToDictionary(t => t.Name);

    public static byte[] Serialize(ShiftFlowEvent message) =>
        Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message, message.GetType(), Options));

    /// <summary>Връща null, ако типът е непознат или съдържанието е невалидно.</summary>
    public static ShiftFlowEvent? Deserialize(string typeName, ReadOnlySpan<byte> body)
    {
        if (!TypesByName.TryGetValue(typeName, out var type)) return null;
        try
        {
            return JsonSerializer.Deserialize(body, type, Options) as ShiftFlowEvent;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
