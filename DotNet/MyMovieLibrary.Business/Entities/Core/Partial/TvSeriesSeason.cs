using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class TvSeriesSeason : IImageAccesor
{
    public string GetImgFilename => new ImageAccesor(IdTvSerieSeason, ImageType.TvSerieSeason).FileName;

    public int EntityId => IdTvSerieSeason;

    public string GetUrlImg => GetUrlImgBasedOn(ImageType.TvSerieSeason);

    public string GetImgBasedOn(ImageType type) => GetImgFilename;

    public string GetUrlImgBasedOn(ImageType type) => IImageAccesor.GetUrlImg_(ImageType.TvSerieSeason, GetImgFilename);
}
