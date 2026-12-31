#!/usr/bin/env -S dotnet --
#:package Mermaider
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;
using Mermaider;
using Mermaider.Models;

// Arguments: the page that Asciidoctor converted to XHTML, the address of the repository, the directory of the page.
var page = ArchitecturePage.Parse(await File.ReadAllTextAsync(args[0]), new(args[1]));
await File.WriteAllTextAsync(Path.Combine(args[2], "README.adoc"), page.Render());

// Mermaider does not use the font to calculate the width of a label. Arial fits: https://github.com/nullean/mermaider/issues/191
var options = new RenderOptions { Font = "Arial", Transparent = false };
foreach (var diagram in page.FindDiagrams())
{
    // Fails when a section has two diagrams, because they would have the same name.
    await using var image = new StreamWriter(Path.Combine(args[2], $"{diagram.Name}.svg"), new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write });
    await image.WriteAsync(MermaidRenderer.RenderSvg(diagram.Source, options));
}
