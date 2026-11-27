using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
97,"Implement checkboxes using InputCheckbox","InputCheckbox binds a boolean. A required-true rule is different from checking whether an object is non-null.",
[new LessonStep("Submit while unchecked","The required-true rule rejects false."),new LessonStep("Check the box and submit","The actual boolean model becomes true and submission is accepted.")],
[new SourceSnippet("Components/Home.razor",1,23,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 097</PageTitle>\n<h1>Implement checkboxes using InputCheckbox</h1>\n<EditForm Model=\"Model\" FormName=\"lesson-97\" OnValidSubmit=\"Save\">\n    <DataAnnotationsValidator/>\n    <ValidationSummary/>\n    <label>\n        <InputCheckbox @bind-Value=\"Model.Confirmed\"/> Confirm the local demo data is correct</label>\n    <ValidationMessage For=\"()=>Model.Confirmed\"/>\n    <button type=\"submit\">Submit this model</button>\n</EditForm>\n<section class=\"lab-evidence\">\n    <h2>Bound model</h2>\n    <Course.Learning.CodeBlock Code=\"@(System.Text.Json.JsonSerializer.Serialize(Model))\" Language=\"json\" />\n    <p role=\"status\">@message</p>\n</section>\n@code {\n    private Registration Model { get; set; } = new();\n\n    private string message = \"Not submitted\";\n    private void Save() => message = \"Accepted model: \" + System.Text.Json.JsonSerializer.Serialize(Model);\n}"),new SourceSnippet("Registration.cs",1,8,"using System.ComponentModel.DataAnnotations;\n\nnamespace Example;\npublic class Registration\n{\n    [Range(typeof(bool), \"true\", \"true\", ErrorMessage = \"Confirm the demo data before submitting.\")]\n    public bool Confirmed { get; set; }\n}")]);
}
