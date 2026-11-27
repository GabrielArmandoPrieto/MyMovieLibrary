using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond.Payloads;

public record MoviesPayload(
    string idMovie,
    string title,
    string overview,
    string? backdropImgUrl,
    string? posterImgUrl,
    decimal? budget,
    decimal? revenue,
    short? runtime,
    DateOnly releaseDate,
    string? tmdbUrl,
    string? imdbUrl,
    IEnumerable<string> countries,
    IEnumerable<CastMemberPayload> cast,
    IEnumerable<CrewMemberPayload> crew,
    CDPayload? cd,
    DirectoryPayload? directory,
    Bookmark[]? bookmarks
);
