using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("Title", Name = "IX_Movies_SearchCovering")]
[Index("Title", Name = "IX_Movies_Title")]
public partial class Movie
{
    [Key]
    public int IdMovie { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [StringLength(3000)]
    [Unicode(false)]
    public string Overview { get; set; } = null!;

    public bool BackdropImg { get; set; }

    public bool PosterImg { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? Budget { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? Revenue { get; set; }

    public short? Runtime { get; set; }

    public DateOnly ReleaseDate { get; set; }

    [Column("TMDBId")]
    public int? Tmdbid { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ImdbId { get; set; }

    [InverseProperty("IdMovieNavigation")]
    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();

    [InverseProperty("IdMovieNavigation")]
    public virtual ICollection<MoviesCast> MoviesCasts { get; set; } = new List<MoviesCast>();

    [InverseProperty("IdMovieNavigation")]
    public virtual ICollection<MoviesCrew> MoviesCrews { get; set; } = new List<MoviesCrew>();

    [InverseProperty("IdMovieNavigation")]
    public virtual ICollection<MoviesSpecsByLanguage> MoviesSpecsByLanguages { get; set; } = new List<MoviesSpecsByLanguage>();

    [ForeignKey("IdMovie")]
    [InverseProperty("IdMovies")]
    public virtual ICollection<Country> IdCountries { get; set; } = new List<Country>();

    [ForeignKey("IdMovie")]
    [InverseProperty("IdMovies")]
    public virtual ICollection<Genre> IdGenres { get; set; } = new List<Genre>();
}
