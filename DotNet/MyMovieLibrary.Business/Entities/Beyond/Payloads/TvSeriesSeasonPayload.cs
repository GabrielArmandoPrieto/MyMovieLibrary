using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond.Payloads;

public record TvSeriesSeasonPayload(
    string idTvSerieSeason,
    string idTvSerie,
    string tvSerie,
    byte season,
    string title,
    string overview,
    DateOnly airDate,
    string? posterImgUrl,
    IEnumerable<TvSeriesEpisodeBasicPayload> episodes,
    CDPayload? cd,
    DirectoryPayload? directory,
    Bookmark[]? bookmarks = null
);

public record TvSeriesEpisodeBasicPayload(
    string idTvSerieEpisode,
    short episode,
    string title,
    string overview,
    DateOnly? airDate,
    string? episodeImgUrl,
    short? runTime,
    CDPayload? cd,
    DirectoryPayload? directory,
    Bookmark[]? bookmarks = null
);
