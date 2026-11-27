using MyMovieLibrary.Common;

namespace MyMovieLibrary.Api.DTOs;

public record SearchRequest(
    string Query,
    Languages Language = Languages.es,
    int Page = 1,
    int PageSize = 20
);
