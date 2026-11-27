using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdMovie", "IdCastAndCrew", "Character")]
[Table("MoviesCast")]
[Index("IdCastAndCrew", Name = "IX_MoviesCast_IdCastAndCrew")]
public partial class MoviesCast
{
    [Key]
    public int IdMovie { get; set; }

    [Key]
    public int IdCastAndCrew { get; set; }

    [Key]
    [StringLength(300)]
    [Unicode(false)]
    public string Character { get; set; } = null!;

    [ForeignKey("IdCastAndCrew")]
    [InverseProperty("MoviesCasts")]
    public virtual CastAndCrew IdCastAndCrewNavigation { get; set; } = null!;

    [ForeignKey("IdMovie")]
    [InverseProperty("MoviesCasts")]
    public virtual Movie IdMovieNavigation { get; set; } = null!;
}
