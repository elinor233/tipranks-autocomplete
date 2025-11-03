using DB.Models;
using DB.Models.Expert;
using DB.Models.Stock;
using Infrastructure.DataLoader;
using Models;
using Services.Interfaces;

namespace Services.Services;

public class AutocompleteService : IAutocompleteService
{
  private readonly DataLoader _data;

  public AutocompleteService(DataLoader data)
  {
    _data = data;

  }
  public Task<IReadOnlyList<AutocompleteResult>> SearchAsync(string query)
  {
    try
    {
      if (string.IsNullOrWhiteSpace(query))
        return Task.FromResult<IReadOnlyList<AutocompleteResult>>(Array.Empty<AutocompleteResult>());

      var normalizedQuery = query.Trim().ToLowerInvariant();
      var stockMatches = _data.GetStocks()
                .Select(s => new
                {
                  Score = Math.Max(Score(s.Ticker, normalizedQuery), Score(s.Name, normalizedQuery)),
                  Dto = new AutocompleteResult
                  {
                    Type = ResultType.Stock,
                    Ticker = s.Ticker,
                    Name = s.Name,
                    MarketCap = s.MarketCap,
                    ExpertType = null
                  }
                })
                .Where(x => x.Score > 0);
      var expertMatches = _data.GetExperts()
                .Select(e => new
                {
                  Score = Score(e.Name, normalizedQuery),
                  Dto = new AutocompleteResult
                  {
                    Type = ResultType.Expert,
                    Ticker = null,
                    Name = e.Name,
                    MarketCap = null,
                    ExpertType = e.ExpertType.ToString()
                  }
                })
                .Where(x => x.Score > 0);

      var results = stockMatches
          .Concat(expertMatches)
          .OrderByDescending(x => x.Score) 
          .ThenBy(x => x.Dto.Type)
          .ThenBy(x => x.Dto.Name, StringComparer.OrdinalIgnoreCase)
          .Select(x => x.Dto)
          .Take(10)
          .ToList();


      return Task.FromResult<IReadOnlyList<AutocompleteResult>>(results);
    }
    catch
    {
      return Task.FromResult<IReadOnlyList<AutocompleteResult>>(Array.Empty<AutocompleteResult>());
    }
  }
  private static int Score(string? value, string query)
  {
    const int Exact = 3;
    const int StartsWith = 2;
    const int Contains = 1;
    if (string.IsNullOrEmpty(value)) return 0;

    var v = value.ToLowerInvariant();
    if (v == query) return Exact;
    if (v.StartsWith(query)) return StartsWith;
    if (v.Contains(query)) return Contains;
    return 0;
  }
}
