using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("TvSeriesSeason")]
public partial class TvSeriesSeason
{
    [Key]
    public int IdTvSerieSeason { get; set; }

    public int IdTvSerie { get; set; }

    public byte Season { get; set; }

    public int? IdDirectory { get; set; }

    [Column("IdCD")]
    public short? IdCd { get; set; }

    [ForeignKey("IdCd")]
    [InverseProperty("TvSeriesSeasons")]
    public virtual Cd? IdCdNavigation { get; set; }

    [ForeignKey("IdDirectory")]
    [InverseProperty("TvSeriesSeasons")]
    public virtual Directory? IdDirectoryNavigation { get; set; }

    [InverseProperty("IdTvSerieSeasonNavigation")]
    public virtual ICollection<TvSeriesSeasonBookmarksTag> TvSeriesSeasonBookmarksTags { get; set; } = new List<TvSeriesSeasonBookmarksTag>();

    [InverseProperty("IdTvSerieSeasonNavigation")]
    public virtual ICollection<TvSeriesSeasonSpecsByLanguage> TvSeriesSeasonSpecsByLanguages { get; set; } = new List<TvSeriesSeasonSpecsByLanguage>();
}
