using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdTvSerieSeason", "IdLanguage")]
[Table("TvSeriesSeasonSpecsByLanguage")]
public partial class TvSeriesSeasonSpecsByLanguage
{
    [Key]
    public int IdTvSerieSeason { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? Overview { get; set; }

    [ForeignKey("IdLanguage")]
    [InverseProperty("TvSeriesSeasonSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerieSeason")]
    [InverseProperty("TvSeriesSeasonSpecsByLanguages")]
    public virtual TvSeriesSeason IdTvSerieSeasonNavigation { get; set; } = null!;
}
