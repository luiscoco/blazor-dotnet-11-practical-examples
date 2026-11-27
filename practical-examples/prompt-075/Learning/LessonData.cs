using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
75,"Configure global styles, themes and CSS variables","CSS custom properties centralize theme values. Changing a theme attribute changes the values inherited by the page.",
[new LessonStep("Pick a new accent color","Several selectors consume the same CSS variable."),new LessonStep("Choose the global default","The local override is removed and the root value is used.")],
[new SourceSnippet("Components/Home.razor",1,21,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 075</PageTitle>\n<h1>Configure global styles, themes and CSS variables</h1>\n<label>Accent CSS variable <input type=\"color\" @bind=\"accent\"/>\n</label>\n<label>\n    <input type=\"checkbox\" @bind=\"global\"/> Use the root default instead</label>\n<section class=\"variable-demo\" style=\"@(global?null:\"--accent:\"+accent)\">\n    <h2>CSS variable consumer</h2>\n    <div class=\"lab-columns\">\n        <article>Card border</article>\n        <article>Heading and badge</article>\n    </div>\n    <p>Effective declaration: @(global?\"root --accent\":\"local --accent: \"+accent)</p>\n</section>\n<p>One variable drives multiple selectors in the actual stylesheet.</p>\n@code {\n    private string accent = \"#7356d1\";\n    private bool global;\n}"),new SourceSnippet("wwwroot/theme.css",1,9,":root {\n  --accent: #145cbd;\n}\n.variable-demo h2 {\n  color: var(--accent);\n}\n.variable-demo article {\n  border-top: 6px solid var(--accent);\n}")]);
}
