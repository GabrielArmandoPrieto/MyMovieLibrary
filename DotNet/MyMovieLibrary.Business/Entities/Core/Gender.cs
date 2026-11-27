using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("IdGender", Name = "IX_Genders_1", IsUnique = true)]
public partial class Gender
{
    [Key]
    public byte IdGender { get; set; }

    [Column("Gender")]
    [StringLength(50)]
    [Unicode(false)]
    public string Gender1 { get; set; } = null!;

    [InverseProperty("IdGenderNavigation")]
    public virtual ICollection<CastAndCrew> CastAndCrews { get; set; } = new List<CastAndCrew>();

    [InverseProperty("IdGenderNavigation")]
    public virtual ICollection<GendersSpecsByLanguage> GendersSpecsByLanguages { get; set; } = new List<GendersSpecsByLanguage>();
}
