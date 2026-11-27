using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
96,"Implement dropdowns using InputSelect","InputSelect binds the option value, which can differ from its display label.",
[new LessonStep("Choose Forms and validation","The model stores the code forms, not the longer label."),new LessonStep("Select the placeholder and submit","Required validation rejects the empty option.")],
[new SourceSnippet("Components/Home.razor",1,27,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 096</PageTitle>\n<h1>Implement dropdowns using InputSelect</h1>\n<EditForm Model=\"Model\" FormName=\"lesson-96\" OnValidSubmit=\"Save\">\n    <DataAnnotationsValidator/>\n    <ValidationSummary/>\n    <label>Workshop track <InputSelect @bind-Value=\"Model.Track\">\n            <option value=\"\">Choose a track</option>\n            <option value=\"razor\">Razor foundations</option>\n            <option value=\"forms\">Forms and validation</option>\n            <option value=\"apis\">HTTP APIs</option>\n        </InputSelect>\n    </label>\n    <button type=\"submit\">Submit this model</button>\n</EditForm>\n<section class=\"lab-evidence\">\n    <h2>Bound model</h2>\n    <Course.Learning.CodeBlock Code=\"@(System.Text.Json.JsonSerializer.Serialize(Model))\" Language=\"json\" />\n    <p role=\"status\">@message</p>\n</section>\n@code {\n    private Registration Model { get; set; } = new();\n\n    private string message = \"Not submitted\";\n    private void Save() => message = \"Accepted model: \" + System.Text.Json.JsonSerializer.Serialize(Model);\n}"),new SourceSnippet("Registration.cs",1,8,"using System.ComponentModel.DataAnnotations;\n\nnamespace Example;\npublic class Registration\n{\n    [Required]\n    public string Track { get; set; } = \"\";\n}")]);
}
