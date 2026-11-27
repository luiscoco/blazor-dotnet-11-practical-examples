using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
103,"Create custom validation attributes","A custom ValidationAttribute adds a domain-specific rule to the standard validator pipeline.",
[new LessonStep("Submit a valid address from another domain","The custom attribute rejects the address despite valid email syntax."),new LessonStep("Use learner@example.com","The domain-specific rule accepts the model.")],
[new SourceSnippet("Components/Home.razor",1,23,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 103</PageTitle>\n<h1>Create custom validation attributes</h1>\n<EditForm Model=\"Model\" FormName=\"lesson-103\" OnValidSubmit=\"Save\">\n    <DataAnnotationsValidator/>\n    <ValidationSummary/>\n    <label>Training email <InputText @bind-Value=\"Model.Email\"/>\n    </label>\n    <ValidationMessage For=\"()=>Model.Email\"/>\n    <button type=\"submit\">Submit this model</button>\n</EditForm>\n<section class=\"lab-evidence\">\n    <h2>Bound model</h2>\n    <Course.Learning.CodeBlock Code=\"@(System.Text.Json.JsonSerializer.Serialize(Model))\" Language=\"json\" />\n    <p role=\"status\">@message</p>\n</section>\n@code {\n    private Registration Model { get; set; } = new();\n\n    private string message = \"Not submitted\";\n    private void Save() => message = \"Accepted model: \" + System.Text.Json.JsonSerializer.Serialize(Model);\n}"),new SourceSnippet("Registration.cs",1,8,"using System.ComponentModel.DataAnnotations;\n\nnamespace Example;\npublic class Registration\n{\n    [Required, EmailAddress, CompanyEmail]\n    public string Email { get; set; } = \"\";\n}")]);
}
