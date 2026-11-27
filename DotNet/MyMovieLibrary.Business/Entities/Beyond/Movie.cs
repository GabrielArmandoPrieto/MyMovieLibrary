using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

public partial class Movie
{
    [Key]
    public int IdMovie { get; set; }

    public int? IdDirectory { get; set; }

    [Column("IdCD")]
    public short? IdCd { get; set; }

    [ForeignKey("IdCd")]
    [InverseProperty("Movies")]
    public virtual Cd? IdCdNavigation { get; set; }

    [ForeignKey("IdDirectory")]
    [InverseProperty("Movies")]
    public virtual Directory? IdDirectoryNavigation { get; set; }

    [InverseProperty("IdMovieNavigation")]
    public virtual ICollection<MoviesBookmarksTag> MoviesBookmarksTags { get; set; } = new List<MoviesBookmarksTag>();

    [InverseProperty("IdMovieNavigation")]
    public virtual ICollection<MoviesSpecsByLanguage> MoviesSpecsByLanguages { get; set; } = new List<MoviesSpecsByLanguage>();
}
