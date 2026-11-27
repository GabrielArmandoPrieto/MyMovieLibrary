using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[PrimaryKey("IdTvSerieEpisode", "IdLanguage")]
[Table("TvSeriesEpisodeSpecsByLanguage")]
[Index("IdLanguage", Name = "IX_Beyond_TvSeriesEpisodeSpecs_Search")]
public partial class TvSeriesEpisodeSpecsByLanguage
{
    [Key]
    public int IdTvSerieEpisode { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? Overview { get; set; }

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("TvSeriesEpisodeSpecsByLanguages")]
    public virtual TvSeriesEpisode IdTvSerieEpisodeNavigation { get; set; } = null!;
}
