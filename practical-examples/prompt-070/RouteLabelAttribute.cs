namespace Example;
[AttributeUsage(AttributeTargets.Class)]
public sealed class RouteLabelAttribute(string text) : Attribute
{
    public string Text { get; } = text;
}
