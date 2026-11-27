using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Index("Language1", Name = "IX_Languages", IsUnique = true)]
public partial class Language
{
    [Key]
    public byte IdLanguage { get; set; }

    [Column("Language")]
    [StringLength(20)]
    [Unicode(false)]
    public string Language1 { get; set; } = null!;

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<CastAndCrewSpecsByLanguage> CastAndCrewSpecsByLanguages { get; set; } = new List<CastAndCrewSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<CountriesSpecsByLanguage> CountriesSpecsByLanguages { get; set; } = new List<CountriesSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<GendersSpecsByLanguage> GendersSpecsByLanguages { get; set; } = new List<GendersSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<GenresSpecsByLanguage> GenresSpecsByLanguages { get; set; } = new List<GenresSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<MediaType> MediaTypes { get; set; } = new List<MediaType>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<MoviesSpecsByLanguage> MoviesSpecsByLanguages { get; set; } = new List<MoviesSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<TvSeriesEpisodeSpecsByLanguage> TvSeriesEpisodeSpecsByLanguages { get; set; } = new List<TvSeriesEpisodeSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<TvSeriesSeasonSpecsByLanguage> TvSeriesSeasonSpecsByLanguages { get; set; } = new List<TvSeriesSeasonSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<TvSeriesSpecsByLanguage> TvSeriesSpecsByLanguages { get; set; } = new List<TvSeriesSpecsByLanguage>();

    [InverseProperty("IdLanguageNavigation")]
    public virtual ICollection<TvSeriesStatusSpecsByLanguage> TvSeriesStatusSpecsByLanguages { get; set; } = new List<TvSeriesStatusSpecsByLanguage>();
}
