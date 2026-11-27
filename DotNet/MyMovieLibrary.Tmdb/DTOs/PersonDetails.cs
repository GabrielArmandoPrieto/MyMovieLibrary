using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyMovieLibrary.Common;
using System.Text.Json.Serialization;
using MyMovieLibrary.Common.DTOs;

namespace MyMovieLibrary.Tmdb.DTOs;

public record PersonDetails(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string DisplayName,
    [property: JsonPropertyName("biography")] string Biography,
    [property: JsonPropertyName("birthday")] string? BirthdayStr,
    [property: JsonPropertyName("deathday")] string? DeathdayStr,

    [property: JsonPropertyName("gender")] Gender Gender,

    [property: JsonPropertyName("place_of_birth")] string? PlaceOfBirth,
    [property: JsonPropertyName("profile_path")] string? ProfilePath,
    [property: JsonPropertyName("imdb_id")] string? ImdbId,
    [property: JsonPropertyName("popularity")] float? Popularity
) : IPersonDetails
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    public virtual IImage? Profile => Utilities.ImageRef(ProfilePath);

    public IImage? Poster => Profile;

    public string DisplayTitle => DisplayName;

    public override string ToString()
    {
        if (!string.IsNullOrEmpty(DisplayName) && !string.IsNullOrEmpty(Id))
        {
            return $"{Id} - {DisplayName}";
        }

        return base.ToString() ?? string.Empty;
    }
};

public record PersonChanges(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("deathday")] string? DeathdayStr
) : IPersonChanges;

public record PersonChangesSummary(
    [property: JsonPropertyName("results")] List<PersonChangesSummaryItem> Results,
    [property: JsonPropertyName("page")] int Page,
    [property: JsonPropertyName("total_pages")] int TotalPages,
    [property: JsonPropertyName("total_results")] int TotalResults
);

public record PersonChangesSummaryItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("adult")] bool? Adult,
    [property: JsonPropertyName("softcore")] bool? Softcore
);