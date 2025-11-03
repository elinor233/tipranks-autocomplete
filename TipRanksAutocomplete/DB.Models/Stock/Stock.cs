namespace DB.Models.Stock;

public class Stock
{
  public string Ticker { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;
  public long MarketCap { get; set; }
}
