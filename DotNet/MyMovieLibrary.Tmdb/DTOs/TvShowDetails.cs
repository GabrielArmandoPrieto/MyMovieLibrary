using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using MyMovieLibrary.Common.DTOs;

namespace MyMovieLibrary.Tmdb.DTOs;

public record TvShowDetails(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("original_name")] string OriginalName,
    [property: JsonPropertyName("overview")] string Overview,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("backdrop_path")] string? BackdropPath,
    [property: JsonPropertyName("poster_path")] string? PosterPath,
    [property: JsonPropertyName("in_production")] bool InProduction,
    [property: JsonPropertyName("languages")] List<string> Languages,
    [property: JsonPropertyName("origin_country")] List<string> OriginCountries,
    [property: JsonPropertyName("number_of_episodes")] int? NumberOfEpisodes,
    [property: JsonPropertyName("number_of_seasons")] int? NumberOfSeasons,

    [property: JsonPropertyName("first_air_date")] string? FirstAirDateStr,
    [property: JsonPropertyName("last_air_date")] string? LastAirDateStr,

    [property: JsonPropertyName("created_by")] List<Creator> CreatedBy,
    [property: JsonPropertyName("genres")] List<Genre> Genres,
    [property: JsonPropertyName("seasons")] List<Season> Seasons,
    [property: JsonPropertyName("spoken_languages")] List<SpokenLanguage> SpokenLanguages
) : ITvShowDetails
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    public virtual string DisplayTitle => (string.IsNullOrEmpty(Name) ? OriginalName : Name ?? string.Empty).Trim();

    public IImage? Poster => Utilities.ImageRef(PosterPath);

    public IImage? Backdrop => Utilities.ImageRef(BackdropPath, ImageSizes.w780);

    public string? ReleaseDateStr => null;

    IEnumerable<string> ITvShowDetails.Languages => Languages;

    IEnumerable<IPersonBase> ITvShowDetails.CreatedBy => CreatedBy;

    IEnumerable<string> ITvShowDetails.Genres => Genres.Select(n => n.Id.ToString());

    IEnumerable<ISeason> ITvShowDetails.Seasons => Seasons;

    IEnumerable<string> ITvShowDetails.OriginCountries => OriginCountries;

    IEnumerable<ILanguage> ITvShowDetails.SpokenLanguages => SpokenLanguages;
};

public record Season(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("overview")] string Overview,
    [property: JsonPropertyName("poster_path")] string? PosterPath,
    [property: JsonPropertyName("season_number")] int SeasonNumber,
    [property: JsonPropertyName("episode_count")] int EpisodeCount,
    [property: JsonPropertyName("air_date")] string? AirDateStr
) : ISeason
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    public IImage? Poster => Utilities.ImageRef(PosterPath);
}


