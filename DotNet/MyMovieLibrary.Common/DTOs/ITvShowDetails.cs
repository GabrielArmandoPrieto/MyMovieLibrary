using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface ITvShowDetails : IMediaBase
{
    string Status { get; }
    bool InProduction { get; }
    IEnumerable<string> OriginCountries { get; }
    IEnumerable<string> Languages { get; }
    IEnumerable<IPersonBase> CreatedBy { get; }
    IEnumerable<string> Genres { get; }
    IEnumerable<ISeason> Seasons { get; }
    IEnumerable<ILanguage> SpokenLanguages { get; }
    string? FirstAirDateStr { get; }
    string? LastAirDateStr { get; }
    int? NumberOfEpisodes { get; }
    int? NumberOfSeasons { get; }

    public virtual DateOnly? FirstAirDate => Utilities.TryParseDateOnly(FirstAirDateStr);

    public virtual DateOnly? LastAirDate => Utilities.TryParseDateOnly(LastAirDateStr);
}

public interface ISeason
{
    string Id { get; }
    int SeasonNumber { get; }
    string Name { get; }
    string Overview { get; }
    int EpisodeCount { get; }
    string? PosterPath { get; }
    IImage? Poster { get; }
    string? AirDateStr { get; }

    public virtual DateOnly? AirDate => Utilities.TryParseDateOnly(AirDateStr);
}
