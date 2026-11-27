using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("TvSeriesEpisode")]
[Index("IdTvSerieSeason", "Episode", Name = "IX_TvSeriesEpisode_1", IsUnique = true)]
public partial class TvSeriesEpisode
{
    [Key]
    public int IdTvSerieEpisode { get; set; }

    public int IdTvSerieSeason { get; set; }

    public short Episode { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [StringLength(4000)]
    [Unicode(false)]
    public string Overview { get; set; } = null!;

    public DateOnly? AirDate { get; set; }

    public bool EpisodeImg { get; set; }

    public short? RunTime { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ImdbId { get; set; }

    [Column("TMDBId")]
    public int? Tmdbid { get; set; }

    [InverseProperty("IdTvSerieEpisodeNavigation")]
    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();

    [ForeignKey("IdTvSerieSeason")]
    [InverseProperty("TvSeriesEpisodes")]
    public virtual TvSeriesSeason IdTvSerieSeasonNavigation { get; set; } = null!;

    [InverseProperty("IdTvSerieEpisodeNavigation")]
    public virtual ICollection<TvSeriesEpisodeSpecsByLanguage> TvSeriesEpisodeSpecsByLanguages { get; set; } = new List<TvSeriesEpisodeSpecsByLanguage>();

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("IdTvSerieEpisodes")]
    public virtual ICollection<TvSeriesCrew> IdTvSerieCrews { get; set; } = new List<TvSeriesCrew>();

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("IdTvSerieEpisodes")]
    public virtual ICollection<TvSeriesCast> IdTvSeriesCasts { get; set; } = new List<TvSeriesCast>();

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("IdTvSerieEpisodesNavigation")]
    public virtual ICollection<TvSeriesCast> IdTvSeriesCastsNavigation { get; set; } = new List<TvSeriesCast>();
}
