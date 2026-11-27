namespace MyMovieLibrary.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieLibrary.Api.DTOs;
using MyMovieLibrary.Business;
using MyMovieLibrary.Common;
using static MyMovieLibrary.Business.BeyondCore;

/// <summary>
/// Manages bookmarks and their associations across media entities, directories, and bulk selections.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookmarksController : ControllerBase
{
    private readonly BeyondCore beyondCore;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="BookmarksController"/> class.
    /// </summary>
    /// <param name="beyondCore">Business logic service for Beyond organization and bookmark operations.</param>
    public BookmarksController(BeyondCore beyondCore)
    {
        this.beyondCore = beyondCore;
    }
    #endregion

    #region [ Select ]
    /// <summary>
    /// Retrieves a paginated list of bookmarks matching the optional search criteria and language.
    /// </summary>
    [HttpGet("select")]
    public async Task<ActionResult<IEnumerable<BookmarkSelectResponse>>> Select(
        [FromQuery] string? criteria,
        [FromQuery] Languages language = Languages.en,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = -1)
    {
        var results = await beyondCore.BookmarkSelect(criteria, language, page, pageSize);
        return Ok(results);
    }
    #endregion

    #region [ Create ]
    /// <summary>
    /// Creates a new bookmark entry in the specified language.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateBookmarkRequest request,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.BookmarkCreate(request.Bookmark, request.Notes, language);
        if (Payload.Result == BookmarkResults.Error) return BadRequest(Payload);
        return Ok(Payload);
    }
    #endregion

    #region [ Update ]
    /// <summary>
    /// Updates an existing bookmark's label and notes for the target language.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] UpdateBookmarkRequest request,
        [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.BookmarkUpdate(id, request.Bookmark, request.Notes, language);
        if (Payload == BookmarkResults.Error) return BadRequest(Payload);
        return Ok(Payload);
    }
    #endregion

    #region [ Delete ]
    /// <summary>
    /// Deletes a bookmark by its encoded identifier, requiring explicit confirmation when needed.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id, [FromQuery] bool confirmation = false)
    {
        var Payload = await beyondCore.BookmarkDelete(id, confirmation);
        if (Payload == BookmarkResults.Error) return BadRequest(Payload);
        return Ok(Payload);
    }
    #endregion

    #region [ AddTo ]
    /// <summary>
    /// Associates a bookmark with a specific media entity.
    /// </summary>
    [HttpPost("{id}/add-to")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddTo(
        string id,
        [FromBody] AddBookmarkEntityRequest request)
    {
        var Payload = await beyondCore.BookmarksAddTo(id, request.IdEntity, request.Type);
        return Ok(Payload);
    }
    #endregion

    #region [ RemoveFrom ]
    /// <summary>
    /// Removes a bookmark association from a specific media entity.
    /// </summary>
    [HttpPost("{id}/remove-from")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveFrom(
        string id,
        [FromBody] RemoveBookmarkEntityRequest request)
    {
        var Payload = await beyondCore.BookmarksRemoveFrom(id, request.IdEntity, request.Type);
        return Ok(Payload);
    }
    #endregion

    #region [ AddToContentsInDirectory ]
    /// <summary>
    /// Applies a bookmark to all media contents located within the specified directory.
    /// </summary>
    [HttpPost("{id}/add-to-directory/{idDirectory}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddToContentsInDirectory(string id, string idDirectory)
    {
        var Payload = await beyondCore.BookmarksAddToContentsInDirectory(id, idDirectory);
        return Ok(Payload);
    }
    #endregion

    #region [ RemoveContentsFromDirectory ]
    /// <summary>
    /// Removes a bookmark from all media contents located within the specified directory.
    /// </summary>
    [HttpPost("{id}/remove-from-directory/{idDirectory}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveContentsFromDirectory(string id, string idDirectory)
    {
        var Payload = await beyondCore.BookmarksRemoveContentsFromDirectory(id, idDirectory);
        return Ok(Payload);
    }
    #endregion

    #region [ AddToEntities ]
    /// <summary>
    /// Associates a bookmark with multiple media entities in a single batch operation.
    /// </summary>
    [HttpPost("{id}/add-to-entities")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddToEntities(
        string id,
        [FromBody] EntitiesAddToDirectory[] items)
    {
        var Payload = await beyondCore.BookmarksAddToEntities(id, items);
        return Ok(Payload);
    }
    #endregion

    #region [ RemoveFromEntities ]
    /// <summary>
    /// Removes a bookmark from multiple media entities in a single batch operation.
    /// </summary>
    [HttpPost("{id}/remove-from-entities")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveFromEntities(
        string id,
        [FromBody] EntitiesAddToDirectory[] items)
    {
        var Payload = await beyondCore.BookmarksRemoveFromEntities(id, items);
        return Ok(Payload);
    }
    #endregion
}