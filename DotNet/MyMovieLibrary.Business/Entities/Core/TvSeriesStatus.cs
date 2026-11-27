using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("TvSeriesStatus")]
[Index("TvSerieStatus", Name = "IX_TvSerieStatus", IsUnique = true)]
public partial class TvSeriesStatus
{
    [Key]
    public byte IdTvSerieStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TvSerieStatus { get; set; } = null!;

    [InverseProperty("IdTvSerieStatusNavigation")]
    public virtual ICollection<TvSeries> TvSeries { get; set; } = new List<TvSeries>();

    [InverseProperty("IdTvSerieStatusNavigation")]
    public virtual ICollection<TvSeriesStatusSpecsByLanguage> TvSeriesStatusSpecsByLanguages { get; set; } = new List<TvSeriesStatusSpecsByLanguage>();
}
