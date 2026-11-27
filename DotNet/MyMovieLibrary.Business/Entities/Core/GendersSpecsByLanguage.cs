using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdGender", "IdLanguage")]
[Table("GendersSpecsByLanguage")]
[Index("Gender", Name = "IX_Genders", IsUnique = true)]
public partial class GendersSpecsByLanguage
{
    [Key]
    public byte IdGender { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [ForeignKey("IdGender")]
    [InverseProperty("GendersSpecsByLanguages")]
    public virtual Gender IdGenderNavigation { get; set; } = null!;

    [ForeignKey("IdLanguage")]
    [InverseProperty("GendersSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;
}
