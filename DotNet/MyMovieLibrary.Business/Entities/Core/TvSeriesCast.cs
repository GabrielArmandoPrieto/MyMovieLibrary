using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("TvSeriesCast")]
[Index("IdTvSerie", "IdCastAndCrew", "Character", Name = "IX_TvSeriesCast", IsUnique = true)]
[Index("IdCastAndCrew", Name = "IX_TvSeriesCast_IdCastAndCrew")]
public partial class TvSeriesCast
{
    [Key]
    public int IdTvSeriesCast { get; set; }

    public int IdTvSerie { get; set; }

    public int IdCastAndCrew { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string Character { get; set; } = null!;

    public short? MainCast { get; set; }

    [ForeignKey("IdCastAndCrew")]
    [InverseProperty("TvSeriesCasts")]
    public virtual CastAndCrew IdCastAndCrewNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerie")]
    [InverseProperty("TvSeriesCasts")]
    public virtual TvSeries IdTvSerieNavigation { get; set; } = null!;

    [ForeignKey("IdTvSeriesCast")]
    [InverseProperty("IdTvSeriesCasts")]
    public virtual ICollection<TvSeriesEpisode> IdTvSerieEpisodes { get; set; } = new List<TvSeriesEpisode>();

    [ForeignKey("IdTvSeriesCast")]
    [InverseProperty("IdTvSeriesCastsNavigation")]
    public virtual ICollection<TvSeriesEpisode> IdTvSerieEpisodesNavigation { get; set; } = new List<TvSeriesEpisode>();
}
