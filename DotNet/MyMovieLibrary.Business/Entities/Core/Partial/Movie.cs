using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class Movie : IImageAccesor, IExternalRef
{
    public string GetImgFilename => new ImageAccesor(IdMovie, ImageType.MoviePoster).FileName;

    public string GetBackdropImgFilename => new ImageAccesor(IdMovie, ImageType.MovieBackdrop).FileName;

    public int EntityId => IdMovie;

    public string GetUrlImg => GetUrlImgBasedOn(ImageType.Movie);

    public string GetImgBasedOn(ImageType type)
    {
        switch (type)
        {
            case ImageType.Movie:
            case ImageType.MoviePoster:
                return GetImgFilename;

            default:
                return GetBackdropImgFilename;
        }
    }

    public string GetUrlImgBasedOn(ImageType type)
    {
        switch (type)
        {
            case ImageType.Movie:
            case ImageType.MoviePoster: return IImageAccesor.GetUrlImg_(ImageType.MoviePoster, GetImgFilename);
            default: return IImageAccesor.GetUrlImg_(ImageType.MovieBackdrop, GetBackdropImgFilename);
        }
    }

    [NotMapped]
    public string? ImdbUrl => ImdbId.IsNullOrEmpty() ? null : $"https://www.imdb.com/title/{ImdbId}";

    [NotMapped]
    public string? TmdbUrl => !Tmdbid.HasValue ? null : $"https://www.themoviedb.org/movie/{Tmdbid}";
}
