using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

public partial class TvSeries
{
    [Key]
    public int IdTvSerie { get; set; }

    public int? IdDirectory { get; set; }

    [Column("IdCD")]
    public short? IdCd { get; set; }

    [ForeignKey("IdCd")]
    [InverseProperty("TvSeries")]
    public virtual Cd? IdCdNavigation { get; set; }

    [ForeignKey("IdDirectory")]
    [InverseProperty("TvSeries")]
    public virtual Directory? IdDirectoryNavigation { get; set; }

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<TvSeriesBookmarksTag> TvSeriesBookmarksTags { get; set; } = new List<TvSeriesBookmarksTag>();

    [InverseProperty("IdTvSerieNavigation")]
    public virtual ICollection<TvSeriesSpecsByLanguage> TvSeriesSpecsByLanguages { get; set; } = new List<TvSeriesSpecsByLanguage>();
}
