using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
91,"Create an editable form using EditForm","EditForm coordinates a model, its input components and form submission. This lab keeps the form small so the binding and submit boundary are visible.",
[new LessonStep("Enter a name and seat count, then leave each field","The Bound model preview reflects the C# properties."),new LessonStep("Submit the model","The output captures the values handled by the form callback.")],
[new SourceSnippet("Components/Home.razor",1,24,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 091</PageTitle>\n<h1>Create an editable form using EditForm</h1>\n<EditForm Model=\"Model\" FormName=\"lesson-91\" OnValidSubmit=\"Save\">\n    <DataAnnotationsValidator/>\n    <ValidationSummary/>\n    <label>Attendee name <InputText @bind-Value=\"Model.Name\"/>\n    </label>\n    <label>Seats <InputNumber @bind-Value=\"Model.Seats\"/>\n    </label>\n    <button type=\"submit\">Submit this model</button>\n</EditForm>\n<section class=\"lab-evidence\">\n    <h2>Bound model</h2>\n    <Course.Learning.CodeBlock Code=\"@(System.Text.Json.JsonSerializer.Serialize(Model))\" Language=\"json\" />\n    <p role=\"status\">@message</p>\n</section>\n@code {\n    private Registration Model { get; set; } = new();\n\n    private string message = \"Not submitted\";\n    private void Save() => message = \"Accepted model: \" + System.Text.Json.JsonSerializer.Serialize(Model);\n}"),new SourceSnippet("Registration.cs",1,8,"using System.ComponentModel.DataAnnotations;\n\nnamespace Example;\npublic class Registration\n{\n    public string Name { get; set; } = \"\";\n    public int Seats { get; set; } = 1;\n}")]);
}
