using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface ICrew
{
    IEnumerable<ICrewItem> Cast { get; }
    IEnumerable<ICrewItem> crew { get; }
}

public interface ICrewItem
{
    string Id { get; }
    string DisplayName { get; }
    string Character { get; }
    Gender Gender { get; }
    string EffectiveDepartment { get; }
    string? ProfilePath { get; }
    IImage? Profile { get; }
    float? Popularity { get; }
    short? Order { get; }

    /// <summary>
    /// For internal use only...
    /// </summary>
    byte? internalSeason { get; set; }

    /// <summary>
    /// For internal use only...
    /// </summary>
    short? internalEpisode { get; set; }
}
