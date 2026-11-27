using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class Bookmark
{
    [Key]
    public int IdBookmark { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string Notes { get; set; } = null!;

    public byte? IdBookmarkTag { get; set; }

    public int? IdCastAndCrew { get; set; }

    public int? IdMovie { get; set; }

    public int? IdTvSerie { get; set; }

    public int? IdTvSerieEpisode { get; set; }

    public int? IdTvSerieSeason { get; set; }

    [ForeignKey("IdBookmarkTag")]
    [InverseProperty("Bookmarks")]
    public virtual BookmarksTag? IdBookmarkTagNavigation { get; set; }

    [ForeignKey("IdCastAndCrew")]
    [InverseProperty("Bookmarks")]
    public virtual CastAndCrew? IdCastAndCrewNavigation { get; set; }

    [ForeignKey("IdMovie")]
    [InverseProperty("Bookmarks")]
    public virtual Movie? IdMovieNavigation { get; set; }

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("Bookmarks")]
    public virtual TvSeriesEpisode? IdTvSerieEpisodeNavigation { get; set; }

    [ForeignKey("IdTvSerie")]
    [InverseProperty("Bookmarks")]
    public virtual TvSeries? IdTvSerieNavigation { get; set; }

    [ForeignKey("IdTvSerieSeason")]
    [InverseProperty("Bookmarks")]
    public virtual TvSeriesSeason? IdTvSerieSeasonNavigation { get; set; }
}
