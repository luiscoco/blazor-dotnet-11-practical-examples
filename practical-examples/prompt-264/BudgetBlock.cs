using Microsoft.AspNetCore.Components.AI;

namespace Example;
public record BudgetResult(int Seats, decimal Price, decimal Total);
[ToolBlock("calculate_budget")]
public partial class BudgetBlock : FunctionInvocationContentBlock
{
    [ToolParameter(Name = "seats")]
    public int Seats { get; set; }

    [ToolResult]
    public BudgetResult? Budget { get; set; }
}
