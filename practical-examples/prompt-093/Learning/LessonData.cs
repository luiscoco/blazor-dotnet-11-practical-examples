using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
93,"Implement text inputs using InputText and InputTextArea","InputText and InputTextArea bind different HTML text controls to string properties in one EditForm.",
[new LessonStep("Type into both text controls and leave them","Both strings appear in the model preview, including textarea line breaks."),new LessonStep("Submit","The callback receives the current strings, not the placeholder text.")],
[new SourceSnippet("Components/Home.razor",1,24,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 093</PageTitle>\n<h1>Implement text inputs using InputText and InputTextArea</h1>\n<EditForm Model=\"Model\" FormName=\"lesson-93\" OnValidSubmit=\"Save\">\n    <DataAnnotationsValidator/>\n    <ValidationSummary/>\n    <label>Title <InputText @bind-Value=\"Model.Title\"/>\n    </label>\n    <label>Long-form notes <InputTextArea @bind-Value=\"Model.Notes\"/>\n    </label>\n    <button type=\"submit\">Submit this model</button>\n</EditForm>\n<section class=\"lab-evidence\">\n    <h2>Bound model</h2>\n    <Course.Learning.CodeBlock Code=\"@(System.Text.Json.JsonSerializer.Serialize(Model))\" Language=\"json\" />\n    <p role=\"status\">@message</p>\n</section>\n@code {\n    private Registration Model { get; set; } = new();\n\n    private string message = \"Not submitted\";\n    private void Save() => message = \"Accepted model: \" + System.Text.Json.JsonSerializer.Serialize(Model);\n}"),new SourceSnippet("Registration.cs",1,8,"using System.ComponentModel.DataAnnotations;\n\nnamespace Example;\npublic class Registration\n{\n    public string Title { get; set; } = \"\";\n    public string Notes { get; set; } = \"\";\n}")]);
}
