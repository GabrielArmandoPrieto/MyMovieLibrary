using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record Creator(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("original_name")] string OriginalName,
    [property: JsonPropertyName("gender")] Gender Gender,
    [property: JsonPropertyName("profile_path")] string? ProfilePath,
    [property: JsonPropertyName("popularity")] float? Popularity
) : IPersonBase
{
    [JsonIgnore]
    public string Id => _Id.ToString();
    public string DisplayName => string.IsNullOrEmpty(Name) ? OriginalName : Name;
    public IImage? Profile => Utilities.ImageRef(ProfilePath);
    public IImage? Poster => Profile;
    public string DisplayTitle => DisplayName;
}

public record Genre(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name
)
{
    [JsonIgnore]
    public string Id => _Id.ToString();
};

public record Country(
    [property: JsonPropertyName("iso_3166_1")] string Iso31661,
    [property: JsonPropertyName("name")] string Name
);

public record SpokenLanguage(
    [property: JsonPropertyName("english_name")] string EnglishName,
    [property: JsonPropertyName("iso_639_1")] string IsoCode,
    [property: JsonPropertyName("name")] string Name
) : ILanguage
{
    public string DisplayName => Name;
}
