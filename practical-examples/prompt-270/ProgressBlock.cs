using Microsoft.AspNetCore.Components.AI;

namespace Example;
public record StepResult(string Title, string Status, DateTimeOffset Time);
[ToolBlock("record_step")]
public partial class ProgressBlock : FunctionInvocationContentBlock
{
    [ToolResult]
    public StepResult? Step { get; set; }
}
