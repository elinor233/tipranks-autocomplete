using Models;

namespace Services.Interfaces;

public interface IAutocompleteService
{
  Task<IReadOnlyList<AutocompleteResult>> SearchAsync(string query);

}
