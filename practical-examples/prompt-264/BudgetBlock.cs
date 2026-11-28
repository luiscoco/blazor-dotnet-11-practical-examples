using Microsoft.AspNetCore.Components.AI;
using System.Text.Json.Serialization;

namespace Example;
public record BudgetResult(
    [property: JsonPropertyName("seats")] int Seats,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("total")] decimal Total);
[ToolBlock("calculate_budget")]
public partial class BudgetBlock : FunctionInvocationContentBlock
{
    [ToolParameter(Name = "seats")]
    public int Seats { get; set; }

    [ToolResult]
    public BudgetResult? Budget { get; set; }
}
