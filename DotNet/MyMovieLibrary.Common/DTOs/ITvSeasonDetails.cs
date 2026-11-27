using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface ITvSeasonDetails
{
    string Id { get; }
    string? Title { get; }
    string? Overview { get; }
    string? AirDateStr { get; }
    IEnumerable<IEpisode> Episodes { get; }
    string? PosterPath { get; }
    IImage? Poster { get; }

    public virtual DateOnly? AirDate => Utilities.TryParseDateOnly(AirDateStr);
}

public interface IEpisode
{
    string Id { get; }
    string Name { get; }
    string Overview { get; }
    int EpisodeNumber { get; }
    int SeasonNumber { get; }
    int? Runtime { get; }
    string? StillPath { get; }
    IImage? Still { get; }
    IEnumerable<ICrewItem> Crew { get; }
    IEnumerable<ICrewItem> GuestStars { get; }
    string? AirDateStr { get; }

    public virtual DateOnly? AirDate => Utilities.TryParseDateOnly(AirDateStr);
}
