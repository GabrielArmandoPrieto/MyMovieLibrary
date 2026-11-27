using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond.Payloads;

public record TvSeriesEpisodeDetailPayload(
    string idTvSerieEpisode,
    string idTvSerieSeason,
    string idTvSerie,
    byte season,
    short episode,
    string tvSerie,
    string title,
    string overview,
    DateOnly? airDate,
    string? episodeImgUrl,
    short? runTime,
    string? imdbUrl,
    string? tmdbUrl,
    IEnumerable<CastMemberPayload> cast,
    IEnumerable<CastMemberPayload> guestStars,
    IEnumerable<CrewMemberPayload> crew,
    CDPayload? cd,
    DirectoryPayload? directory,
    Bookmark[]? bookmarks = null
);
