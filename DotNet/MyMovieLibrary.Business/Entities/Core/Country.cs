using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("Country1", Name = "IX_Countries_2", IsUnique = true)]
public partial class Country
{
    [Key]
    public byte IdCountry { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Iso31661 { get; set; } = null!;

    [Column("Country")]
    [StringLength(50)]
    [Unicode(false)]
    public string Country1 { get; set; } = null!;

    [InverseProperty("IdCountryNavigation")]
    public virtual ICollection<CountriesSpecsByLanguage> CountriesSpecsByLanguages { get; set; } = new List<CountriesSpecsByLanguage>();

    [ForeignKey("IdCountry")]
    [InverseProperty("IdCountries")]
    public virtual ICollection<Movie> IdMovies { get; set; } = new List<Movie>();
}
