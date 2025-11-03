using Microsoft.AspNetCore.Mvc;
using Models;
using Services.Interfaces;

namespace TipRanksAutocomplete.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutocompleteController : ControllerBase
{
  private readonly IAutocompleteService _service;
  private readonly ILogger<AutocompleteController> _logger;

  public AutocompleteController(IAutocompleteService service, ILogger<AutocompleteController> logger)
  {
    _service = service;
    _logger = logger;
  }

  [HttpGet]
  public async Task<IActionResult> Get([FromQuery] string query)
  {
    if (string.IsNullOrWhiteSpace(query))
    {
      return BadRequest(new ApiResponse<string>
      {
        Status = 400,
        Message = "Query parameter is required."
      });
    }

    try
    {
      var results = await _service.SearchAsync(query);

      if (results == null || results.Count == 0)
      {
        return NotFound(new ApiResponse<object>
        {
          Status = 404,
          Message = $"No results found for query '{query}'."
        });
      }

      return Ok(new ApiResponse<object>
      {
        Status = 200,
        Message = "Success",
        Data = results
      });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error while processing autocomplete request for query '{Query}'", query);

      return StatusCode(500, new ApiResponse<string>
      {
        Status = 500,
        Message = $"An internal server error"
      });
    }
  }
}
