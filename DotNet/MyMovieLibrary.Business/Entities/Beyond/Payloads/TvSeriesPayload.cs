using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond.Payloads;

public record TvSeriesPayload(
    string idTvSerie,
    string title,
    string overview,
    string? backdropImgUrl,
    string? posterImgUrl,
    string statusName,
    short? numberOfEpisodes,
    byte? numberOfSeasons,
    DateOnly? firstAirDate,
    DateOnly? lastAirDate,
    string? imdbUrl,
    string? tmdbUrl,
    IEnumerable<CastMemberPayload> cast,
    IEnumerable<CrewMemberPayload> crew,
    IEnumerable<TvSeasonBasicPayload> Seasons,
    CDPayload? cd,
    DirectoryPayload? directory,
    Bookmark[]? bookmarks = null
);

public record TvSeasonBasicPayload(
    string idTvSerieSeason,
    byte season,
    string title,
    string? overview,
    string? posterImgUrl,
    DateOnly airDate,
    CDPayload? cd,
    DirectoryPayload? directory,
    Bookmark[]? bookmarks = null
);
