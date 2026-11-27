using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public interface IImageAccesor
{
    int EntityId { get; }

    string GetImgFilename { get; }

    string GetImgBasedOn(ImageType type);

    string GetUrlImgBasedOn(ImageType type);

    string GetUrlImg { get; }

    public static string GetUrlImg_(ImageType type, string fileName) => $"https://mymovielibrary.blob.core.windows.net/media-library/{type}/{fileName}";
}
