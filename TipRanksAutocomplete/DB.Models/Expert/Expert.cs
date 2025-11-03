using System.Text.Json.Serialization;

namespace DB.Models.Expert;

public class Expert
{
  public string Name { get; set; } = string.Empty;
  public string? Firm { get; set; }
  [JsonPropertyName("type")]
  [JsonConverter(typeof(JsonStringEnumConverter))]
  public ExpertType ExpertType { get; set; }
}
