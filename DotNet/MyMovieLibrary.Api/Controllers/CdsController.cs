namespace MyMovieLibrary.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieLibrary.Api.DTOs;
using MyMovieLibrary.Business;
using MyMovieLibrary.Common;
using static MyMovieLibrary.Business.BeyondCore;

/// <summary>
/// Manages physical storage disc (CD) records, assigned media contents, and content summaries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CdsController : ControllerBase
{
    private readonly BeyondCore beyondCore;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="CdsController"/> class.
    /// </summary>
    /// <param name="beyondCore">Business service managing physical discs and media assignments.</param>
    public CdsController(BeyondCore beyondCore)
    {
        this.beyondCore = beyondCore;
    }
    #endregion

    #region [ Create ]
    /// <summary>
    /// Creates a new physical disc entry identified by letter and number.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCdRequest request)
    {
        var Payload = await beyondCore.CDCreate(request.Letter, request.Number);
        return Ok(Payload);
    }
    #endregion

    #region [ Update ]
    /// <summary>
    /// Updates the letter and number of an existing disc by its encoded identifier.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] UpdateCdRequest request)
    {
        var Payload = await beyondCore.CDUpdate(id, request.Letter, request.Number);
        return Ok(Payload);
    }
    #endregion

    #region [ Delete ]
    /// <summary>
    /// Deletes a disc entry by its encoded identifier, optionally confirming cascading or assigned items.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id, [FromQuery] bool confirmation = false)
    {
        var Payload = await beyondCore.CDDelete(id, confirmation);
        return Ok(Payload);
    }
    #endregion

    #region [ GetCds ]
    /// <summary>
    /// Retrieves all discs or a specific disc matching the optional encoded identifier.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCds(string? id)
    {
        var Payload = await beyondCore.GetCDs(id);
        return Ok(Payload);
    }
    #endregion

    #region [ GetContents ]
    /// <summary>
    /// Retrieves all media items associated with the specified disc in the requested language.
    /// </summary>
    [HttpGet("{id}/contents")]
    public async Task<IActionResult> GetContents(
        string id,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetCDContents(id, language);
        return Ok(Payload);
    }
    #endregion

    #region [ EntityAddTo ]
    /// <summary>
    /// Assigns a media entity to the specified disc.
    /// </summary>
    [HttpPost("{id}/add-entity")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EntityAddTo(
        string id,
        [FromBody] AddEntityToCdRequest request,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.EntityAddToCD(id, request.IdEntity, request.Type, language);
        return Ok(Payload);
    }
    #endregion

    #region [ EntitiesRemoveFrom ]
    /// <summary>
    /// Removes multiple media entities from the specified disc assignment.
    /// </summary>
    [HttpPost("{id}/remove-entities")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EntitiesRemoveFrom(
        string id,
        [FromBody] EntitiesAddToCD[] items,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.EntitiesRemoveFromCD(id, items, language);
        return Ok(Payload);
    }
    #endregion

    #region [ GetCDContentsSummary ]
    /// <summary>
    /// Returns a summary of media contents stored on the specified disc in the requested language.
    /// </summary>
    [HttpGet("{id}/summary")]
    public async Task<ActionResult<SearchPayload_>> GetCDContentsSummary(
        [FromRoute] string id,
        [FromQuery] Languages language = Languages.en)
    {
        var result = await beyondCore.GetCDContentsSummary(id, language);
        return Ok(result);
    }
    #endregion
}