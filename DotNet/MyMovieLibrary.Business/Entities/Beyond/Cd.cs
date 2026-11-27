using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("CDs")]
[Index("Letter", "Number", Name = "IX_CDs", IsUnique = true)]
public partial class Cd
{
    [Key]
    [Column("IdCD")]
    public short IdCd { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Letter { get; set; } = null!;

    public short Number { get; set; }

    [InverseProperty("IdCdNavigation")]
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();

    [InverseProperty("IdCdNavigation")]
    public virtual ICollection<TvSeries> TvSeries { get; set; } = new List<TvSeries>();

    [InverseProperty("IdCdNavigation")]
    public virtual ICollection<TvSeriesEpisode> TvSeriesEpisodes { get; set; } = new List<TvSeriesEpisode>();

    [InverseProperty("IdCdNavigation")]
    public virtual ICollection<TvSeriesSeason> TvSeriesSeasons { get; set; } = new List<TvSeriesSeason>();
}
