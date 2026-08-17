using System.Text.Json;
using VsafeMonitor.Domain.Rules;

namespace VsafeMonitor.Application.Rules;

public static class RuleConditionSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize(RuleConditionNode node) => JsonSerializer.Serialize(node, Options);

    public static RuleConditionNode? Deserialize(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<RuleConditionNode>(json, Options);
}
