using System;
using System.Collections.Generic;
namespace Course.Learning;
public static class LessonSyntax
{
    public const int FileCount = 18;
    private static readonly Dictionary<string, string> Markup = new(StringComparer.Ordinal)
    {
        ["Components/Home.razor"] = "<span class=\"tok-k\">@</span><span class=\"tok-n\">page</span><span class=\"tok-w\"> </span><span class=\"tok-s\">&quot;/&quot;</span>\n<span class=\"tok-k\">@</span><span class=\"tok-n\">rendermode</span><span class=\"tok-w\"> </span><span class=\"tok-n\">InteractiveServer</span>\n<span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">PageTitle</span><span class=\"tok-p\">&gt;</span>Lesson 074<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">PageTitle</span><span class=\"tok-p\">&gt;</span>\n<span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">h1</span><span class=\"tok-p\">&gt;</span>Implement component-specific styles using CSS isolation<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">h1</span><span class=\"tok-p\">&gt;</span>\n<span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">p</span><span class=\"tok-p\">&gt;</span>Both pieces use the class highlight, but only the child owns the isolated CSS selector.<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">p</span><span class=\"tok-p\">&gt;</span>\n<span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">div</span> <span class=\"tok-na\">class</span><span class=\"tok-o\">=</span><span class=\"tok-s\">&quot;lab-columns&quot;</span><span class=\"tok-p\">&gt;</span>\n    <span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">IsolatedCard</span><span class=\"tok-p\">/&gt;</span>\n    <span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">section</span> <span class=\"tok-na\">class</span><span class=\"tok-o\">=</span><span class=\"tok-s\">&quot;panel&quot;</span><span class=\"tok-p\">&gt;</span>\n        <span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">h2</span><span class=\"tok-p\">&gt;</span>Parent markup<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">h2</span><span class=\"tok-p\">&gt;</span>\n        <span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">p</span> <span class=\"tok-na\">class</span><span class=\"tok-o\">=</span><span class=\"tok-s\">&quot;highlight&quot;</span><span class=\"tok-p\">&gt;</span>Same class name, outside the child&#39;s CSS scope.<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">p</span><span class=\"tok-p\">&gt;</span>\n    <span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">section</span><span class=\"tok-p\">&gt;</span>\n<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">div</span><span class=\"tok-p\">&gt;</span>",
        ["Components/IsolatedCard.razor"] = "<span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">article</span><span class=\"tok-p\">&gt;</span>\n    <span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">h2</span><span class=\"tok-p\">&gt;</span>Isolated child<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">h2</span><span class=\"tok-p\">&gt;</span>\n    <span class=\"tok-p\">&lt;</span><span class=\"tok-nt\">p</span> <span class=\"tok-na\">class</span><span class=\"tok-o\">=</span><span class=\"tok-s\">&quot;highlight&quot;</span><span class=\"tok-p\">&gt;</span>This text receives the child component\u2019s scoped style.<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">p</span><span class=\"tok-p\">&gt;</span>\n<span class=\"tok-p\">&lt;/</span><span class=\"tok-nt\">article</span><span class=\"tok-p\">&gt;</span>",
        ["Components/IsolatedCard.razor.css"] = "<span class=\"tok-p\">.</span><span class=\"tok-nc\">highlight</span><span class=\"tok-w\"> </span><span class=\"tok-p\">{</span>\n<span class=\"tok-w\">  </span><span class=\"tok-k\">color</span><span class=\"tok-p\">:</span><span class=\"tok-w\"> </span><span class=\"tok-mh\">#9d245d</span><span class=\"tok-p\">;</span>\n<span class=\"tok-w\">  </span><span class=\"tok-k\">font-weight</span><span class=\"tok-p\">:</span><span class=\"tok-w\"> </span><span class=\"tok-mi\">800</span><span class=\"tok-p\">;</span>\n<span class=\"tok-w\">  </span><span class=\"tok-k\">border-inline-start</span><span class=\"tok-p\">:</span><span class=\"tok-w\"> </span><span class=\"tok-mi\">5</span><span class=\"tok-kt\">px</span><span class=\"tok-w\"> </span><span class=\"tok-kc\">solid</span><span class=\"tok-w\"> </span><span class=\"tok-mh\">#9d245d</span><span class=\"tok-p\">;</span>\n<span class=\"tok-w\">  </span><span class=\"tok-k\">padding-inline-start</span><span class=\"tok-p\">:</span><span class=\"tok-w\"> </span><span class=\"tok-mi\">12</span><span class=\"tok-kt\">px</span><span class=\"tok-p\">;</span>\n<span class=\"tok-p\">}</span>",
    };
    private static readonly Dictionary<string, string> Languages = new(StringComparer.Ordinal)
    {
        ["Components/Home.razor"] = "Razor / C#",
        ["Components/IsolatedCard.razor"] = "Razor / C#",
        ["Components/IsolatedCard.razor.css"] = "CSS",
    };
    public static string Highlight(string file) => Markup.TryGetValue(file, out var value) ? value : "";
    public static string Language(string file) => Languages.TryGetValue(file, out var value) ? value : "Code";
    public static string FileUrl(string file) => "lesson/source/" + (file switch
    {
        "Components/Home.razor" => "94ee2a13a275647be6ac.html",
        "Components/IsolatedCard.razor" => "8030b6bce5c2bce1feae.html",
        "Components/IsolatedCard.razor.css" => "5d1572d226ccce327e70.html",
        _ => "index.html"
    });
}
