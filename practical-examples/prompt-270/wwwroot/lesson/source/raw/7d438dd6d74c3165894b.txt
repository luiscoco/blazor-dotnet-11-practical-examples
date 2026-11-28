using Microsoft.AspNetCore.Components.AI;
using System.Text.Json.Serialization;

namespace Example;
public record StepResult(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("time")] DateTimeOffset Time);
[ToolBlock("record_step")]
public partial class ProgressBlock : FunctionInvocationContentBlock
{
    [ToolResult]
    public StepResult? Step { get; set; }
}
