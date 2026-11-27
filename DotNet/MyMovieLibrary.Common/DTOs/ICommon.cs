using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface IGenre 
{ 
    string Id { get; } 
    string Name { get; } 
}

public interface IGenres
{
    IEnumerable<IGenre> Items { get; }
}

public interface ICountry 
{ 
    string IsoCode { get; } 
    string EnglishName { get; } 
    string NativeName { get; }
}

public interface IPersonBase : IEnqueue
{
    string Id { get; }
    string DisplayName { get; }
    Gender Gender { get; }
    string? ProfilePath { get; }
    IImage? Profile { get; }
    float? Popularity { get; }
}

public interface IPersonDetails : IPersonBase
{
    string Biography { get; }
    string? PlaceOfBirth { get; }
    string? ImdbId { get; }
    string? BirthdayStr { get; }
    string? DeathdayStr { get; }

    public virtual DateOnly? Birthday => Utilities.TryParseDateOnly(BirthdayStr);

    public virtual DateOnly? Deathday => Utilities.TryParseDateOnly(DeathdayStr);
}

public interface IMediaBase : IEnqueue
{
    string Id { get; }
    string Overview { get; }
    string? PosterPath { get; }
    string? BackdropPath { get; }
    IImage? Backdrop { get; }
    string? ReleaseDateStr { get; }

    public virtual DateOnly? ReleaseDate => Utilities.TryParseDateOnly(ReleaseDateStr);
}

public interface IEnqueue
{
    IImage? Poster { get; }
    string DisplayTitle { get; }
}

public interface ILanguage
{
    string IsoCode { get; }
    string EnglishName { get; }
    string Name { get; }
    string DisplayName { get; }
}

public interface IExternalLinks
{
    string? ImdbId { get; }
    string? TMDBId { get; }
}

public interface IJob
{
    string Department { get; }
}

public interface IPersonChanges
{
    string Id { get; }
    string? DeathdayStr { get; }

    public virtual DateOnly? Deathday => Utilities.TryParseDateOnly(DeathdayStr);
}