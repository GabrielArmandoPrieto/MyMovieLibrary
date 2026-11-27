using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdMovie", "IdLanguage")]
[Table("MoviesSpecsByLanguage")]
[Index("IdLanguage", Name = "IX_Core_MoviesSpecs_Search")]
public partial class MoviesSpecsByLanguage
{
    [Key]
    public int IdMovie { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? Overview { get; set; }

    [ForeignKey("IdLanguage")]
    [InverseProperty("MoviesSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;

    [ForeignKey("IdMovie")]
    [InverseProperty("MoviesSpecsByLanguages")]
    public virtual Movie IdMovieNavigation { get; set; } = null!;
}
