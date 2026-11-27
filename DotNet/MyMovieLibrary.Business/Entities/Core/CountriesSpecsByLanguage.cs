using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdCountry", "IdLanguage")]
[Table("CountriesSpecsByLanguage")]
[Index("Country", Name = "IX_Countries", IsUnique = true)]
[Index("IdCountry", Name = "IX_Countries_1")]
public partial class CountriesSpecsByLanguage
{
    [Key]
    public byte IdCountry { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Iso31661 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Country { get; set; } = null!;

    [ForeignKey("IdCountry")]
    [InverseProperty("CountriesSpecsByLanguages")]
    public virtual Country IdCountryNavigation { get; set; } = null!;

    [ForeignKey("IdLanguage")]
    [InverseProperty("CountriesSpecsByLanguages")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;
}
