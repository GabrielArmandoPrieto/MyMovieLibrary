using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("TvSeriesCrew")]
[Index("IdTvSerie", "IdCastAndCrew", "IdDepartment", Name = "IX_TvSeriesCrew", IsUnique = true)]
[Index("IdCastAndCrew", Name = "IX_TvSeriesCrew_IdCastAndCrew")]
public partial class TvSeriesCrew
{
    [Key]
    public int IdTvSerieCrew { get; set; }

    public int IdTvSerie { get; set; }

    public int IdCastAndCrew { get; set; }

    public byte IdDepartment { get; set; }

    [ForeignKey("IdCastAndCrew")]
    [InverseProperty("TvSeriesCrews")]
    public virtual CastAndCrew IdCastAndCrewNavigation { get; set; } = null!;

    [ForeignKey("IdDepartment")]
    [InverseProperty("TvSeriesCrews")]
    public virtual Department IdDepartmentNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerie")]
    [InverseProperty("TvSeriesCrews")]
    public virtual TvSeries IdTvSerieNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerieCrew")]
    [InverseProperty("IdTvSerieCrews")]
    public virtual ICollection<TvSeriesEpisode> IdTvSerieEpisodes { get; set; } = new List<TvSeriesEpisode>();
}
