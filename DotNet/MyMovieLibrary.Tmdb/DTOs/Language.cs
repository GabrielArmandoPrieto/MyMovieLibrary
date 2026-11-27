using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record Language(
    [property: JsonPropertyName("iso_639_1")] string IsoCode,
    [property: JsonPropertyName("english_name")] string EnglishName,
    [property: JsonPropertyName("name")] string Name
) : ILanguage
{
    [JsonIgnore]
    public virtual string DisplayName => string.IsNullOrEmpty(Name) ? EnglishName : Name;

    public override string ToString()
    {
        if (string.IsNullOrEmpty(DisplayName))
        {
            return base.ToString() ?? string.Empty;
        }

        return DisplayName;
    }
};
