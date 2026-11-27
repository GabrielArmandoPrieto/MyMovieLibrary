using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[PrimaryKey("IdTvSerie", "IdLanguage")]
[Table("TvSeriesSpecsByLanguage")]
[Index("IdLanguage", Name = "IX_Beyond_TvSeriesSpecs_Search")]
public partial class TvSeriesSpecsByLanguage
{
    [Key]
    public int IdTvSerie { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? Overview { get; set; }

    [ForeignKey("IdTvSerie")]
    [InverseProperty("TvSeriesSpecsByLanguages")]
    public virtual TvSeries IdTvSerieNavigation { get; set; } = null!;
}
