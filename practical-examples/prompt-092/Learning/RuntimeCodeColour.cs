using System;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;

namespace Course.Learning;

/// <summary>Escapes dynamic code/output before adding presentation-only token spans.</summary>
public static class RuntimeCodeColour
{
    private static readonly Regex Tokens = new(
        """
        (?<s>@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])')|(?<c>//[^\r\n]*|/\*[\s\S]*?\*/|^\s*#[^\r\n]*)|(?<nt></?[A-Za-z][^>]*>)|(?<k>\b(?:true|false|null|using|namespace|public|private|protected|class|record|static|readonly|const|var|new|return|async|await|void|string|int|bool|decimal|if|else|foreach|in|try|catch|throw|dotnet|run|build|test|watch|publish)\b)|(?<m>\b\d+(?:\.\d+)*\b)|(?<o>[=+!*/:<>?-]+)
        """,
        RegexOptions.Multiline | RegexOptions.CultureInvariant,
        TimeSpan.FromMilliseconds(100));

    public static string Highlight(string code, string language)
    {
        // The encoded fallback also handles large or unusually complex provider output safely.
        try
        {
            var output = new StringBuilder();
            var cursor = 0;
            foreach (Match token in Tokens.Matches(code))
            {
                output.Append(HtmlEncoder.Default.Encode(code[cursor..token.Index]));
                var kind = token.Groups["s"].Success ? "s"
                    : token.Groups["c"].Success ? "c"
                    : token.Groups["nt"].Success ? "nt"
                    : token.Groups["k"].Success ? "k"
                    : token.Groups["m"].Success ? "m" : "o";
                output.Append("<span class=\"tok-").Append(kind).Append("\">");
                output.Append(HtmlEncoder.Default.Encode(token.Value)).Append("</span>");
                cursor = token.Index + token.Length;
            }
            output.Append(HtmlEncoder.Default.Encode(code[cursor..]));
            return output.ToString();
        }
        catch (RegexMatchTimeoutException)
        {
            return HtmlEncoder.Default.Encode(code);
        }
    }
}
