using System.Text.Json.Serialization;

namespace HomeInventory.Scripts.Reports;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(CoverageReport))]
public sealed partial class ReportGeneratorJson : JsonSerializerContext;
