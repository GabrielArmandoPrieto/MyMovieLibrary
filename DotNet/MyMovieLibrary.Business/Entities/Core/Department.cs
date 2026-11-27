using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("Department1", Name = "IX_Departments", IsUnique = true)]
public partial class Department
{
    [Key]
    public byte IdDepartment { get; set; }

    [Column("Department")]
    [StringLength(50)]
    [Unicode(false)]
    public string Department1 { get; set; } = null!;

    [InverseProperty("IdDepartmentNavigation")]
    public virtual ICollection<MoviesCrew> MoviesCrews { get; set; } = new List<MoviesCrew>();

    [InverseProperty("IdDepartmentNavigation")]
    public virtual ICollection<TvSeriesCrew> TvSeriesCrews { get; set; } = new List<TvSeriesCrew>();
}
