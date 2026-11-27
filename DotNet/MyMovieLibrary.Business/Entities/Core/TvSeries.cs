using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("Title", Name = "IX_TvSeries_SearchCovering")]
[Index("Title", Name = "IX_TvSeries_Title")]
public partial class TvSeries
{
    [Key]
    public int IdTvSerie { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [StringLength(4000)]
    [Unicode(false)]
    public string Overview { get; set; } = null!;

    [Column("backdropImg")]
    public bool BackdropImg { get; set; }

    public bool PosterImg { get; set; }

    public byte IdTvSerieStatus { get; set; }

    public short? NumberOfEpisodes { get; set; }

    public byte? NumberOfSeasons { get; set; }

    public DateOnly? FirstAirDate { get; set; }

    public DateOnly? LastAirDate { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ImdbId { get; set; }

    [Column("TMDBId")]
    public int? Tmdbid { get; set; }

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();

    [ForeignKey("IdTvSerieStatus")]
    [InverseProperty("TvSeries")]
    public virtual TvSeriesStatus IdTvSerieStatusNavigation { get; set; } = null!;

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<TvSeriesCast> TvSeriesCasts { get; set; } = new List<TvSeriesCast>();

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<TvSeriesCrew> TvSeriesCrews { get; set; } = new List<TvSeriesCrew>();

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<TvSeriesSeason> TvSeriesSeasons { get; set; } = new List<TvSeriesSeason>();

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<TvSeriesSpecsByLanguage> TvSeriesSpecsByLanguages { get; set; } = new List<TvSeriesSpecsByLanguage>();

    [ForeignKey("IdTvSerie")]
    [InverseProperty("IdTvSeries")]
    public virtual ICollection<Genre> IdGenres { get; set; } = new List<Genre>();
}
