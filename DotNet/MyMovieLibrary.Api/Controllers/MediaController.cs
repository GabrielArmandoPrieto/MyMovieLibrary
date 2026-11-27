namespace MyMovieLibrary.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieLibrary.Api.DTOs;
using MyMovieLibrary.Business;
using MyMovieLibrary.Business.Search;
using MyMovieLibrary.Common;
using static MyMovieLibrary.Business.BeyondCore;
using static MyMovieLibrary.Business.BusinessCore;

/// <summary>
/// Exposes endpoints for searching catalog media, triggering crawl lookups, queueing media items,
/// retrieving/updating details, exporting episode guides, and running automatic translations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MediaController : ControllerBase
{
    private readonly BusinessCore businessCore;
    private readonly BeyondCore beyondCore;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="MediaController"/> class.
    /// </summary>
    /// <param name="businessCore">Core business service handling media queueing and catalog workflows.</param>
    /// <param name="beyondCore">Business service handling search, details, updates, and translations.</param>
    public MediaController(BusinessCore businessCore, BeyondCore beyondCore)
    {
        this.businessCore = businessCore;
        this.beyondCore = beyondCore;
    }
    #endregion

    #region [ Search ]
    /// <summary>
    /// Searches indexed media items using optional criteria, bookmarks, media type filter, and pagination.
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? criteria,
        [FromQuery] Languages language = Languages.es,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string[]? bookmarks = null,
        [FromQuery] bool allPages = false,
        [FromQuery] SearchMediaType filterBy = SearchMediaType.All)
    {
        var results = await beyondCore.Search(criteria, language, page, pageSize, bookmarks, allPages, filterBy);
        return Ok(results);
    }
    #endregion

    #region [ SearchToCrawl ]
    /// <summary>
    /// Queries external metadata sources to discover media candidates available for crawling.
    /// </summary>
    [HttpGet("search-to-crawl")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchToCrawl(
        [FromQuery] string query,
        [FromQuery] Languages language = Languages.en,
        [FromQuery] int page = 1,
        [FromQuery] MediaTypes filterBy = MediaTypes.NotSet)
    {
        try
        {
            var result = await beyondCore.SearchToCrawl(query, page, filterBy, language);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Error = ex.Message,
                StackTrace = ex.StackTrace,
                InnerError = ex.InnerException?.Message
            });
        }
    }
    #endregion

    #region [ EnqueueMedia ]
    /// <summary>
    /// Enqueues a movie or TV series for background metadata processing and ingestion.
    /// </summary>
    [HttpPost("enqueue")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EnqueueMedia([FromBody] EnqueueMediaRequest request)
    {
        var Payload = await businessCore.EnqueueMedia(request.MediaId, request.MediaType);
        return Ok(Payload);
    }
    #endregion

    #region [ GetMovieDetails ]
    /// <summary>
    /// Retrieves detailed metadata for a specific movie by its encoded identifier.
    /// </summary>
    [HttpGet("movie/{id}")]
    public async Task<IActionResult> GetMovieDetails(string id, [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetMovieDetails(id, language);
        if (Payload.result == BeyondCore.GetDetailsResult.Error)
            return BadRequest(Payload);

        return Ok(Payload);
    }
    #endregion 

    #region [ GetTvDetails ]
    /// <summary>
    /// Retrieves detailed metadata for a specific TV series by its encoded identifier.
    /// </summary>
    [HttpGet("tv/{id}")]
    public async Task<IActionResult> GetTvDetails(string id, [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetTvSerieDetails(id, language);
        if (Payload.result == BeyondCore.GetDetailsResult.Error)
            return BadRequest(Payload);

        return Ok(Payload);
    }
    #endregion

    #region [ GetTvSeasonDetails ]
    /// <summary>
    /// Retrieves detailed metadata for a specific TV season by its encoded identifier.
    /// </summary>
    [HttpGet("tv-season/{id}")]
    public async Task<IActionResult> GetTvSeasonDetails(string id, [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetTvSerieSeasonDetails(id, language);
        if (Payload.result == BeyondCore.GetDetailsResult.Error)
            return BadRequest(Payload);

        return Ok(Payload);
    }
    #endregion

    #region [ GetTvEpisodeDetails ]
    /// <summary>
    /// Retrieves detailed metadata for a specific TV episode by its encoded identifier.
    /// </summary>
    [HttpGet("tv-episode/{id}")]
    public async Task<IActionResult> GetTvEpisodeDetails(string id, [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetTvSerieEpisodeDetails(id, language);
        if (Payload.result == BeyondCore.GetDetailsResult.Error)
            return BadRequest(Payload);

        return Ok(Payload);
    }
    #endregion

    #region [ GetCastAndCrew ]
    /// <summary>
    /// Retrieves cast and crew details for a person identifier in the requested language.
    /// </summary>
    [HttpGet("castandcrew/{id}")]
    public async Task<IActionResult> GetCastAndCrew(string id, [FromQuery] Languages language = Languages.es)
    {
        var Payload = await beyondCore.GetCastAndCrewDetails(id, language);
        return Ok(Payload);
    }
    #endregion

    #region [ GetMediaFieldsUpdatable ]
    /// <summary>
    /// Identifies which localized fields can be updated for the requested batch of media items.
    /// </summary>
    [HttpPost("updatable-fields")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetMediaFieldsUpdatable(
        [FromBody] IEnumerable<BeyondCore.GetMediaFieldsUpdatableItem> items,
        [FromQuery] Languages language = Languages.es)
    {
        var payload = await beyondCore.GetMediaFieldsUpdatable(items, language);
        return Ok(payload);
    }
    #endregion

    #region [ BulkUpdates ]
    /// <summary>
    /// Applies localized title and overview updates across multiple media items in bulk.
    /// </summary>
    [HttpPut("bulk-update")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> BulkUpdates(
        [FromBody] BulkMediaUpdate[] bulks,
        [FromQuery] Languages language = Languages.es)
    {
        var payload = await beyondCore.BulkUpdates(bulks, language);
        if (!payload.result) return BadRequest(payload);
        return Ok(payload);
    }
    #endregion

    #region [ UpdateMovie ]
    /// <summary>
    /// Updates localized title and overview fields for a specific movie.
    /// </summary>
    [HttpPut("movie/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateMovie(
        string id,
        [FromBody] UpdateMediaRequestDto request,
        [FromQuery] Languages language = Languages.es)
    {
        var payload = await beyondCore.MovieUpdate(id, request.Title, request.Overview, language);
        if (payload.result == DirectoryResults.Error) return BadRequest(payload);
        return Ok(payload);
    }
    #endregion

    #region [ UpdateTvSeries ]
    /// <summary>
    /// Updates localized title and overview fields for a specific TV series.
    /// </summary>
    [HttpPut("tv/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateTvSeries(
        string id,
        [FromBody] UpdateMediaRequestDto request,
        [FromQuery] Languages language = Languages.es)
    {
        var payload = await beyondCore.TvSeriesUpdate(id, request.Title, request.Overview, language);
        if (payload.result == DirectoryResults.Error) return BadRequest(payload);
        return Ok(payload);
    }
    #endregion

    #region [ UpdateTvSeason ]
    /// <summary>
    /// Updates localized title and overview fields for a specific TV season.
    /// </summary>
    [HttpPut("tv-season/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateTvSeason(
        string id,
        [FromBody] UpdateMediaRequestDto request,
        [FromQuery] Languages language = Languages.es)
    {
        var payload = await beyondCore.TvSeasonUpdate(id, request.Title, request.Overview, language);
        if (payload.result == DirectoryResults.Error) return BadRequest(payload);
        return Ok(payload);
    }
    #endregion

    #region [ UpdateTvEpisode ]
    /// <summary>
    /// Updates localized title and overview fields for a specific TV episode.
    /// </summary>
    [HttpPut("tv-episode/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateTvEpisode(
        string id,
        [FromBody] UpdateMediaRequestDto request,
        [FromQuery] Languages language = Languages.es)
    {
        var payload = await beyondCore.TvEpisodeUpdate(id, request.Title, request.Overview, language);
        if (payload.result == DirectoryResults.Error)
            return BadRequest(payload);

        return Ok(payload);
    }
    #endregion

    #region [ DownloadEpisodeGuide ]
    /// <summary>
    /// Generates and returns a downloadable UTF-8 text episode guide for the specified TV series.
    /// </summary>
    [HttpGet("series/{idTvSerie}/download-episode-guide")]
    public async Task<IActionResult> DownloadEpisodeGuide(string idTvSerie, [FromQuery] Languages language = Languages.es)
    {
        var result = await beyondCore.GetEpisodeGuideFromTV(idTvSerie, language);

        if (!result.success) return Ok(result);

        // Encode guide text as UTF-8 so non-ASCII titles and synopses are preserved on download.
        byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(result.episodeGuide!);
        string fileName = $"EpisodeGuide_{idTvSerie}_{language}.txt";
        return File(fileBytes, "text/plain; charset=utf-8", fileName);
    }
    #endregion

    #region [ AutomaticTranslation ]
    /// <summary>
    /// Triggers automated translation for the requested media item and target language.
    /// </summary>
    [HttpPost("automatic-translation")]
    public async Task<IActionResult> AutomaticTranslation(
    [FromQuery] string id,
    [FromQuery] AutomaticTranslationType type,
    [FromQuery] Languages language)
    {
        var result = await beyondCore.AutomaticTranslation(id, type, language);
        return Ok(result);
    }
    #endregion
}