using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;

namespace MyMovieLibrary.Tmdb.DTOs;

public record SearchMulti(
    [property: JsonPropertyName("page")] int Page,
    [property: JsonPropertyName("results")] List<SearchItem> Results,
    [property: JsonPropertyName("total_pages")] int TotalPages,
    [property: JsonPropertyName("total_results")] int TotalResults
) : ISearch
{
    IEnumerable<ISearchItem> ISearch.Results => Results.Select(n => (n as ISearchItem)!);

    [JsonIgnore]
    public int PageSize => 20;
}

public record SearchItem(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("overview")] string Overview = "",
    [property: JsonPropertyName("backdrop_path")] string? BackdropPath = null,
    [property: JsonPropertyName("poster_path")] string? PosterPath = null,
    [property: JsonPropertyName("profile_path")] string? ProfilePath = null,
    [property: JsonPropertyName("original_language")] string OriginalLanguage = "",
    [property: JsonPropertyName("genre_ids")] List<int> GenreIds = null!,

    [property: JsonPropertyName("release_date")] string? ReleaseDateStr = null,
    [property: JsonPropertyName("first_air_date")] string? FirstAirDateStr = null,

    [property: JsonPropertyName("title")] string Title = "",
    [property: JsonPropertyName("original_title")] string OriginalTitle = "",
    [property: JsonPropertyName("original_name")] string OriginalName = "",

    [property: JsonPropertyName("media_type")]
    [property: JsonConverter(typeof(JsonStringEnumConverter<MediaTypes>))]
    MediaTypes? MediaType = null
) : ISearchItem
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    [JsonIgnore]
    public virtual string DisplayTitle => string.IsNullOrEmpty(OriginalTitle) ? OriginalName : OriginalTitle;

    [JsonIgnore]
    IEnumerable<int> ISearchItem.GenreIds => GenreIds;

    public IImage? Poster => Utilities.ImageRef(PosterPath ?? ProfilePath, ImageSizes.w1280);

    public IImage? Backdrop => Utilities.ImageRef(BackdropPath, ImageSizes.w1280);

    public override string ToString()
    {
        if (!string.IsNullOrEmpty(DisplayTitle) && !string.IsNullOrEmpty(Id))
        {
            return $"{MediaType}: {Id} - {DisplayTitle}";
        }

        return base.ToString() ?? string.Empty;
    }
};
