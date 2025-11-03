using System.Text.Json.Serialization;
using DB.Models;

namespace Models;

public class AutocompleteResult
{
  //[JsonConverter(typeof(JsonStringEnumConverter))]
  public ResultType Type { get; set; }
  public string Name { get; set; } = string.Empty;
  public string? Ticker { get; set; }
  public long? MarketCap { get; set; }

  //[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public string? ExpertType { get; set; }
}
