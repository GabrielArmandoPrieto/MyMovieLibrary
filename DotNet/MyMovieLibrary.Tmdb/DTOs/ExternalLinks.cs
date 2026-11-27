using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record ExternalLinks(
    [property: JsonPropertyName("imdb_id")] string? ImdbId
) : IExternalLinks
{
    // TODO: Validar esto...
    public string? TMDBId => null;
}
