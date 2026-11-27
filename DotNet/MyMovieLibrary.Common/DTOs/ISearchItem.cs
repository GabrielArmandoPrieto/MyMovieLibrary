using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface ISearch
{
    int Page { get; }
    IEnumerable<ISearchItem> Results { get; }
    int TotalPages { get; }
    int PageSize { get; }
    int TotalResults { get; }
}

public interface ISearchItem : IMediaBase
{
    MediaTypes? MediaType { get; }
    string OriginalLanguage { get; }
    IEnumerable<int> GenreIds { get; }
    string? FirstAirDateStr { get; }
    string? ProfilePath { get; }
    string? Title { get; }

    public virtual byte MediaTypeDBEqv => (byte)(MediaType == MediaTypes.movie ? 0 : 1);
    public virtual DateOnly? FirstAirDate => Utilities.TryParseDateOnly(FirstAirDateStr);
}
