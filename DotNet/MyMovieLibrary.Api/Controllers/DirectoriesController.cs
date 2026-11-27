namespace MyMovieLibrary.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieLibrary.Api.DTOs;
using MyMovieLibrary.Business;
using MyMovieLibrary.Common;
using static MyMovieLibrary.Business.BeyondCore;

/// <summary>
/// Manages hierarchical virtual/storage directories, media assignments, and directory content summaries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DirectoriesController : ControllerBase
{
    private readonly BeyondCore beyondCore;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="DirectoriesController"/> class.
    /// </summary>
    /// <param name="beyondCore">Business service managing directory trees and assigned media items.</param>
    public DirectoriesController(BeyondCore beyondCore)
    {
        this.beyondCore = beyondCore;
    }
    #endregion

    #region [ Create ]
    /// <summary>
    /// Creates a new directory under an optional parent directory.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateDirectoryRequest request)
    {
        var Payload = await beyondCore.DirectoryCreate(request.Directory, request.ParentId);
        return Ok(Payload);
    }
    #endregion

    #region [ Update ]
    /// <summary>
    /// Updates an existing directory's path/name and optional parent relationship.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] UpdateDirectoryRequest request)
    {
        var Payload = await beyondCore.DirectoryUpdate(id, request.Directory, request.ParentId);
        return Ok(Payload);
    }
    #endregion

    #region [ Delete ]
    /// <summary>
    /// Deletes a directory by its encoded identifier, requiring confirmation when applicable.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id, [FromQuery] bool confirmation = false)
    {
        var Payload = await beyondCore.DirectoryDelete(id, confirmation);
        return Ok(Payload);
    }
    #endregion

    #region [ GetDirectories ]
    /// <summary>
    /// Lists child or root directories filtered by an optional encoded parent identifier.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDirectories([FromQuery] string? parentId = null)
    {
        var Payload = await beyondCore.GetDirectories(parentId);
        return Ok(Payload);
    }
    #endregion

    #region [ GetDirectoryContents ]
    /// <summary>
    /// Retrieves media items associated with the specified directory in the requested language.
    /// </summary>
    [HttpGet("{id}/contents")]
    public async Task<IActionResult> GetDirectoryContents(
        string id,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetDirectoryContents(id, language);
        return Ok(Payload);
    }
    #endregion

    #region [ EntityAddToDirectory ]
    /// <summary>
    /// Assigns a media entity to the specified directory.
    /// </summary>
    [HttpPost("{id}/add-entity")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EntityAddToDirectory(
        string id,
        [FromBody] AddEntityToDirectoryRequest request,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.EntityAddToDirectory(id, request.IdEntity, request.Type, language);
        if (Payload.result == DirectoryResults.Error) return BadRequest(Payload);
        return Ok(Payload);
    }
    #endregion

    #region [ GetDirectoryContentsSummary ]
    /// <summary>
    /// Returns a summary of media contents inside the specified directory in the requested language.
    /// </summary>
    [HttpGet("{id}/summary")]
    public async Task<ActionResult<SearchPayload_>> GetDirectoryContentsSummary(
        [FromRoute] string id,
        [FromQuery] Languages language = Languages.en)
    {
        var result = await beyondCore.GetDirectoryContentsSummary(id, language);
        return Ok(result);
    }
    #endregion

    #region [ EntitiesRemoveFromDirectory ]
    /// <summary>
    /// Removes multiple media entities from the specified directory.
    /// </summary>
    [HttpPost("{id}/remove-entities")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EntitiesRemoveFromDirectory(
        string id,
        [FromBody] EntitiesAddToDirectory[] items,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.EntitiesRemoveFromDirectory(id, items, language);
        if (Payload.result == DirectoryResults.Error) return BadRequest(Payload);
        return Ok(Payload);
    }
    #endregion
}