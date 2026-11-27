using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;
public record Crew(
    [property: JsonPropertyName("cast")] List<CrewItem> Cast,
    [property: JsonPropertyName("crew")] List<CrewItem> crewItems
) : ICrew
{
    IEnumerable<ICrewItem> ICrew.Cast => Cast;
    IEnumerable<ICrewItem> ICrew.crew => crewItems.Where(Utilities.FilterCrewItemBy);
};

public record CrewItem(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("original_name")] string OriginalName,
    [property: JsonPropertyName("character")] string Character,
    [property: JsonPropertyName("known_for_department")] string KnownForDepartment,
    [property: JsonPropertyName("department")] string? Department,
    [property: JsonPropertyName("gender")] Gender Gender,
    [property: JsonPropertyName("profile_path")] string? ProfilePath,
    [property: JsonPropertyName("popularity")] float? Popularity,
    [property: JsonPropertyName("order")] short? Order = null
) : ICrewItem
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    [JsonIgnore]
    public virtual string DisplayName => string.IsNullOrEmpty(OriginalName) ? Name : OriginalName;

    [JsonIgnore]
    public virtual string EffectiveDepartment => string.IsNullOrEmpty(Department) ? KnownForDepartment : Department;

    [JsonIgnore]
    public byte? internalSeason { get; set; }

    [JsonIgnore]
    public short? internalEpisode { get; set; }

    public IImage? Profile => Utilities.ImageRef(ProfilePath);
};
