using System.Collections.Generic;
namespace Course.Learning;
public record LessonStep(string Action,string Expected);
public record SourceSnippet(string File,int FirstLine,int LastLine,string Code);
public record LessonDefinition(int Number,string Title,string Why,IReadOnlyList<LessonStep> Steps,IReadOnlyList<SourceSnippet> Sources);
public static class LessonData {
 public static readonly LessonDefinition Current = new(
74,"Implement component-specific styles using CSS isolation","A matching .razor.css file scopes selectors to the component's rendered elements. Blazor generates scoped attributes and a bundled stylesheet.",
[new LessonStep("Compare the two highlight class names","Only the child receives the isolated selector."),new LessonStep("Inspect the child CSS","The stylesheet is collocated and scoped to that component.")],
[new SourceSnippet("Components/Home.razor",1,12,"@page \"/\"\n@rendermode InteractiveServer\n<PageTitle>Lesson 074</PageTitle>\n<h1>Implement component-specific styles using CSS isolation</h1>\n<p>Both pieces use the class highlight, but only the child owns the isolated CSS selector.</p>\n<div class=\"lab-columns\">\n    <IsolatedCard/>\n    <section class=\"panel\">\n        <h2>Parent markup</h2>\n        <p class=\"highlight\">Same class name, outside the child's CSS scope.</p>\n    </section>\n</div>"),new SourceSnippet("Components/IsolatedCard.razor",1,4,"<article>\n    <h2>Isolated child</h2>\n    <p class=\"highlight\">This text receives the child component\u2019s scoped style.</p>\n</article>"),new SourceSnippet("Components/IsolatedCard.razor.css",1,6,".highlight {\n  color: #9d245d;\n  font-weight: 800;\n  border-inline-start: 5px solid #9d245d;\n  padding-inline-start: 12px;\n}")]);
}
