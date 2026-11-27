using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class CastAndCrew : IImageAccesor, IExternalRef
{
    public string GetImgFilename => new ImageAccesor(IdCastAndCrew, ImageType.Person).FileName;

    public int EntityId => IdCastAndCrew;

    public string GetUrlImg => GetUrlImgBasedOn(ImageType.Person);

    public string GetImgBasedOn(ImageType type) => GetImgFilename;

    public string GetUrlImgBasedOn(ImageType type) => IImageAccesor.GetUrlImg_(ImageType.Person, GetImgFilename);

    [NotMapped]
    public string? ImdbUrl => ImdbId.IsNullOrEmpty() ? null : $"https://www.imdb.com/name/{ImdbId}";

    [NotMapped]
    public string? TmdbUrl => !Tmdbid.HasValue ? null : $"https://www.themoviedb.org/person/{Tmdbid}";
}
