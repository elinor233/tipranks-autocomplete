using System.Text.Json;
using System.Text.Json.Serialization;
using DB.Models.Expert;
using DB.Models.Stock;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.DataLoader;

public class DataLoader
{
  private readonly IReadOnlyList<Stock> _stocks;
  private readonly IReadOnlyList<Expert> _experts;
  private readonly ILogger<DataLoader> _logger;

  public DataLoader(IConfiguration cfg, ILogger<DataLoader> logger)
  {
    _logger = logger;

    var root = Directory.GetCurrentDirectory();
    var stocksPath = Path.Combine(root, cfg["DataFiles:StocksPath"] ?? "Data/stocks.json"); // הגדרת נתיב או שימוש בברירת מחדל
    var expertsPath = Path.Combine(root, cfg["DataFiles:ExpertsPath"] ?? "Data/experts.json");

    _stocks = LoadStocks(stocksPath);
    _experts = LoadExperts(expertsPath);
  }
  public IReadOnlyList<Stock> GetStocks() => _stocks;
  public IReadOnlyList<Expert> GetExperts() => _experts;

  private IReadOnlyList<Stock> LoadStocks(string path)
  {
    try
    {
      var opts = new JsonSerializerOptions
      {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
      };

      if (!File.Exists(path))
      {
        _logger.LogWarning("Stocks file not found at {Path}", path);
        return Array.Empty<Stock>();
      }

      var json = File.ReadAllText(path);
      var list = JsonSerializer.Deserialize<List<Stock>>(json, opts);
      return (list ?? new()).AsReadOnly();
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, "Failed to parse stocks JSON at {Path}", path);
      return Array.Empty<Stock>();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Unexpected error while loading stocks from {Path}", path);
      return Array.Empty<Stock>();
    }
  }

  private IReadOnlyList<Expert> LoadExperts(string path)
  {
    try
    {
      if (!File.Exists(path))
      {
        _logger.LogWarning("Experts file not found at {Path}", path);
        return Array.Empty<Expert>();
      }

      var json = File.ReadAllText(path);
      var opts = new JsonSerializerOptions
      {
        PropertyNameCaseInsensitive = true
      };
      opts.Converters.Add(new JsonStringEnumConverter());

      var list = JsonSerializer.Deserialize<List<Expert>>(json, opts);
      return (list ?? new()).AsReadOnly();
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, "Failed to parse experts JSON at {Path}", path);
      return Array.Empty<Expert>();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Unexpected error while loading experts from {Path}", path);
      return Array.Empty<Expert>();
    }
  }

}
