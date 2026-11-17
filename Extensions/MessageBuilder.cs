using System.Net;
using System.Text;

namespace JobFinder.Extensions;

public static class MessageBuilder
{
    private const string EmptyValue = "—";

    /// <summary>
    /// Builds a messafe from <paramref name="template"/> with given <paramref name="replacableStrings"/>.
    /// </summary>
    public static string BuildMessageFromTemplate(string template, (string textToPlace, string? newText)[] replacableStrings)
    {
        var stringBuilder = new StringBuilder(template);

        foreach (var replacableString in replacableStrings)
        {
            stringBuilder.Replace(replacableString.textToPlace, Format(replacableString.newText));
        }

        return stringBuilder.ToString();
    }

    /// <summary>
    /// Builds a messafe from <paramref name="template"/> with <paramref name="items"/> and given lambda func of <paramref name="replaceFunc"/>.
    /// </summary>
    public static string BuildMessageFromTemplate<T>(string template, List<T> items, Func<T, ValueTuple<string,string?>[]> replaceFunc)
    {
        int capacity = template.Length * items.Count;

        var stringBuilder = new StringBuilder(capacity);

        foreach (var item in items)
        {
            stringBuilder.Append(template);
            var replacableStrings = replaceFunc(item);
            foreach (var replacableString in replacableStrings)
            {
                stringBuilder.Replace(replacableString.Item1, replacableString.Item2);
            }
        }

        return stringBuilder.ToString();
    }

    private static string Format(string? value) =>
        string.IsNullOrWhiteSpace(value) ? EmptyValue : WebUtility.HtmlEncode(value);
}
