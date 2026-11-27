using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using MyMovieLibrary.Common.DTOs;

namespace MyMovieLibrary.Tmdb.DTOs;

public record MovieDetails(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("original_title")] string OriginalTitle,
    [property: JsonPropertyName("overview")] string Overview,
    [property: JsonPropertyName("backdrop_path")] string? BackdropPath,
    [property: JsonPropertyName("poster_path")] string? PosterPath,
    [property: JsonPropertyName("budget")] long Budget,
    [property: JsonPropertyName("origin_country")] List<string> OriginCountries,
    [property: JsonPropertyName("release_date")] string? ReleaseDateStr,
    [property: JsonPropertyName("revenue")] long Revenue,
    [property: JsonPropertyName("runtime")] int? RuntimeMinutes,

    [property: JsonPropertyName("genres")] List<Genre> Genres
) : IMovieDetails
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    public string DisplayTitle => !string.IsNullOrEmpty(Title) ? Title : OriginalTitle;

    public IImage? Poster => Utilities.ImageRef(PosterPath, ImageSizes.w300);

    public IImage? Backdrop => Utilities.ImageRef(BackdropPath, ImageSizes.w780);

    IEnumerable<string> IMovieDetails.Genres => Genres.Select(n => n.Id.ToString());

    IEnumerable<string> IMovieDetails.OriginCountries => OriginCountries;

    public override string ToString()
    {
        if (!string.IsNullOrEmpty(Title) && !string.IsNullOrEmpty(Id))
        {
            return $"{Id} - {Title}";
        }

        return base.ToString() ?? string.Empty;
    }
};