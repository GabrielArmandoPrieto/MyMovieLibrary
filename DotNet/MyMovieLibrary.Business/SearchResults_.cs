using MyMovieLibrary.Business.Entities.Beyond;
using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Search;

public enum SearchResultsType
{
    ExternalProvider,
    Local
}

public enum SearchResultsMediaType
{
    movie,
    tv,
    tvSeason,
    tvEpisode,
    castAndCrew
}

[Flags]
public enum SearchMediaType: byte
{
    None = 0,
    movie = 1 << 0,
    tv = 1 << 1,
    tvSeason = 1 << 2,
    tvEpisode = 1 << 3,
    castAndCrew = 1 << 4,
    All = movie | tv | tvSeason | tvEpisode | castAndCrew
}

public record SearchResults_(int Id, DateOnly? ReleaseDate, string? ImgUrl, SearchResultsType Type, SearchResultsMediaType MediaType, Entities.Beyond.Payloads.Bookmark[]? bookmarks = null)
{    
    public string? Title { get; set; }

    public string? Overview { get; set; }

    public string? Cd { get; set; }

    public short? IdCd { get; set; }

    public string? Directory { get; set; }

    public int? IdDirectory { get; set; }

    public string? Serie { get; set; }

    public int? IdSerie { get; set; }

    public byte? Season { get; set; }

    public int? IdSeason { get; set; }

    public short? Episode { get; set; }
}

public record SearchResults(
    string Id, 
    DateOnly? ReleaseDate, 
    string? ImgUrl, 
    SearchResultsType Type, 
    SearchResultsMediaType MediaType, 
    string? Title, 
    string? Overview,
    string? Cd,
    string? IdCd,
    string? Directory,
    string? IdDirectory,
    string? Serie,
    string? IdSerie,
    byte? Season,
    string? IdSeason,
    short? Episode, 
    Entities.Beyond.Payloads.Bookmark[]? bookmarks = null);

public enum SearchCrawlType
{
    Success,
    ShortCriteriaLength,
    EmptyCriteriaInput,
    Error,
    NoItems
}

public record SearchCrawl(
    SearchCrawlType Type,
    int? PageSize = null,
    IEnumerable<SearchCrawlItem>? Items = null);

public record SearchCrawlItem(
    string Id,
    string? idItemOnDB,
    MediaTypes MediaType,
    string Title,
    string? Overview,
    string? PosterPath,
    string providerUrl,
    DateOnly? ReleaseDate);
