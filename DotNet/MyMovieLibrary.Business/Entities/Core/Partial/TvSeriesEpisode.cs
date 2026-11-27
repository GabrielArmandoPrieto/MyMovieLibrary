using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class TvSeriesEpisode : IImageAccesor, IExternalRef
{
    public string GetImgFilename => new ImageAccesor(IdTvSerieEpisode, ImageType.TvSerieEpisode).FileName;

    public int EntityId => IdTvSerieEpisode;

    public string GetUrlImg => GetUrlImgBasedOn(ImageType.TvSerieEpisode);

    public string GetImgBasedOn(ImageType type) => GetImgFilename;

    public string GetUrlImgBasedOn(ImageType type) => IImageAccesor.GetUrlImg_(ImageType.TvSerieEpisode, GetImgFilename);

    [NotMapped]
    public string? ImdbUrl => ImdbId.IsNullOrEmpty() ? null : $"https://www.imdb.com/title/{ImdbId}";

    public string? TmdbUrl(byte season) => $"https://www.themoviedb.org/tv/{IdTvSerieEpisode}/season/{season}/episode/{Episode}";
}
