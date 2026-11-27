using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record CountryConfiguration(
    [property: JsonPropertyName("iso_3166_1")] string IsoCode,
    [property: JsonPropertyName("english_name")] string EnglishName,
    [property: JsonPropertyName("native_name")] string NativeName
) : ICountry;
