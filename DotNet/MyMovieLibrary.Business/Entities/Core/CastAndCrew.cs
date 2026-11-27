using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("CastAndCrew")]
[Index("Name", Name = "IX_CastAndCrews_SearchCovering")]
public partial class CastAndCrew
{
    [Key]
    public int IdCastAndCrew { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(4000)]
    [Unicode(false)]
    public string? Biography { get; set; }

    public DateOnly? Birthday { get; set; }

    public DateOnly? Deathday { get; set; }

    public byte IdGender { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PlaceOfBirth { get; set; }

    public float? Popularity { get; set; }

    public bool ProfileImg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ImdbId { get; set; }

    [Column("TMDBId")]
    public int? Tmdbid { get; set; }

    [InverseProperty("IdCastAndCrewNavigation")]
    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();

    [InverseProperty("IdCastAndCrewNavigation")]
    public virtual ICollection<CastAndCrewSpecsByLanguage> CastAndCrewSpecsByLanguages { get; set; } = new List<CastAndCrewSpecsByLanguage>();

    [ForeignKey("IdGender")]
    [InverseProperty("CastAndCrews")]
    public virtual Gender IdGenderNavigation { get; set; } = null!;

    [InverseProperty("IdCastAndCrewNavigation")]
    public virtual ICollection<MoviesCast> MoviesCasts { get; set; } = new List<MoviesCast>();

    [InverseProperty("IdCastAndCrewNavigation")]
    public virtual ICollection<MoviesCrew> MoviesCrews { get; set; } = new List<MoviesCrew>();

    [InverseProperty("IdCastAndCrewNavigation")]
    public virtual ICollection<TvSeriesCast> TvSeriesCasts { get; set; } = new List<TvSeriesCast>();

    [InverseProperty("IdCastAndCrewNavigation")]
    public virtual ICollection<TvSeriesCrew> TvSeriesCrews { get; set; } = new List<TvSeriesCrew>();
}
