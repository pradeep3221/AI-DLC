using Microsoft.AspNetCore.Mvc;

namespace AiDlc.Starter.API.Controllers;

/// <summary>
/// Sample resource controller demonstrating AI-DLC conventions:
/// async actions, proper HTTP verbs, typed responses.
/// Replace with your domain entity.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class FeaturesController : ControllerBase
{
    private static readonly List<FeatureDto> _store =
    [
        new("1", "First feature", true),
        new("2", "Second feature", false)
    ];

    /// <summary>List all features.</summary>
    [HttpGet]
    public ActionResult<IEnumerable<FeatureDto>> GetAll()
    {
        return Ok(_store);
    }

    /// <summary>Get a single feature by id.</summary>
    [HttpGet("{id}")]
    public ActionResult<FeatureDto> GetById(string id)
    {
        var feature = _store.FirstOrDefault(f => f.Id == id);
        return feature is null ? NotFound() : Ok(feature);
    }

    /// <summary>Create a new feature.</summary>
    [HttpPost]
    public ActionResult<FeatureDto> Create([FromBody] CreateFeatureRequest request)
    {
        var dto = new FeatureDto(
            Guid.NewGuid().ToString(),
            request.Name,
            request.IsEnabled);

        _store.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }
}

// ---------------------------------------------------------------------------
// DTOs — move to a shared Contracts project as the codebase grows
// ---------------------------------------------------------------------------
public record FeatureDto(string Id, string Name, bool IsEnabled);
public record CreateFeatureRequest(string Name, bool IsEnabled);
