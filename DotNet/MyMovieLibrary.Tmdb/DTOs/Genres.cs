using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record Genres(
    [property: JsonPropertyName("genres")] List<Genre_> Items
) : IGenres
{
    IEnumerable<IGenre> IGenres.Items => Items.Select(n => n as IGenre)!;
};

public record Genre_(
    [property: JsonPropertyName("id")] int _Id,
    [property: JsonPropertyName("name")] string Name = ""
) : IGenre
{
    [JsonIgnore]
    public string Id => _Id.ToString();

    public override string ToString()
    {
        return !string.IsNullOrEmpty(Name) ? $"{Id} - {Name}" : Id.ToString();
    }
}
