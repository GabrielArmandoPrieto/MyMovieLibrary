using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common;

public enum MediaTypes
{
    NotSet = -1,
    movie,
    tv,
    person, 
}

public enum Gender
{
    NotSet = 0,
    Female = 1,
    Male = 2,
    NonBinary = 3
}

public enum Languages
{
    /// <summary>
    /// English
    /// </summary>
    en,
    /// <summary>
    /// Spanish
    /// </summary>
    es
}

public enum Providers
{
    TMDB,
    Imdb
}

public enum ProcessingTaskStatus
{
    Queued,
    SkipFromQueue,
    FetchingData,
    Success,
    Failed
}

public enum TvSerieStatus
{
    Planned,
    InProduction,
    Pilot,
    ReturningSeries,
    Canceled,
    Ended,
}