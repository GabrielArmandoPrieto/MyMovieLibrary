using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdTvSerieEpisode", "IdLanguage")]
[Table("TvSeriesEpisodeSpecsByLanguage")]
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

    [ForeignKey("IdLanguage")]
    [InverseProperty("TvSeriesEpisodeSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("TvSeriesEpisodeSpecsByLanguages")]
    public virtual TvSeriesEpisode IdTvSerieEpisodeNavigation { get; set; } = null!;
}
