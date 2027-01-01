using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class ArchitecturePageTests
{
    private const string _diagram = """
        <h1>Page</h1>
        <div class="sect1">
        <h2 id="runtime-view">Runtime View</h2>
        <div class="sectionbody">
        <div class="sect2">
        <h3 id="startup">Startup</h3>
        <div class="listingblock">
        <div class="content">
        <pre class="highlight"><code class="language-mermaid" data-lang="mermaid">graph TD
            A --&gt; B</code></pre>
        </div>
        </div>
        </div>
        </div>
        </div>
        """;

    [Fact]
    public void Render_Should_AddJekyllHeader()
    {
        var sut = CreateSut("<h1>Architecture's page</h1>");

        var actual = sut.Render();

        actual.Should().StartWith("""
            ---
            layout: default
            title: 'Architecture''s page'
            permalink: /docs/architecture/index.html
            ---

            """);
    }

    [Fact]
    public void Render_Should_KeepContentUnchanged()
    {
        const string content = "<h1>Page</h1>\n<p>Use <code>{{ value }}</code> &gt; <a id=\"empty\"></a> text</p>";
        var sut = CreateSut(content);

        var actual = sut.Render();

        actual.Should().Contain($"{{% raw %}}\n<div>{content}</div>\n{{% endraw %}}");
    }

    [Theory]
    [InlineData("../../src/Api/AppBuilder.cs", "https://github.com/owner/repo/tree/main/src/Api/AppBuilder.cs")]
    [InlineData("../features/registration.md#api", "../features/registration.html#api")]
    [InlineData("../README.md#features", "../#features")]
    [InlineData("../../.github/CONTRIBUTING.md", "https://github.com/owner/repo/tree/main/.github/CONTRIBUTING.md")]
    [InlineData("https://example.org/guide.md", "https://example.org/guide.md")]
    [InlineData("#startup", "#startup")]
    public void Render_Should_ResolveLink(string link, string expected)
    {
        var sut = CreateSut($"<h1>Page</h1><a href=\"{link}\">link</a>");

        var actual = sut.Render();

        actual.Should().Contain($"<a href=\"{expected}\">link</a>");
    }

    [Fact]
    public void FindDiagrams_Should_NameDiagramByItsSection()
    {
        var sut = CreateSut(_diagram);

        var actual = sut.FindDiagrams();

        actual.Should().Equal(new Diagram("startup", "Startup", "graph TD\n    A --> B"));
    }

    [Fact]
    public void FindDiagrams_Should_IgnoreOtherCode()
    {
        var sut = CreateSut("""<h1>Page</h1><pre><code class="language-csharp" data-lang="csharp">var x = 1;</code></pre><code>text</code>""");

        var actual = sut.FindDiagrams();

        actual.Should().BeEmpty();
    }

    [Fact]
    public void Render_Should_ShowDiagramAsImage()
    {
        var sut = CreateSut(_diagram);

        var actual = sut.Render();

        actual.Should()
            .Contain("""
                <div class="content">
                <a href="startup.svg"><img src="startup.svg" alt="Diagram: Startup" /></a>
                </div>
                """)
            .And.NotContain("graph TD");
    }

    private static ArchitecturePage CreateSut(string content) =>
        ArchitecturePage.Parse(content, new("https://github.com/owner/repo"));
}
