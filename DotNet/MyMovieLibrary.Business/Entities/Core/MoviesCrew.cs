using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdMovie", "IdCastAndCrew", "IdDepartment")]
[Table("MoviesCrew")]
[Index("IdCastAndCrew", Name = "IX_MoviesCrew_IdCastAndCrew")]
public partial class MoviesCrew
{
    [Key]
    public int IdMovie { get; set; }

    [Key]
    public int IdCastAndCrew { get; set; }

    [Key]
    public byte IdDepartment { get; set; }

    [ForeignKey("IdCastAndCrew")]
    [InverseProperty("MoviesCrews")]
    public virtual CastAndCrew IdCastAndCrewNavigation { get; set; } = null!;

    [ForeignKey("IdDepartment")]
    [InverseProperty("MoviesCrews")]
    public virtual Department IdDepartmentNavigation { get; set; } = null!;

    [ForeignKey("IdMovie")]
    [InverseProperty("MoviesCrews")]
    public virtual Movie IdMovieNavigation { get; set; } = null!;
}
