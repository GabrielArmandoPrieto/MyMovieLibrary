using MyMovieLibrary.Business.Entities.Beyond;
using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class TvSeries : IImageAccesor, IExternalRef
{
    public string GetImgFilename => new ImageAccesor(IdTvSerie, ImageType.TvSerie).FileName;

    public string GetBackdropImgFilename => new ImageAccesor(IdTvSerie, ImageType.TvSerieBackdrop).FileName;

    public int EntityId => IdTvSerie;

    public string GetUrlImg => GetUrlImgBasedOn(ImageType.TvSerie);

    public string GetImgBasedOn(ImageType type) => GetImgFilename;

    public string GetUrlImgBasedOn(ImageType type)
    {
        switch (type)
        {
            case ImageType.TvSerie: return IImageAccesor.GetUrlImg_(ImageType.TvSerie, GetImgFilename);
            case ImageType.TvSerieBackdrop: return IImageAccesor.GetUrlImg_(ImageType.TvSerieBackdrop, GetImgFilename);
            default: return IImageAccesor.GetUrlImg_(ImageType.TvSerie, GetBackdropImgFilename);
        }
    }

    [NotMapped]
    public string? ImdbUrl => ImdbId.IsNullOrEmpty() ? null : $"https://www.imdb.com/title/{ImdbId}";

    [NotMapped]
    public string? TmdbUrl => !Tmdbid.HasValue ? null : $"https://www.themoviedb.org/tv/{Tmdbid}";
}
