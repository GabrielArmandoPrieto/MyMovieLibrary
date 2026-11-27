using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("TvSeriesEpisode")]
public partial class TvSeriesEpisode
{
    [Key]
    public int IdTvSerieEpisode { get; set; }

    public int IdTvSerieSeason { get; set; }

    public short Episode { get; set; }

    public int? IdDirectory { get; set; }

    [Column("IdCD")]
    public short? IdCd { get; set; }

    [ForeignKey("IdCd")]
    [InverseProperty("TvSeriesEpisodes")]
    public virtual Cd? IdCdNavigation { get; set; }

    [ForeignKey("IdDirectory")]
    [InverseProperty("TvSeriesEpisodes")]
    public virtual Directory? IdDirectoryNavigation { get; set; }

    [InverseProperty("IdTvSerieEpisodeNavigation")]
    public virtual ICollection<TvSeriesEpisodeBookmarksTag> TvSeriesEpisodeBookmarksTags { get; set; } = new List<TvSeriesEpisodeBookmarksTag>();

    [InverseProperty("IdTvSerieEpisodeNavigation")]
    public virtual ICollection<TvSeriesEpisodeSpecsByLanguage> TvSeriesEpisodeSpecsByLanguages { get; set; } = new List<TvSeriesEpisodeSpecsByLanguage>();
}
