using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("TvSeriesSeason")]
[Index("IdTvSerie", "Season", Name = "IX_TvSeriesSeason", IsUnique = true)]
public partial class TvSeriesSeason
{
    [Key]
    public int IdTvSerieSeason { get; set; }

    public int IdTvSerie { get; set; }

    public byte Season { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [StringLength(4000)]
    [Unicode(false)]
    public string Overview { get; set; } = null!;

    public DateOnly AirDate { get; set; }

    public bool PosterImg { get; set; }

    [InverseProperty("IdTvSerieSeasonNavigation")]
    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();

    [ForeignKey("IdTvSerie")]
    [InverseProperty("TvSeriesSeasons")]
    public virtual TvSeries IdTvSerieNavigation { get; set; } = null!;

    [InverseProperty("IdTvSerieSeasonNavigation")]
    public virtual ICollection<TvSeriesEpisode> TvSeriesEpisodes { get; set; } = new List<TvSeriesEpisode>();

    [InverseProperty("IdTvSerieSeasonNavigation")]
    public virtual ICollection<TvSeriesSeasonSpecsByLanguage> TvSeriesSeasonSpecsByLanguages { get; set; } = new List<TvSeriesSeasonSpecsByLanguage>();
}
