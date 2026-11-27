using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdCastAndCrew", "IdLanguage")]
[Table("CastAndCrewSpecsByLanguage")]
public partial class CastAndCrewSpecsByLanguage
{
    [Key]
    public int IdCastAndCrew { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string Biography { get; set; } = null!;

    [ForeignKey("IdCastAndCrew")]
    [InverseProperty("CastAndCrewSpecsByLanguages")]
    public virtual CastAndCrew IdCastAndCrewNavigation { get; set; } = null!;

    [ForeignKey("IdLanguage")]
    [InverseProperty("CastAndCrewSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;
}
