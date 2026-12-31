using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>The architecture page of the website, made from the XHTML that Asciidoctor creates.</summary>
public sealed class ArchitecturePage
{
    private readonly XElement _content;
    private readonly Uri _source;

    private ArchitecturePage(XElement content, Uri source)
    {
        _content = content;
        _source = source;
    }

    /// <summary>Reads the elements that Asciidoctor creates with the option --embedded.</summary>
    public static ArchitecturePage Parse(string xhtml, Uri repository) =>
        new(
            XElement.Parse($"<div>{xhtml}</div>", LoadOptions.PreserveWhitespace),
            new($"{repository}/tree/main/docs/architecture/README.adoc"));

    public IEnumerable<Diagram> FindDiagrams() =>
        FindDiagramBlocks(_content).Select(Describe);

    public string Render()
    {
        var title = _content.Elements("h1").Single().Value;
        return $$"""
            ---
            layout: default
            title: '{{title.Replace("'", "''", StringComparison.Ordinal)}}'
            permalink: /docs/architecture/index.html
            ---
            {% raw %}
            {{CreateContent().ToString(SaveOptions.DisableFormatting)}}
            {% endraw %}

            """;
    }

    private XElement CreateContent()
    {
        var content = new XElement(_content);
        foreach (var link in content.Descendants("a").Attributes("href"))
        {
            link.Value = Resolve(link.Value);
        }

        foreach (var block in FindDiagramBlocks(content).ToArray())
        {
            block.ReplaceWith(CreateImage(Describe(block)));
        }

        return content;
    }

    private string Resolve(string link)
    {
        if (link.StartsWith('#') || Uri.IsWellFormedUriString(link, UriKind.Absolute))
        {
            return link;
        }

        var target = new Uri(_source, link);
        return target.Segments switch
        {
            // The website has no pages for hidden directories.
            var path when path.Any(static segment => segment.StartsWith('.')) => target.AbsoluteUri,
            // The website shows a README.md as the page of its directory.
            [.., "README.md"] => GetPageLink(target, "."),
            [.., var file] when Path.GetExtension(file) == ".md" => GetPageLink(target, Path.ChangeExtension(file, "html")),
            _ => target.AbsoluteUri,
        };
    }

    private string GetPageLink(Uri file, string page) => _source.MakeRelativeUri(new(file, page + file.Fragment)).ToString();

    /// <summary>Creates an image that opens in its full size, because the page makes wide images smaller.</summary>
    private static XElement CreateImage(Diagram diagram)
    {
        var file = $"{diagram.Name}.svg";
        return new("a", new XAttribute("href", file), new XElement("img", new XAttribute("src", file), new XAttribute("alt", $"Diagram: {diagram.Title}")));
    }

    private static IEnumerable<XElement> FindDiagramBlocks(XElement content) =>
        from block in content.Descendants("pre")
        where block.Element("code")?.Attribute("data-lang")?.Value == "mermaid"
        select block;

    private static Diagram Describe(XElement block)
    {
        var heading = block.Ancestors().Elements().First(static element => element.Name.LocalName is "h2" or "h3" or "h4" or "h5" or "h6");
        return new(heading.GetAttribute("id").Value, heading.Value, block.Value);
    }
}
