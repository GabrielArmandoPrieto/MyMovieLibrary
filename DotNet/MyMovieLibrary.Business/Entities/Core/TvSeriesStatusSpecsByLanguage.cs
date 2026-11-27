using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdTvSerieStatus", "IdLanguage")]
[Table("TvSeriesStatusSpecsByLanguage")]
[Index("TvSerieStatus", Name = "IX_TvSeriesStatusSpecsByLanguage", IsUnique = true)]
public partial class TvSeriesStatusSpecsByLanguage
{
    [Key]
    public byte IdTvSerieStatus { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TvSerieStatus { get; set; } = null!;

    [ForeignKey("IdLanguage")]
    [InverseProperty("TvSeriesStatusSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerieStatus")]
    [InverseProperty("TvSeriesStatusSpecsByLanguages")]
    public virtual TvSeriesStatus IdTvSerieStatusNavigation { get; set; } = null!;
}
