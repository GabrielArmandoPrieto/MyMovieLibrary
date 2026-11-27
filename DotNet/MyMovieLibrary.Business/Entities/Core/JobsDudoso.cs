using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("Jobs - DUDOSO")]
[Index("Job", Name = "IX_Jobs", IsUnique = true)]
public partial class JobsDudoso
{
    [Key]
    public short IdJob { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Job { get; set; } = null!;
}
