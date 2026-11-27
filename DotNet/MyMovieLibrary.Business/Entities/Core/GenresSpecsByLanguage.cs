using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdGenre", "IdLanguage")]
[Table("GenresSpecsByLanguage")]
[Index("Genre", Name = "IX_Genres", IsUnique = true)]
public partial class GenresSpecsByLanguage
{
    [Key]
    public int IdGenre { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Genre { get; set; } = null!;

    [ForeignKey("IdGenre")]
    [InverseProperty("GenresSpecsByLanguages")]
    public virtual Genre IdGenreNavigation { get; set; } = null!;

    [ForeignKey("IdLanguage")]
    [InverseProperty("GenresSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;
}
