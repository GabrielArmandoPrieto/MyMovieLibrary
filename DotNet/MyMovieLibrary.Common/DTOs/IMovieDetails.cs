using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface IMovieDetails : IMediaBase
{
    long Budget { get; }
    long Revenue { get; }
    int? RuntimeMinutes { get; }
    IEnumerable<string> OriginCountries { get; }
    IEnumerable<string> Genres { get; }
}
