using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("Genre1", Name = "IX_GenresUS", IsUnique = true)]
public partial class Genre
{
    [Key]
    public int IdGenre { get; set; }

    [Column("Genre")]
    [StringLength(150)]
    [Unicode(false)]
    public string Genre1 { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? ImdbId { get; set; }

    [Column("TMDBId")]
    public int? Tmdbid { get; set; }

    [InverseProperty("IdGenreNavigation")]
    public virtual ICollection<GenresSpecsByLanguage> GenresSpecsByLanguages { get; set; } = new List<GenresSpecsByLanguage>();

    [ForeignKey("IdGenre")]
    [InverseProperty("IdGenres")]
    public virtual ICollection<Movie> IdMovies { get; set; } = new List<Movie>();

    [ForeignKey("IdGenre")]
    [InverseProperty("IdGenres")]
    public virtual ICollection<TvSeries> IdTvSeries { get; set; } = new List<TvSeries>();
}
