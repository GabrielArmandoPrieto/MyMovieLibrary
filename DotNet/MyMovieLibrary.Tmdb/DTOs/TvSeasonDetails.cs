using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record TvSeasonDetails(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("air_date")] string? AirDateStr,
    [property: JsonPropertyName("name")] string? Title,
    [property: JsonPropertyName("overview")] string? Overview,
    [property: JsonPropertyName("episodes")] List<Episode> Episodes,
    [property: JsonPropertyName("poster_path")] string? PosterPath
) : ITvSeasonDetails
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    IEnumerable<IEpisode> ITvSeasonDetails.Episodes => Episodes;

    public IImage? Poster => Utilities.ImageRef(PosterPath, ImageSizes.w300);
}

public record Episode(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("overview")] string Overview,
    [property: JsonPropertyName("air_date")] string? AirDateStr,
    [property: JsonPropertyName("episode_number")] int EpisodeNumber,
    [property: JsonPropertyName("runtime")] int? Runtime,
    [property: JsonPropertyName("season_number")] int SeasonNumber,
    [property: JsonPropertyName("still_path")] string? StillPath,
    [property: JsonPropertyName("crew")] List<CrewItem> Crew,
    [property: JsonPropertyName("guest_stars")] List<CrewItem> GuestStars
) : IEpisode
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    public IImage? Still => Utilities.ImageRef(StillPath);

    IEnumerable<ICrewItem> IEpisode.Crew => Crew.Where(Utilities.FilterCrewItemBy);

    IEnumerable<ICrewItem> IEpisode.GuestStars => GuestStars;
};
