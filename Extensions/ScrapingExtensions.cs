using System.Globalization;
using System.Text.Json;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;

namespace JobFinder.Extensions;

/// <summary>
/// Helpers for extracting data from scraped HTML pages and embedded JSON.
/// </summary>
public static class ScrapingExtensions
{
    public static IHtmlDocument ToHtmlDocument(this string html) => new HtmlParser().ParseDocument(html);

    /// <summary>
    /// Text of the first element matching <paramref name="selector"/>, with whitespace collapsed; null if missing or empty.
    /// </summary>
    public static string? GetTextOrNull(this IParentNode node, string selector)
    {
        var text = node.QuerySelector(selector)?.TextContent;

        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    public static string? GetAttributeOrNull(this IParentNode node, string selector, string attribute)
    {
        var value = node.QuerySelector(selector)?.GetAttribute(attribute);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    public static DateTime? GetDateOrNull(this IParentNode node, string selector, string attribute, string format)
    {
        var value = node.GetAttributeOrNull(selector, attribute);

        return DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
    }

    /// <summary>
    /// Drops query parameters (e.g. tracking ones) from a URL.
    /// </summary>
    public static string? WithoutQuery(this string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        var queryIndex = url.IndexOf('?');
        return queryIndex < 0 ? url : url[..queryIndex];
    }

    /// <summary>
    /// Depth-first search for the first property named <paramref name="propertyName"/> anywhere in the JSON tree.
    /// </summary>
    public static JsonElement? FindProperty(this JsonElement element, string propertyName)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (property.NameEquals(propertyName))
                    {
                        return property.Value;
                    }

                    var found = property.Value.FindProperty(propertyName);
                    if (found is not null)
                    {
                        return found;
                    }
                }
                break;

            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    var found = item.FindProperty(propertyName);
                    if (found is not null)
                    {
                        return found;
                    }
                }
                break;
        }

        return null;
    }
}
